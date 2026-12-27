using AutoMapper;
using CareSync.Application.Common;
using CareSync.Application.DTOs.Doctor;
using CareSync.Application.IServices;
using CareSync.Application.Params;
using CareSync.Application.Specifications;
using CareSync.Domain.Contracts;
using CareSync.Domain.Entities.Departments;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Entities.user;
using CareSync.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Transactions;

namespace CareSync.Application.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly UserManager<ApplicationUser> userManager;

        public DoctorService(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.userManager = userManager;
        }

        public async Task<IReadOnlyList<DoctorDto>> GetAllAsync(DoctorParams doctorParams)
        {
            var spec = new DoctorSpecifications(doctorParams);

            var doctors = await unitOfWork.GetRepository<Doctor, int>().GetAllWithSpecificationAsync(spec);

            return mapper.Map<IReadOnlyList<DoctorDto>>(doctors);
        }

        public async Task<Result<DoctorDto>> GetByIdAsync(int id)
        {
            var spec = new DoctorSpecifications(id);

            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetWithSpecificationAsync(spec);

            if (doctor == null)
                return Result<DoctorDto>.Failure("Doctor not found.", ErrorType.NotFound);

            return Result<DoctorDto>.Success(mapper.Map<DoctorDto>(doctor));
        }

        public async Task<Result<UpdateDoctorDto>> GetForEditAsync(int id)
        {
            var spec = new DoctorSpecifications(id);

            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetWithSpecificationAsync(spec);

            if (doctor == null)
                return Result<UpdateDoctorDto>.Failure("Doctor not found.", ErrorType.NotFound);

            return Result<UpdateDoctorDto>.Success(mapper.Map<UpdateDoctorDto>(doctor));
        }

        public async Task<Result<DoctorProfileDto>> GetMyProfileAsync(ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return Result<DoctorProfileDto>.Failure("Invalid user identifier.", ErrorType.Unauthorized);

            var spec = new DoctorSpecifications(userId);
            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetWithSpecificationAsync(spec);

            if (doctor == null)
                return Result<DoctorProfileDto>.Failure("Doctor not found.", ErrorType.NotFound);

            return Result<DoctorProfileDto>.Success(mapper.Map<DoctorProfileDto>(doctor));
        }

        public async Task<Result> UpdateMyProfileAsync(UpdateDoctorProfileDto dto, ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return Result.Failure("Invalid user identifier.", ErrorType.Unauthorized);

            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var spec = new DoctorSpecifications(userId);
            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetWithSpecificationAsync(spec);

            if (doctor == null)
                return Result.Failure("Doctor not found.", ErrorType.NotFound);

            var applicationUser = doctor.ApplicationUser;
            var fullName = dto.FullName.Trim();

            if (applicationUser.FullName != fullName)
            {
                applicationUser.FullName = fullName;

                var identityResult = await userManager.UpdateAsync(applicationUser);

                if (!identityResult.Succeeded)
                    return Result.Failure(GetErrors(identityResult), GetErrorType(identityResult));
            }

            mapper.Map(dto, doctor);
            await unitOfWork.SaveChangesAsync();

            transaction.Complete();

            return Result.Success();
        }

        public async Task<Result<DoctorDto>> CreateAsync(CreateDoctorDto dto)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var spec = new SpecialtySpecifications(dto.SpecialtyId);
            var specialty = await unitOfWork.GetRepository<Specialty, int>().GetWithSpecificationAsync(spec);

            if (specialty == null)
                return Result<DoctorDto>.Failure("Specialty not found.", ErrorType.NotFound);

            if (await userManager.FindByEmailAsync(dto.Email) != null)
                return Result<DoctorDto>.Failure("Email is already registered.", ErrorType.Conflict);

            var user = new ApplicationUser
            {
                FullName = dto.FullName.Trim(),
                Email = dto.Email,
                UserName = dto.Email
            };

            var identityResult = await userManager.CreateAsync(user, dto.Password);

            if (!identityResult.Succeeded)
                return Result<DoctorDto>.Failure(GetErrors(identityResult), GetErrorType(identityResult));

            var roleResult = await userManager.AddToRoleAsync(user, UserRole.Doctor.ToString());

            if (!roleResult.Succeeded)
                return Result<DoctorDto>.Failure(GetErrors(roleResult), GetErrorType(roleResult));

            var doctor = mapper.Map<Doctor>(dto);
            doctor.ApplicationUserId = user.Id;
            doctor.ApplicationUser = user;
            doctor.Specialty = specialty;

            await unitOfWork.GetRepository<Doctor, int>().AddAsync(doctor);
            await unitOfWork.SaveChangesAsync();

            transaction.Complete();

            return Result<DoctorDto>.Success(mapper.Map<DoctorDto>(doctor));
        }

        public async Task<Result> UpdateAsync(int id, UpdateDoctorDto dto)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var doctorSpec = new DoctorSpecifications(id, includePatient: true);
            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetWithSpecificationAsync(doctorSpec);

            if (doctor == null)
                return Result.Failure("Doctor not found.", ErrorType.NotFound);

            var specialty = await unitOfWork.GetRepository<Specialty, int>().GetByIdAsync(dto.SpecialtyId);

            if (specialty == null)
                return Result.Failure("Specialty not found.", ErrorType.NotFound);

            var user = doctor.ApplicationUser;

            if (!await IsDoctorAccountAsync(user))
                return Result.Failure("Cannot update a shared or non-doctor account.", ErrorType.Conflict);

            var existingUser = await userManager.FindByEmailAsync(dto.Email);

            if (existingUser != null && existingUser.Id != user.Id)
                return Result.Failure("Email is already registered.", ErrorType.Conflict);

            user.FullName = dto.FullName.Trim();

            if (user.Email != dto.Email)
            {
                user.Email = dto.Email;
                user.UserName = dto.Email;
            }

            var identityResult = await userManager.UpdateAsync(user);

            if (!identityResult.Succeeded)
                return Result.Failure(GetErrors(identityResult), GetErrorType(identityResult));

            mapper.Map(dto, doctor);
            doctor.Specialty = specialty;

            unitOfWork.GetRepository<Doctor, int>().Update(doctor);
            await unitOfWork.SaveChangesAsync();

            transaction.Complete();

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var doctorSpec = new DoctorSpecifications(id, includePatient: true);
            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetWithSpecificationAsync(doctorSpec);

            if (doctor == null)
                return Result.Failure("Doctor not found.", ErrorType.NotFound);

            var spec = new DoctorRelatedRecordsSpecifications(id);

            if (await unitOfWork.GetRepository<Doctor, int>().AnyAsync(spec))
                return Result.Failure("Cannot delete a doctor with schedules, appointments or reviews.", ErrorType.Conflict);

            var user = doctor.ApplicationUser;

            if (!await IsDoctorAccountAsync(user))
                return Result.Failure("Cannot delete a shared or non-doctor account.", ErrorType.Conflict);

            unitOfWork.GetRepository<Doctor, int>().Delete(doctor);
            await unitOfWork.SaveChangesAsync();

            var identityResult = await userManager.DeleteAsync(user);

            if (!identityResult.Succeeded)
                return Result.Failure(GetErrors(identityResult), GetErrorType(identityResult));

            transaction.Complete();

            return Result.Success();
        }

        private async Task<bool> IsDoctorAccountAsync(ApplicationUser user)
        {
            var roles = await userManager.GetRolesAsync(user);

            return roles.Count == 1 && roles.Contains(UserRole.Doctor.ToString()) && user.Patient == null;
        }

        private static string GetErrors(IdentityResult result)
        {
            return string.Join(", ", result.Errors.Select(e => e.Description));
        }

        private static ErrorType GetErrorType(IdentityResult result)
        {
            return result.Errors.Any(e => e.Code == "DuplicateEmail" || e.Code == "DuplicateUserName" || e.Code == "ConcurrencyFailure")
                ? ErrorType.Conflict
                : ErrorType.Validation;
        }
    }
}
