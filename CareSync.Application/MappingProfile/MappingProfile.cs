using AutoMapper;
using CareSync.Application.DTOs.Department;
using CareSync.Application.DTOs.Specialty;
using CareSync.Domain.Entities.Departments;

namespace CareSync.Application.MappingProfile
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Department Mapping
            CreateMap<Department, DepartmentDto>();
            CreateMap<CreateOrUpdateDepartmentDto, Department>();
            #endregion

            #region Specialty Mapping
            CreateMap<Specialty, SpecialtyDto>()
            .ForMember(dest => dest.DepartmentName,opt => opt.MapFrom(src => src.Department.Name));

            CreateMap<CreateOrUpdateSpecialtyDto, Specialty>();

            #endregion
        }
    }
}