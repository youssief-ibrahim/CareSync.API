using CareSync.Domain.Entities.Appointments;
using System.Linq.Expressions;

namespace CareSync.Application.Specifications
{
    public class AppointmentSpecifications : BaseSpecifications<Appointment, int>
    {
        public AppointmentSpecifications() : this(null)
        {
        }

        public AppointmentSpecifications(int id) : this(a => a.Id == id)
        {
        }

        public AppointmentSpecifications(string userId, bool isPatient, bool isDoctor)
            : this(a => (isPatient && a.Patient.ApplicationUserId == userId) ||
                        (isDoctor && a.Doctor.ApplicationUserId == userId))
        {
        }

        private AppointmentSpecifications(Expression<Func<Appointment, bool>>? criteria) : base(criteria)
        {
            AddInclude(a => a.Doctor.ApplicationUser);
            AddInclude(a => a.Patient.ApplicationUser);
        }
    }
}
