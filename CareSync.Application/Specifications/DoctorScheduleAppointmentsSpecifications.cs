using CareSync.Domain.Entities.Appointments;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Enums;

namespace CareSync.Application.Specifications
{
    public class DoctorScheduleAppointmentsSpecifications : BaseSpecifications<Appointment, int>
    {
        public DoctorScheduleAppointmentsSpecifications(DoctorSchedule schedule, DateOnly today, TimeOnly now)
            : base(a => a.DoctorId == schedule.DoctorId &&
                (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Confirmed) &&
                (a.AppointmentDate > today || (a.AppointmentDate == today && a.EndTime > now)) &&
                a.StartTime < schedule.EndTime && a.EndTime > schedule.StartTime)
        {
        }
    }
}
