using CareSync.Domain.Entities.Appointments;
using CareSync.Domain.Enums;

namespace CareSync.Application.Specifications
{
    public class CompletedAppointmentSpecifications : BaseSpecifications<Appointment, int>
    {
        public CompletedAppointmentSpecifications(int doctorId, int patientId)
            : base(a => a.DoctorId == doctorId && a.PatientId == patientId && a.Status == AppointmentStatus.Completed)
        {
        }
    }
}
