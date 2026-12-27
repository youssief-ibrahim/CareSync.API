using CareSync.Application.Common;
using CareSync.Application.DTOs.Doctor;
using CareSync.Application.Params;

namespace CareSync.Application.IServices
{
    public interface IDoctorService
    {
        Task<IReadOnlyList<DoctorDto>> GetAllAsync(DoctorParams doctorParams);

        Task<Result<DoctorDto>> GetByIdAsync(int id);

        Task<Result<DoctorDto>> CreateAsync(CreateDoctorDto dto);

        Task<Result> UpdateAsync(int id, UpdateDoctorDto dto);

        Task<Result> DeleteAsync(int id);
    }
}
