using AutoMapper;
using CareSync.Application.Common;
using CareSync.Application.DTOs.Appointment;
using CareSync.Application.IServices;
using CareSync.Application.Specifications;
using CareSync.Domain.Contracts;
using CareSync.Domain.Entities.Appointments;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Entities.Patients;
using CareSync.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;
using System.Security.Claims;
using System.Transactions;

namespace CareSync.Application.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public AppointmentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<AvailableSlotDto>>> GetAvailableSlotsAsync(int doctorId, DateOnly date)
        {
            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(doctorId);

            if (doctor == null)
                return Result<IReadOnlyList<AvailableSlotDto>>.Failure("Doctor not found.", ErrorType.NotFound);

            if (!doctor.IsAvailable)
                return Result<IReadOnlyList<AvailableSlotDto>>.Failure("Doctor is unavailable.", ErrorType.Conflict);

            var scheduleSpec = new ActiveDoctorSchedulesSpecifications(doctorId, date.DayOfWeek);
            var schedules = await unitOfWork.GetRepository<DoctorSchedule, int>().GetAllWithSpecificationAsync(scheduleSpec);

            var spec = new BookedAppointmentsSpecifications(doctorId, date);
            var appointments = await unitOfWork.GetRepository<Appointment, int>().GetAllWithSpecificationAsync(spec);

            var now = DateTime.Now;
            var slots = GenerateSlots(schedules)
                .Where(s => date.ToDateTime(s.StartTime) >= now && !Overlaps(s, appointments))
                .ToList();

            return Result<IReadOnlyList<AvailableSlotDto>>.Success(slots);
        }

        public async Task<IReadOnlyList<AppointmentDto>> GetAllAsync()
        {
            var spec = new AppointmentSpecifications();
            var appointments = await unitOfWork.GetRepository<Appointment, int>().GetAllWithSpecificationAsync(spec);

            return mapper.Map<IReadOnlyList<AppointmentDto>>(appointments);
        }

        public async Task<Result<AppointmentDto>> GetByIdAsync(int id, ClaimsPrincipal user)
        {
            var spec = new AppointmentSpecifications(id);
            var appointment = await unitOfWork.GetRepository<Appointment, int>().GetWithSpecificationAsync(spec);

            if (appointment == null)
                return Result<AppointmentDto>.Failure("Appointment not found.", ErrorType.NotFound);

            if (!CanAccess(appointment, user, allowPatient: true))
                return Result<AppointmentDto>.Failure("You cannot access this appointment.", ErrorType.Forbidden);

            return Result<AppointmentDto>.Success(mapper.Map<AppointmentDto>(appointment));
        }

        public async Task<Result<IReadOnlyList<AppointmentDto>>> GetMyAppointmentsAsync(ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (user.Identity?.IsAuthenticated != true || string.IsNullOrWhiteSpace(userId))
                return Result<IReadOnlyList<AppointmentDto>>.Failure("Invalid user identifier.", ErrorType.Unauthorized);

            var spec = new AppointmentSpecifications(userId, user.IsInRole(nameof(UserRole.Patient)), user.IsInRole(nameof(UserRole.Doctor)));
            var appointments = await unitOfWork.GetRepository<Appointment, int>().GetAllWithSpecificationAsync(spec);

            return Result<IReadOnlyList<AppointmentDto>>.Success(mapper.Map<IReadOnlyList<AppointmentDto>>(appointments));
        }

        public async Task<Result<AppointmentDto>> CreateAsync(CreateAppointmentDto dto, ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (user.Identity?.IsAuthenticated != true || string.IsNullOrWhiteSpace(userId))
                return Result<AppointmentDto>.Failure("Invalid user identifier.", ErrorType.Unauthorized);

            if (!user.IsInRole(nameof(UserRole.Patient)))
                return Result<AppointmentDto>.Failure("Only patients can book appointments.", ErrorType.Forbidden);

            var start = dto.AppointmentDate.ToDateTime(dto.StartTime);

            if (start < DateTime.Now)
                return Result<AppointmentDto>.Failure("Cannot book a past appointment.", ErrorType.Validation);

            try
            {
                using var transaction = new TransactionScope(TransactionScopeOption.Required,
                    new TransactionOptions { IsolationLevel = IsolationLevel.Serializable }, TransactionScopeAsyncFlowOption.Enabled);

                var patientSpec = new PatientSpecifications(userId);
                var patient = await unitOfWork.GetRepository<Patient, int>().GetWithSpecificationAsync(patientSpec);

                if (patient == null)
                    return Result<AppointmentDto>.Failure("Patient not found.", ErrorType.NotFound);

                var doctorSpec = new DoctorSpecifications(dto.DoctorId);
                var doctor = await unitOfWork.GetRepository<Doctor, int>().GetWithSpecificationAsync(doctorSpec);

                if (doctor == null)
                    return Result<AppointmentDto>.Failure("Doctor not found.", ErrorType.NotFound);

                if (!doctor.IsAvailable)
                    return Result<AppointmentDto>.Failure("Doctor is unavailable.", ErrorType.Conflict);

                var scheduleSpec = new ActiveDoctorSchedulesSpecifications(doctor.Id, dto.AppointmentDate.DayOfWeek);
                var schedules = await unitOfWork.GetRepository<DoctorSchedule, int>().GetAllWithSpecificationAsync(scheduleSpec);
                var slot = GenerateSlots(schedules).FirstOrDefault(s => s.StartTime == dto.StartTime);

                if (slot == null)
                    return Result<AppointmentDto>.Failure("The requested time is not a scheduled slot.", ErrorType.Validation);

                var spec = new BookedAppointmentsSpecifications(doctor.Id, patient.Id, dto.AppointmentDate, slot.StartTime, slot.EndTime);
                var overlaps = await unitOfWork.GetRepository<Appointment, int>().AnyAsync(spec);

                if (overlaps || start < DateTime.Now)
                    return Result<AppointmentDto>.Failure("The requested time is no longer available.", ErrorType.Conflict);

                var appointment = mapper.Map<Appointment>(dto);
                appointment.PatientId = patient.Id;
                appointment.Patient = patient;
                appointment.Doctor = doctor;
                appointment.EndTime = slot.EndTime;
                appointment.ConsultationFee = doctor.ConsultationFee;
                appointment.Status = AppointmentStatus.Pending;

                await unitOfWork.GetRepository<Appointment, int>().AddAsync(appointment);
                await unitOfWork.SaveChangesAsync();

                transaction.Complete();

                return Result<AppointmentDto>.Success(mapper.Map<AppointmentDto>(appointment));
            }
            catch (Exception ex) when (IsWriteConflict(ex))
            {
                return Result<AppointmentDto>.Failure("Booking conflict. Refresh available slots and try again.", ErrorType.Conflict);
            }
        }

        public Task<Result> ConfirmAsync(int id, ClaimsPrincipal user)
            => ChangeStatusAsync(id, user, AppointmentStatus.Confirmed);

        public Task<Result> CompleteAsync(int id, ClaimsPrincipal user)
            => ChangeStatusAsync(id, user, AppointmentStatus.Completed);

        public Task<Result> CancelAsync(int id, ClaimsPrincipal user)
            => ChangeStatusAsync(id, user, AppointmentStatus.Cancelled);

        private async Task<Result> ChangeStatusAsync(int id, ClaimsPrincipal user, AppointmentStatus status)
        {
            try
            {
                using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

                var spec = new AppointmentSpecifications(id);
                var appointment = await unitOfWork.GetRepository<Appointment, int>().GetWithSpecificationAsync(spec);

                if (appointment == null)
                    return Result.Failure("Appointment not found.", ErrorType.NotFound);

                if (!CanAccess(appointment, user, allowPatient: status == AppointmentStatus.Cancelled))
                    return Result.Failure("You cannot modify this appointment.", ErrorType.Forbidden);

                var valid = status switch
                {
                    AppointmentStatus.Confirmed => appointment.Status == AppointmentStatus.Pending,
                    AppointmentStatus.Completed => appointment.Status == AppointmentStatus.Confirmed,
                    AppointmentStatus.Cancelled => appointment.Status is AppointmentStatus.Pending or AppointmentStatus.Confirmed,
                    _ => false
                };

                if (!valid)
                    return Result.Failure("Invalid appointment status transition.", ErrorType.Conflict);

                if (status == AppointmentStatus.Completed && appointment.AppointmentDate.ToDateTime(appointment.EndTime) > DateTime.Now)
                    return Result.Failure("Cannot complete an appointment before its end time.", ErrorType.Conflict);

                appointment.Status = status;
                await unitOfWork.SaveChangesAsync();

                transaction.Complete();

                return Result.Success();
            }
            catch (Exception ex) when (IsWriteConflict(ex))
            {
                return Result.Failure("Appointment conflict. Refresh the appointment and try again.", ErrorType.Conflict);
            }
        }

        private static bool CanAccess(Appointment appointment, ClaimsPrincipal user, bool allowPatient)
        {
            if (user.Identity?.IsAuthenticated != true)
                return false;

            if (user.IsInRole(nameof(UserRole.Admin)))
                return true;

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return false;

            return (user.IsInRole(nameof(UserRole.Doctor)) && appointment.Doctor.ApplicationUserId == userId) ||
                   (allowPatient && user.IsInRole(nameof(UserRole.Patient)) && appointment.Patient.ApplicationUserId == userId);
        }

        private static IEnumerable<AvailableSlotDto> GenerateSlots(IEnumerable<DoctorSchedule> schedules)
        {
            foreach (var schedule in schedules)
            {
                if (schedule.SlotDuration <= 0 || schedule.EndTime <= schedule.StartTime)
                    continue;

                var duration = (long)schedule.SlotDuration * TimeSpan.TicksPerMinute;

                for (var start = schedule.StartTime.Ticks; start + duration <= schedule.EndTime.Ticks; start += duration)
                {
                    yield return new AvailableSlotDto
                    {
                        StartTime = new TimeOnly(start),
                        EndTime = new TimeOnly(start + duration)
                    };
                }
            }
        }

        private static bool Overlaps(AvailableSlotDto slot, IReadOnlyList<Appointment> appointments)
        {
            return appointments.Any(a => a.StartTime < slot.EndTime && a.EndTime > slot.StartTime);
        }

        private static bool IsWriteConflict(Exception exception)
        {
            if (exception is DbUpdateConcurrencyException or TransactionAbortedException)
                return true;

            return exception.GetBaseException() is DbException error &&
                error.GetType().GetProperty("Number")?.GetValue(error) is 1205 or 1222 or 2601 or 2627;
        }
    }
}
