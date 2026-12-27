using AutoMapper;
using CareSync.Application.DTOs.Appointment;
using CareSync.Application.DTOs.Department;
using CareSync.Application.DTOs.Doctor;
using CareSync.Application.DTOs.DoctorReview;
using CareSync.Application.DTOs.DoctorSchedule;
using CareSync.Application.DTOs.Patient;
using CareSync.Application.DTOs.Specialty;
using CareSync.Domain.Entities.Appointments;
using CareSync.Domain.Entities.Departments;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Entities.Patients;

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
            CreateMap<UpdateDoctorProfileDto, Doctor>(MemberList.Source)
                .ForSourceMember(src => src.FullName, opt => opt.DoNotValidate());
            #endregion

            #region DoctorSchedule Mapping
            CreateMap<DoctorSchedule, DoctorScheduleDto>();
            CreateMap<CreateOrUpdateDoctorScheduleDto, DoctorSchedule>();
            #endregion

            #region Patient Mapping
            CreateMap<Patient, PatientDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.ApplicationUser.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.ApplicationUser.Email));

            CreateMap<UpdatePatientDto, Patient>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ApplicationUserId, opt => opt.Ignore())
                .ForMember(dest => dest.ApplicationUser, opt => opt.Ignore())
                .ForMember(dest => dest.Appointments, opt => opt.Ignore())
                .ForMember(dest => dest.DoctorReviews, opt => opt.Ignore());
            #endregion

            #region Appointment Mapping
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.ApplicationUser.FullName))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.ApplicationUser.FullName));

            CreateMap<CreateAppointmentDto, Appointment>(MemberList.Source);
            #endregion

            #region DoctorReview Mapping
            CreateMap<DoctorReview, DoctorReviewDto>()
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.ApplicationUser.FullName))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.ApplicationUser.FullName));

            CreateMap<CreateOrUpdateDoctorReviewDto, DoctorReview>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DoctorId, opt => opt.Ignore())
                .ForMember(dest => dest.Doctor, opt => opt.Ignore())
                .ForMember(dest => dest.PatientId, opt => opt.Ignore())
                .ForMember(dest => dest.Patient, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());
            #endregion
        }
    }
}
