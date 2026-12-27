using CareSync.Domain.Entities.Doctors;

namespace CareSync.Application.Specifications
{
    public class DoctorRelatedRecordsSpecifications : BaseSpecifications<Doctor, int>
    {
        public DoctorRelatedRecordsSpecifications(int id) : base(d => d.Id == id &&
            (d.Schedules.Any() || d.Appointments.Any() || d.DoctorReviews.Any()))
        {
        }
    }
}
