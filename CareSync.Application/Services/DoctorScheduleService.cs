using AutoMapper;
using CareSync.Application.Common;
using CareSync.Application.DTOs.DoctorSchedule;
using CareSync.Application.IServices;
using CareSync.Application.Specifications;
using CareSync.Domain.Contracts;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Entities.Appointments;
using CareSync.Domain.Enums;
using System.Security.Claims;
using System.Transactions;

namespace CareSync.Application.Services
{
    public class DoctorScheduleService : IDoctorScheduleService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public DoctorScheduleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<DoctorScheduleDto>>> GetByDoctorIdAsync(int doctorId, ClaimsPrincipal user)
        {
            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(doctorId);

            if (doctor == null)
                return Result<IReadOnlyList<DoctorScheduleDto>>.Failure("Doctor not found.", ErrorType.NotFound);

            var spec = new DoctorScheduleSpecifications(doctorId, CanManage(doctor, user));
            var schedules = await unitOfWork.GetRepository<DoctorSchedule, int>().GetAllWithSpecificationAsync(spec);

            var orderedSchedules = schedules.OrderBy(s => s.DayOfWeek).ThenBy(s => s.StartTime);

            return Result<IReadOnlyList<DoctorScheduleDto>>.Success(mapper.Map<IReadOnlyList<DoctorScheduleDto>>(orderedSchedules));
        }

        public async Task<Result<DoctorScheduleDto>> GetByIdAsync(int id, ClaimsPrincipal user)
        {
            var spec = new DoctorScheduleSpecifications(id);
            var schedule = await unitOfWork.GetRepository<DoctorSchedule, int>().GetWithSpecificationAsync(spec);

            if (schedule == null || (!schedule.IsActive && !CanManage(schedule.Doctor, user)))
                return Result<DoctorScheduleDto>.Failure("Schedule not found.", ErrorType.NotFound);

            return Result<DoctorScheduleDto>.Success(mapper.Map<DoctorScheduleDto>(schedule));
        }

        public async Task<Result<DoctorScheduleDto>> CreateAsync(CreateOrUpdateDoctorScheduleDto dto, ClaimsPrincipal user)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(dto.DoctorId);

            if (doctor == null)
                return Result<DoctorScheduleDto>.Failure("Doctor not found.", ErrorType.NotFound);

            if (!CanManage(doctor, user))
                return Result<DoctorScheduleDto>.Failure("You cannot manage this doctor's schedules.", ErrorType.Forbidden);

            var validation = await ValidateScheduleAsync(dto);

            if (!validation.IsSuccess)
                return Result<DoctorScheduleDto>.Failure(validation.Error!, validation.ErrorType);

            var schedule = mapper.Map<DoctorSchedule>(dto);

            await unitOfWork.GetRepository<DoctorSchedule, int>().AddAsync(schedule);
            await unitOfWork.SaveChangesAsync();

            transaction.Complete();

            return Result<DoctorScheduleDto>.Success(mapper.Map<DoctorScheduleDto>(schedule));
        }

        public async Task<Result> UpdateAsync(int id, CreateOrUpdateDoctorScheduleDto dto, ClaimsPrincipal user)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var spec = new DoctorScheduleSpecifications(id);
            var schedule = await unitOfWork.GetRepository<DoctorSchedule, int>().GetWithSpecificationAsync(spec);

            if (schedule == null)
                return Result.Failure("Schedule not found.", ErrorType.NotFound);

            if (!CanManage(schedule.Doctor, user))
                return Result.Failure("You cannot manage this doctor's schedules.", ErrorType.Forbidden);

            var doctor = schedule.Doctor;

            if (dto.DoctorId != schedule.DoctorId)
            {
                if (!user.IsInRole(nameof(UserRole.Admin)))
                    return Result.Failure("Only admins can reassign schedules.", ErrorType.Forbidden);

                doctor = await unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(dto.DoctorId);

                if (doctor == null)
                    return Result.Failure("Doctor not found.", ErrorType.NotFound);
            }

            var validation = await ValidateScheduleAsync(dto, id);

            if (!validation.IsSuccess)
                return validation;

            if (await InvalidatesAppointmentsAsync(schedule, dto))
                return Result.Failure("This change would invalidate upcoming appointments.", ErrorType.Conflict);

            mapper.Map(dto, schedule);
            schedule.Doctor = doctor;

            unitOfWork.GetRepository<DoctorSchedule, int>().Update(schedule);
            await unitOfWork.SaveChangesAsync();

            transaction.Complete();

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id, ClaimsPrincipal user)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var spec = new DoctorScheduleSpecifications(id);
            var schedule = await unitOfWork.GetRepository<DoctorSchedule, int>().GetWithSpecificationAsync(spec);

            if (schedule == null)
                return Result.Failure("Schedule not found.", ErrorType.NotFound);

            if (!CanManage(schedule.Doctor, user))
                return Result.Failure("You cannot manage this doctor's schedules.", ErrorType.Forbidden);

            if (await InvalidatesAppointmentsAsync(schedule))
                return Result.Failure("Cannot delete a schedule with upcoming appointments.", ErrorType.Conflict);

            unitOfWork.GetRepository<DoctorSchedule, int>().Delete(schedule);
            await unitOfWork.SaveChangesAsync();

            transaction.Complete();

            return Result.Success();
        }

        private static bool CanManage(Doctor doctor, ClaimsPrincipal user)
        {
            if (user.Identity?.IsAuthenticated != true)
                return false;

            if (user.IsInRole(nameof(UserRole.Admin)))
                return true;

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return user.IsInRole(nameof(UserRole.Doctor)) && !string.IsNullOrEmpty(userId) && doctor.ApplicationUserId == userId;
        }

        private async Task<Result> ValidateScheduleAsync(CreateOrUpdateDoctorScheduleDto dto, int? excludeId = null)
        {
            if (dto.EndTime <= dto.StartTime)
                return Result.Failure("End time must be greater than start time.", ErrorType.Validation);

            var period = dto.EndTime - dto.StartTime;

            if (dto.SlotDuration <= 0 || dto.SlotDuration > period.TotalMinutes)
                return Result.Failure("Slot duration must be positive and fit within the working period.", ErrorType.Validation);

            if (period.Ticks % TimeSpan.FromMinutes(dto.SlotDuration).Ticks != 0)
                return Result.Failure("The working period must contain a whole number of slots.", ErrorType.Validation);

            var spec = new OverlappingDoctorScheduleSpecifications(dto, excludeId);

            if (await unitOfWork.GetRepository<DoctorSchedule, int>().AnyAsync(spec))
                return Result.Failure("This schedule overlaps another working period.", ErrorType.Conflict);

            return Result.Success();
        }

        private async Task<bool> InvalidatesAppointmentsAsync(DoctorSchedule schedule, CreateOrUpdateDoctorScheduleDto? dto = null)
        {
            var now = DateTime.Now;
            var spec = new DoctorScheduleAppointmentsSpecifications(schedule, DateOnly.FromDateTime(now), TimeOnly.FromDateTime(now));
            var appointments = await unitOfWork.GetRepository<Appointment, int>().GetAllWithSpecificationAsync(spec);

            var upcoming = appointments.Where(a => a.AppointmentDate.DayOfWeek == schedule.DayOfWeek);

            if (dto == null || !dto.IsActive || dto.DoctorId != schedule.DoctorId || dto.DayOfWeek != schedule.DayOfWeek)
                return upcoming.Any();

            var slot = TimeSpan.FromMinutes(dto.SlotDuration);

            return upcoming.Any(a => a.StartTime < dto.StartTime || a.EndTime > dto.EndTime ||
                a.EndTime - a.StartTime != slot || (a.StartTime - dto.StartTime).Ticks % slot.Ticks != 0);
        }
    }
}
