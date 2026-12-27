using CareSync.Domain.Entities.Appointments;
using CareSync.Domain.Enums;

namespace CareSync.Application.Specifications
{
    public class BookedAppointmentsSpecifications : BaseSpecifications<Appointment, int>
    {
        public BookedAppointmentsSpecifications(int doctorId, DateOnly date)
            : base(a => a.DoctorId == doctorId && a.AppointmentDate == date && a.Status != AppointmentStatus.Cancelled)
        {
        }

        public BookedAppointmentsSpecifications(int doctorId, int patientId, DateOnly date, TimeOnly start, TimeOnly end)
            : base(a => a.AppointmentDate == date && a.Status != AppointmentStatus.Cancelled &&
                (a.DoctorId == doctorId || a.PatientId == patientId) && a.StartTime < end && a.EndTime > start)
        {
        }
    }
}
