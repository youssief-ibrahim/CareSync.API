using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Application.Common;
using CareSync.Application.DTOs.Department;

namespace CareSync.Application.IServices
{
    public interface IDepartmentService
    {
        Task<IReadOnlyList<DepartmentDto>> GetAllAsync();

        Task<Result<DepartmentDto>> GetByIdAsync(int id);

        Task<Result<CreateOrUpdateDepartmentDto>> GetForEditAsync(int id);

        Task<Result<DepartmentDto>> CreateAsync(CreateOrUpdateDepartmentDto dto);

        Task<Result> UpdateAsync(int id, CreateOrUpdateDepartmentDto dto);

        Task<Result> DeleteAsync(int id);
    }
}
