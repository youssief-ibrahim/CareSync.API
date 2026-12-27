using CareSync.Domain.Entities.Doctors;

namespace CareSync.Application.Specifications
{
    public class ActiveDoctorSchedulesSpecifications : BaseSpecifications<DoctorSchedule, int>
    {
        public ActiveDoctorSchedulesSpecifications(int doctorId, DayOfWeek day)
            : base(s => s.DoctorId == doctorId && s.IsActive && s.DayOfWeek == day)
        {
            AddOrderAsc(s => s.StartTime);
        }
    }
}
