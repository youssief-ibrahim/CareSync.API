using AutoMapper;
using CareSync.Application.DTOs.Department;
using CareSync.Application.DTOs.Doctor;
using CareSync.Application.DTOs.DoctorSchedule;
using CareSync.Application.DTOs.Specialty;
using CareSync.Domain.Entities.Departments;
using CareSync.Domain.Entities.Doctors;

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

            #region Doctor Mapping
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.ApplicationUser.FullName))
                .ForMember(dest => dest.SpecialtyName, opt => opt.MapFrom(src => src.Specialty.Name))
                .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.Specialty.DepartmentId))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Specialty.Department.Name));

            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
            #endregion

            #region DoctorSchedule Mapping
            CreateMap<DoctorSchedule, DoctorScheduleDto>();
            CreateMap<CreateOrUpdateDoctorScheduleDto, DoctorSchedule>();
            #endregion
        }
    }
}
