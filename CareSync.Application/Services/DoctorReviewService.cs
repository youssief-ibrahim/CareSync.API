using AutoMapper;
using CareSync.Application.Common;
using CareSync.Application.DTOs.DoctorReview;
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

namespace CareSync.Application.Services
{
    public class DoctorReviewService : IDoctorReviewService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public DoctorReviewService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<Result<DoctorReviewsDto>> GetByDoctorIdAsync(int doctorId)
        {
            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetByIdAsync(doctorId);

            if (doctor == null)
                return Result<DoctorReviewsDto>.Failure("Doctor not found.", ErrorType.NotFound);

            var spec = new DoctorReviewSpecifications(r => r.DoctorId == doctorId);
            var reviews = await unitOfWork.GetRepository<DoctorReview, int>().GetAllWithSpecificationAsync(spec);

            return Result<DoctorReviewsDto>.Success(new DoctorReviewsDto
            {
                AverageRating = reviews.Count == 0 ? 0 : reviews.Average(r => r.Rating),
                TotalReviews = reviews.Count,
                Reviews = mapper.Map<IReadOnlyList<DoctorReviewDto>>(reviews)
            });
        }

        public async Task<Result<IReadOnlyList<DoctorReviewDto>>> GetMyReviewsAsync(ClaimsPrincipal user)
        {
            var userId = GetPatientUserId(user);

            if (userId == null)
                return Result<IReadOnlyList<DoctorReviewDto>>.Failure("Invalid patient identity.", ErrorType.Unauthorized);

            var spec = new DoctorReviewSpecifications(r => r.Patient.ApplicationUserId == userId);
            var reviews = await unitOfWork.GetRepository<DoctorReview, int>().GetAllWithSpecificationAsync(spec);

            return Result<IReadOnlyList<DoctorReviewDto>>.Success(mapper.Map<IReadOnlyList<DoctorReviewDto>>(reviews));
        }

        public async Task<Result<DoctorReviewDto>> CreateAsync(CreateOrUpdateDoctorReviewDto dto, ClaimsPrincipal user)
        {
            var userId = GetPatientUserId(user);

            if (userId == null)
                return Result<DoctorReviewDto>.Failure("Invalid patient identity.", ErrorType.Unauthorized);

            if (!dto.DoctorId.HasValue)
                return Result<DoctorReviewDto>.Failure("Doctor ID is required.", ErrorType.Validation);

            var patientSpec = new PatientSpecifications(userId);
            var patient = await unitOfWork.GetRepository<Patient, int>().GetWithSpecificationAsync(patientSpec);

            if (patient == null)
                return Result<DoctorReviewDto>.Failure("Patient not found.", ErrorType.NotFound);

            var doctorSpec = new DoctorSpecifications(dto.DoctorId.Value);
            var doctor = await unitOfWork.GetRepository<Doctor, int>().GetWithSpecificationAsync(doctorSpec);

            if (doctor == null)
                return Result<DoctorReviewDto>.Failure("Doctor not found.", ErrorType.NotFound);

            if (doctor.ApplicationUserId == userId)
                return Result<DoctorReviewDto>.Failure("You cannot review yourself.", ErrorType.Forbidden);

            var appointmentSpec = new CompletedAppointmentSpecifications(doctor.Id, patient.Id);

            if (!await unitOfWork.GetRepository<Appointment, int>().AnyAsync(appointmentSpec))
                return Result<DoctorReviewDto>.Failure("A completed appointment with this doctor is required.", ErrorType.Forbidden);

            var spec = new DoctorReviewSpecifications(r => r.DoctorId == doctor.Id && r.PatientId == patient.Id);

            if (await unitOfWork.GetRepository<DoctorReview, int>().AnyAsync(spec))
                return Result<DoctorReviewDto>.Failure("You have already reviewed this doctor.", ErrorType.Conflict);

            var review = mapper.Map<DoctorReview>(dto);
            review.DoctorId = doctor.Id;
            review.Doctor = doctor;
            review.PatientId = patient.Id;
            review.Patient = patient;

            await unitOfWork.GetRepository<DoctorReview, int>().AddAsync(review);

            try
            {
                await unitOfWork.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (ex.GetBaseException() is DbException error &&
                error.GetType().GetProperty("Number")?.GetValue(error) is 2601 or 2627)
            {
                return Result<DoctorReviewDto>.Failure("You have already reviewed this doctor.", ErrorType.Conflict);
            }

            return Result<DoctorReviewDto>.Success(mapper.Map<DoctorReviewDto>(review));
        }

        public async Task<Result> UpdateAsync(int id, CreateOrUpdateDoctorReviewDto dto, ClaimsPrincipal user)
        {
            var spec = new DoctorReviewSpecifications(r => r.Id == id);
            var review = await unitOfWork.GetRepository<DoctorReview, int>().GetWithSpecificationAsync(spec);

            if (review == null)
                return Result.Failure("Review not found.", ErrorType.NotFound);

            if (!IsOwner(review, user))
                return Result.Failure("You cannot update this review.", ErrorType.Forbidden);

            if (dto.DoctorId.HasValue && dto.DoctorId != review.DoctorId)
                return Result.Failure("The doctor cannot be changed.", ErrorType.Validation);

            mapper.Map(dto, review);

            unitOfWork.GetRepository<DoctorReview, int>().Update(review);
            await unitOfWork.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id, ClaimsPrincipal user)
        {
            var spec = new DoctorReviewSpecifications(r => r.Id == id);
            var review = await unitOfWork.GetRepository<DoctorReview, int>().GetWithSpecificationAsync(spec);

            if (review == null)
                return Result.Failure("Review not found.", ErrorType.NotFound);

            var isAdmin = user.Identity?.IsAuthenticated == true && user.IsInRole(nameof(UserRole.Admin));

            if (review.Doctor.ApplicationUserId == user.FindFirst(ClaimTypes.NameIdentifier)?.Value ||
                (!isAdmin && !IsOwner(review, user)))
                return Result.Failure("You cannot delete this review.", ErrorType.Forbidden);

            unitOfWork.GetRepository<DoctorReview, int>().Delete(review);
            await unitOfWork.SaveChangesAsync();

            return Result.Success();
        }

        private static string? GetPatientUserId(ClaimsPrincipal user)
        {
            if (user.Identity?.IsAuthenticated != true || !user.IsInRole(nameof(UserRole.Patient)))
                return null;

            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrWhiteSpace(userId) ? null : userId;
        }

        private static bool IsOwner(DoctorReview review, ClaimsPrincipal user)
        {
            var userId = GetPatientUserId(user);
            return userId != null && review.Patient.ApplicationUserId == userId && review.Doctor.ApplicationUserId != userId;
        }
    }
}
