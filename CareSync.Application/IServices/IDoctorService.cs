using CareSync.Application.Common;
using CareSync.Application.DTOs.Doctor;
using CareSync.Application.Params;
using System.Security.Claims;

namespace CareSync.Application.IServices
{
    public interface IDoctorService
    {
        Task<IReadOnlyList<DoctorDto>> GetAllAsync(DoctorParams doctorParams);

        Task<Result<DoctorDto>> GetByIdAsync(int id);

        Task<Result<UpdateDoctorDto>> GetForEditAsync(int id);

        Task<Result<DoctorProfileDto>> GetMyProfileAsync(ClaimsPrincipal user);

        Task<Result> UpdateMyProfileAsync(UpdateDoctorProfileDto dto, ClaimsPrincipal user);

        Task<Result<DoctorDto>> CreateAsync(CreateDoctorDto dto);

        Task<Result> UpdateAsync(int id, UpdateDoctorDto dto);

        Task<Result> DeleteAsync(int id);
    }
}
