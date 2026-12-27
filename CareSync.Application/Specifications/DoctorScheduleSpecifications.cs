using CareSync.Domain.Entities.Doctors;

namespace CareSync.Application.Specifications
{
    public class DoctorScheduleSpecifications : BaseSpecifications<DoctorSchedule, int>
    {
        public DoctorScheduleSpecifications(int doctorId, bool includeInactive)
            : base(s => s.DoctorId == doctorId && (includeInactive || s.IsActive))
        {
        }

        public DoctorScheduleSpecifications(int id) : base(s => s.Id == id)
        {
            AddInclude(s => s.Doctor);
        }
    }
}
