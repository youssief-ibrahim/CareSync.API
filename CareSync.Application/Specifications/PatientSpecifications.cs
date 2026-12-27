using CareSync.Domain.Entities.Patients;

namespace CareSync.Application.Specifications
{
    public class PatientSpecifications : BaseSpecifications<Patient, int>
    {
        public PatientSpecifications()
        {
            AddInclude(p => p.ApplicationUser);
        }

        public PatientSpecifications(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ApplicationUser);
        }

        public PatientSpecifications(string userId) : base(p => p.ApplicationUserId == userId)
        {
            AddInclude(p => p.ApplicationUser);
        }
    }
}
