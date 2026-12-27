using CareSync.Application.Common;
using CareSync.Application.DTOs.DoctorSchedule;
using System.Security.Claims;

namespace CareSync.Application.IServices
{
    public interface IDoctorScheduleService
    {
        Task<Result<IReadOnlyList<DoctorScheduleDto>>> GetByDoctorIdAsync(int doctorId, ClaimsPrincipal user);

        Task<Result<DoctorScheduleDto>> GetByIdAsync(int id, ClaimsPrincipal user);

        Task<Result<DoctorScheduleDto>> CreateAsync(CreateOrUpdateDoctorScheduleDto dto, ClaimsPrincipal user);

        Task<Result> UpdateAsync(int id, CreateOrUpdateDoctorScheduleDto dto, ClaimsPrincipal user);

        Task<Result> DeleteAsync(int id, ClaimsPrincipal user);
    }
}
