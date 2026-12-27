using AutoMapper;
using CareSync.Application.Common;
using CareSync.Application.DTOs.Patient;
using CareSync.Application.IServices;
using CareSync.Application.Specifications;
using CareSync.Domain.Contracts;
using CareSync.Domain.Entities.Patients;
using CareSync.Domain.Entities.user;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using System.Transactions;

namespace CareSync.Application.Services
{
    public class PatientService : IPatientService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly UserManager<ApplicationUser> userManager;

        public PatientService(IUnitOfWork unitOfWork, IMapper mapper, UserManager<ApplicationUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.userManager = userManager;
        }

        public async Task<IReadOnlyList<PatientDto>> GetAllAsync()
        {
            var spec = new PatientSpecifications();

            var patients = await unitOfWork.GetRepository<Patient, int>().GetAllWithSpecificationAsync(spec);

            return mapper.Map<IReadOnlyList<PatientDto>>(patients);
        }

        public async Task<Result<PatientDto>> GetByIdAsync(int id)
        {
            var spec = new PatientSpecifications(id);

            var patient = await unitOfWork.GetRepository<Patient, int>().GetWithSpecificationAsync(spec);

            if (patient == null)
                return Result<PatientDto>.Failure("Patient not found.", ErrorType.NotFound);

            return Result<PatientDto>.Success(mapper.Map<PatientDto>(patient));
        }

        public async Task<Result<PatientDto>> GetMyProfileAsync(ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return Result<PatientDto>.Failure("Invalid user identifier.", ErrorType.Unauthorized);

            var spec = new PatientSpecifications(userId);

            var patient = await unitOfWork.GetRepository<Patient, int>().GetWithSpecificationAsync(spec);

            if (patient == null)
                return Result<PatientDto>.Failure("Patient not found.", ErrorType.NotFound);

            return Result<PatientDto>.Success(mapper.Map<PatientDto>(patient));
        }

        public async Task<Result> UpdateMyProfileAsync(UpdatePatientDto dto, ClaimsPrincipal user)
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return Result.Failure("Invalid user identifier.", ErrorType.Unauthorized);

            if (dto.DateOfBirth > DateOnly.FromDateTime(DateTime.Now))
                return Result.Failure("Date of birth cannot be in the future.", ErrorType.Validation);

            using var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var spec = new PatientSpecifications(userId);

            var patient = await unitOfWork.GetRepository<Patient, int>().GetWithSpecificationAsync(spec);

            if (patient == null)
                return Result.Failure("Patient not found.", ErrorType.NotFound);

            var applicationUser = patient.ApplicationUser;
            var fullName = dto.FullName.Trim();

            if (applicationUser.FullName != fullName)
            {
                applicationUser.FullName = fullName;

                var identityResult = await userManager.UpdateAsync(applicationUser);

                if (!identityResult.Succeeded)
                {
                    var errors = string.Join(", ", identityResult.Errors.Select(e => e.Description));
                    var errorType = identityResult.Errors.Any(e => e.Code == "ConcurrencyFailure")
                        ? ErrorType.Conflict
                        : ErrorType.Validation;

                    return Result.Failure(errors, errorType);
                }
            }

            mapper.Map(dto, patient);

            unitOfWork.GetRepository<Patient, int>().Update(patient);
            await unitOfWork.SaveChangesAsync();

            transaction.Complete();

            return Result.Success();
        }
    }
}
