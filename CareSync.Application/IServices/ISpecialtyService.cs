using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Application.Common;
using CareSync.Application.DTOs.Specialty;

namespace CareSync.Application.IServices
{
    public interface ISpecialtyService
    {
        Task<IReadOnlyList<SpecialtyDto>> GetAllAsync();

        Task<Result<SpecialtyDto>> GetByIdAsync(int id);

        Task<Result<CreateOrUpdateSpecialtyDto>> GetForEditAsync(int id);

        Task<Result<SpecialtyDto>> CreateAsync(CreateOrUpdateSpecialtyDto dto);

        Task<Result> UpdateAsync(int id, CreateOrUpdateSpecialtyDto dto);

        Task<Result> DeleteAsync(int id);
    }
}
