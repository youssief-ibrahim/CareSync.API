using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;
using CareSync.Domain.Entities.Appointments;
using CareSync.Domain.Entities.Departments;
using CareSync.Domain.Entities.user;

namespace CareSync.Domain.Entities.Doctors
{
    public class Doctor : BaseEntity<int>
    {
        public string FullNameAr { get; set; } = string.Empty;
        public string BioAr { get; set; } = string.Empty;
        public string BioEn { get; set; } = string.Empty;
        public string? PictureUrl { get; set; }
        public int YearsOfExperience { get; set; }
        public decimal ConsultationFee { get; set; }
        public bool IsAvailable { get; set; } = true;

        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser ApplicationUser { get; set; } = null!;

        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; } = null!;

        public ICollection<DoctorSchedule> Schedules { get; set; }= new HashSet<DoctorSchedule>();

        public ICollection<Appointment> Appointments { get; set; }= new HashSet<Appointment>();

        public ICollection<DoctorReview> DoctorReviews { get; set; } = new HashSet<DoctorReview>();
    }
}
