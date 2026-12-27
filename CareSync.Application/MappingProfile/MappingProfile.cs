using System.Globalization;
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
            CreateMap<Department, DepartmentDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => Localize(src.NameAr, src.NameEn)))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => Localize(src.DescriptionAr, src.DescriptionEn)));

            CreateMap<Department, CreateOrUpdateDepartmentDto>();
            CreateMap<CreateOrUpdateDepartmentDto, Department>();
            #endregion

            #region Specialty Mapping
            CreateMap<Specialty, SpecialtyDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => Localize(src.NameAr, src.NameEn)))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => Localize(src.DescriptionAr, src.DescriptionEn)))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => Localize(src.Department.NameAr, src.Department.NameEn)));

            CreateMap<Specialty, CreateOrUpdateSpecialtyDto>();

            CreateMap<CreateOrUpdateSpecialtyDto, Specialty>();

            #endregion

            #region Doctor Mapping
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => Localize(src.FullNameAr, src.ApplicationUser.FullName)))
                .ForMember(dest => dest.Bio, opt => opt.MapFrom(src => Localize(src.BioAr, src.BioEn)))
                .ForMember(dest => dest.SpecialtyName, opt => opt.MapFrom(src => Localize(src.Specialty.NameAr, src.Specialty.NameEn)))
                .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.Specialty.DepartmentId))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src =>
                    Localize(src.Specialty.Department.NameAr, src.Specialty.Department.NameEn)));

            CreateMap<Doctor, DoctorProfileDto>()
                .IncludeBase<Doctor, DoctorDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.ApplicationUser.FullName));

            CreateMap<Doctor, UpdateDoctorDto>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.ApplicationUser.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.ApplicationUser.Email));

            CreateMap<CreateDoctorDto, Doctor>()
                .ForMember(dest => dest.FullNameAr, opt => opt.MapFrom(src => src.FullNameAr.Trim()));
            CreateMap<UpdateDoctorDto, Doctor>()
                .ForMember(dest => dest.FullNameAr, opt => opt.MapFrom(src => src.FullNameAr.Trim()));
            CreateMap<UpdateDoctorProfileDto, Doctor>(MemberList.Source)
                .ForMember(dest => dest.FullNameAr, opt => opt.MapFrom(src => src.FullNameAr.Trim()))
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
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src =>
                    Localize(src.Doctor.FullNameAr, src.Doctor.ApplicationUser.FullName)))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.ApplicationUser.FullName));

            CreateMap<CreateAppointmentDto, Appointment>(MemberList.Source);
            #endregion

            #region DoctorReview Mapping
            CreateMap<DoctorReview, DoctorReviewDto>()
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src =>
                    Localize(src.Doctor.FullNameAr, src.Doctor.ApplicationUser.FullName)))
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

        private static string Localize(string? arabic, string english)
        {
            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" && !string.IsNullOrWhiteSpace(arabic)
                ? arabic
                : english;
        }
    }
}
