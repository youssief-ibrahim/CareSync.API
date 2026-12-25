using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Entities.Patients;
using CareSync.Domain.Enums;

namespace CareSync.Domain.Entities.Appointments
{
    public class Appointment : BaseEntity<int>
    {
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public decimal ConsultationFee { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
    }
}
