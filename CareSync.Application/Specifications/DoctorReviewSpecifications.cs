using CareSync.Domain.Entities.Doctors;
using System.Linq.Expressions;

namespace CareSync.Application.Specifications
{
    public class DoctorReviewSpecifications : BaseSpecifications<DoctorReview, int>
    {
        public DoctorReviewSpecifications(Expression<Func<DoctorReview, bool>> criteria) : base(criteria)
        {
            AddInclude(r => r.Doctor.ApplicationUser);
            AddInclude(r => r.Patient.ApplicationUser);
            AddOrderDec(r => r.CreatedAt);
        }
    }
}
