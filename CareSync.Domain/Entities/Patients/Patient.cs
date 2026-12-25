using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;
using CareSync.Domain.Entities.Appointments;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Entities.user;

namespace CareSync.Domain.Entities.Patients
{
    public class Patient : BaseEntity<int>
    {
        public DateOnly? DateOfBirth { get; set; }
        public string? Address { get; set; }

        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser ApplicationUser { get; set; } = null!;
        public ICollection<Appointment> Appointments { get; set; }= new HashSet<Appointment>();
        public ICollection<DoctorReview> DoctorReviews { get; set; } = new HashSet<DoctorReview>();
    }
}
