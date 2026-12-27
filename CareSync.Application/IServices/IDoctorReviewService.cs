using CareSync.Application.Common;
using CareSync.Application.DTOs.DoctorReview;
using System.Security.Claims;

namespace CareSync.Application.IServices
{
    public interface IDoctorReviewService
    {
        Task<Result<DoctorReviewsDto>> GetByDoctorIdAsync(int doctorId);

        Task<Result<IReadOnlyList<DoctorReviewDto>>> GetMyReviewsAsync(ClaimsPrincipal user);

        Task<Result<DoctorReviewDto>> CreateAsync(CreateOrUpdateDoctorReviewDto dto, ClaimsPrincipal user);

        Task<Result> UpdateAsync(int id, CreateOrUpdateDoctorReviewDto dto, ClaimsPrincipal user);

        Task<Result> DeleteAsync(int id, ClaimsPrincipal user);
    }
}
