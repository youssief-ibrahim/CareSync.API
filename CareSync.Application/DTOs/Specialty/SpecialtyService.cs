using AutoMapper;
using CareSync.Application.Common;
using CareSync.Application.DTOs.Specialty;
using CareSync.Application.IServices;
using CareSync.Application.Specifications;
using CareSync.Domain.Contracts;
using CareSync.Domain.Entities.Departments;
using CareSync.Domain.Entities.Doctors;

namespace CareSync.Application.Services
{
    public class SpecialtyService : ISpecialtyService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SpecialtyService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<IReadOnlyList<SpecialtyDto>> GetAllAsync()
        {
            var spec = new SpecialtySpecifications();

            var specialties = await unitOfWork.GetRepository<Specialty, int>() .GetAllWithSpecificationAsync(spec);

            return mapper.Map<IReadOnlyList<SpecialtyDto>>(specialties);
        }

        public async Task<Result<SpecialtyDto>> GetByIdAsync(int id)
        {
            var spec = new SpecialtySpecifications(id);

            var specialty = await unitOfWork.GetRepository<Specialty, int>().GetWithSpecificationAsync(spec);

            if (specialty == null)
                return Result<SpecialtyDto>.Failure("Specialty not found.", ErrorType.NotFound);

            return Result<SpecialtyDto>.Success( mapper.Map<SpecialtyDto>(specialty));
        }

        public async Task<Result<CreateOrUpdateSpecialtyDto>> GetForEditAsync(int id)
        {
            var specialty = await unitOfWork.GetRepository<Specialty, int>().GetByIdAsync(id);

            if (specialty == null)
                return Result<CreateOrUpdateSpecialtyDto>.Failure("Specialty not found.", ErrorType.NotFound);

            return Result<CreateOrUpdateSpecialtyDto>.Success( mapper.Map<CreateOrUpdateSpecialtyDto>(specialty));
        }

        public async Task<Result<SpecialtyDto>> CreateAsync(CreateOrUpdateSpecialtyDto dto)
        {
            var department = await unitOfWork.GetRepository<Department, int>().GetByIdAsync(dto.DepartmentId);

            if (department == null)
                return Result<SpecialtyDto>.Failure("Department not found.", ErrorType.NotFound);

            var spec = new SpecialtyNameSpecifications(dto.NameAr, dto.NameEn, dto.DepartmentId);

            var exists = await unitOfWork.GetRepository<Specialty, int>().AnyAsync(spec);

            if (exists)
                return Result<SpecialtyDto>.Failure("Specialty name already exists in this department.", ErrorType.Conflict);

            var specialty = mapper.Map<Specialty>(dto);

            specialty.Department = department;

            await unitOfWork.GetRepository<Specialty, int>().AddAsync(specialty);

            await unitOfWork.SaveChangesAsync();

            return Result<SpecialtyDto>.Success( mapper.Map<SpecialtyDto>(specialty));
        }

        public async Task<Result> UpdateAsync(int id, CreateOrUpdateSpecialtyDto dto)
        {
            var specialty = await unitOfWork.GetRepository<Specialty, int>().GetByIdAsync(id);

            if (specialty == null)
                return Result.Failure("Specialty not found.", ErrorType.NotFound);

            var department = await unitOfWork.GetRepository<Department, int>().GetByIdAsync(dto.DepartmentId);

            if (department == null)
                return Result.Failure("Department not found.", ErrorType.NotFound);

            var spec = new SpecialtyNameSpecifications(dto.NameAr, dto.NameEn, dto.DepartmentId, id);

            var exists = await unitOfWork .GetRepository<Specialty, int>() .AnyAsync(spec);

            if (exists)
                return Result.Failure("Specialty name already exists in this department.",ErrorType.Conflict);

            mapper.Map(dto, specialty);

            specialty.Department = department;

            unitOfWork.GetRepository<Specialty, int>().Update(specialty);

            await unitOfWork.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var specialty = await unitOfWork.GetRepository<Specialty, int>().GetByIdAsync(id);

            if (specialty == null)
                return Result.Failure("Specialty not found.", ErrorType.NotFound);

            var spec = new DoctorBySpecialtySpecifications(id);

            var hasDoctors = await unitOfWork .GetRepository<Doctor, int>() .AnyAsync(spec);

            if (hasDoctors)
                return Result.Failure( "Cannot delete a specialty that contains doctors.", ErrorType.Conflict);

            unitOfWork.GetRepository<Specialty, int>().Delete(specialty);

            await unitOfWork.SaveChangesAsync();

            return Result.Success();
        }
    }
}