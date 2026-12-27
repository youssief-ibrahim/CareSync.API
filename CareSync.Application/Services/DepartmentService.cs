using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CareSync.Application.Common;
using CareSync.Application.DTOs.Department;
using CareSync.Application.IServices;
using CareSync.Application.Specifications;
using CareSync.Domain.Contracts;
using CareSync.Domain.Entities.Departments;

namespace CareSync.Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public DepartmentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<IReadOnlyList<DepartmentDto>> GetAllAsync()
        {
            var departments = await unitOfWork.GetRepository<Department, int>().GetAllAsync();
            return mapper.Map<IReadOnlyList<DepartmentDto>>(departments);
        }

        public async Task<Result<DepartmentDto>> GetByIdAsync(int id)
        {
            var department = await unitOfWork.GetRepository<Department, int>().GetByIdAsync(id);

            if (department == null)
                return Result<DepartmentDto>.Failure("Department not found.", ErrorType.NotFound);

            return Result<DepartmentDto>.Success(mapper.Map<DepartmentDto>(department));
        }

        public async Task<Result<CreateOrUpdateDepartmentDto>> GetForEditAsync(int id)
        {
            var department = await unitOfWork.GetRepository<Department, int>().GetByIdAsync(id);

            if (department == null)
                return Result<CreateOrUpdateDepartmentDto>.Failure("Department not found.", ErrorType.NotFound);

            return Result<CreateOrUpdateDepartmentDto>.Success(mapper.Map<CreateOrUpdateDepartmentDto>(department));
        }

        public async Task<Result<DepartmentDto>> CreateAsync(CreateOrUpdateDepartmentDto dto)
        {
            var spec = new DepartmentNameSpecifications(dto.NameAr, dto.NameEn);

            var exists = await unitOfWork.GetRepository<Department, int>().AnyAsync(spec);

            if (exists)  return Result<DepartmentDto>.Failure("Department name already exists.", ErrorType.Conflict);

            var department = mapper.Map<Department>(dto);

            await unitOfWork.GetRepository<Department, int>().AddAsync(department);

            await unitOfWork.SaveChangesAsync();

            return Result<DepartmentDto>.Success( mapper.Map<DepartmentDto>(department));
        }

        public async Task<Result> UpdateAsync(int id, CreateOrUpdateDepartmentDto dto)
        {
            var department = await unitOfWork.GetRepository<Department, int>() .GetByIdAsync(id);

            if (department == null)
                return Result.Failure("Department not found.", ErrorType.NotFound);

            var spec = new DepartmentNameSpecifications(dto.NameAr, dto.NameEn, id);

            var exists = await unitOfWork.GetRepository<Department, int>().AnyAsync(spec);

            if (exists)
                return Result.Failure("Department name already exists.", ErrorType.Conflict);

            mapper.Map(dto, department);

            unitOfWork.GetRepository<Department, int>().Update(department);

            await unitOfWork.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var department = await unitOfWork.GetRepository<Department, int>().GetByIdAsync(id);

            if (department == null)
                return Result.Failure("Department not found.", ErrorType.NotFound);

            var spec = new SpecialtyByDepartmentSpecifications(id);

            var hasSpecialties = await unitOfWork.GetRepository<Specialty, int>().AnyAsync(spec);

            if (hasSpecialties)
                return Result.Failure( "Cannot delete a department that contains specialties.", ErrorType.Conflict);

            unitOfWork.GetRepository<Department, int>().Delete(department);

            await unitOfWork.SaveChangesAsync();

            return Result.Success();
        }
    }
}
