using CareSync.Application.Common;
using CareSync.Application.DTOs.Patient;
using System.Security.Claims;

namespace CareSync.Application.IServices
{
    public interface IPatientService
    {
        Task<IReadOnlyList<PatientDto>> GetAllAsync();

        Task<Result<PatientDto>> GetByIdAsync(int id);

        Task<Result<PatientDto>> GetMyProfileAsync(ClaimsPrincipal user);

        Task<Result> UpdateMyProfileAsync(UpdatePatientDto dto, ClaimsPrincipal user);
    }
}
