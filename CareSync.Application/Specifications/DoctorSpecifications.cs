using CareSync.Application.Params;
using CareSync.Domain.Entities.Doctors;

namespace CareSync.Application.Specifications
{
    public class DoctorSpecifications : BaseSpecifications<Doctor, int>
    {
        public DoctorSpecifications(DoctorParams doctorParams) : this(doctorParams, doctorParams.Name?.Trim())
        {
        }

        private DoctorSpecifications(DoctorParams doctorParams, string? name) : base(d =>
            (string.IsNullOrEmpty(name) || d.ApplicationUser.FullName.Contains(name) || d.FullNameAr.Contains(name) ||
                d.Specialty.NameAr.Contains(name) || d.Specialty.NameEn.Contains(name) ||
                d.Specialty.Department.NameAr.Contains(name) || d.Specialty.Department.NameEn.Contains(name)) &&
            (!doctorParams.DepartmentId.HasValue || d.Specialty.DepartmentId == doctorParams.DepartmentId) &&
            (!doctorParams.SpecialtyId.HasValue || d.SpecialtyId == doctorParams.SpecialtyId) &&
            (!doctorParams.IsAvailable.HasValue || d.IsAvailable == doctorParams.IsAvailable))
        {
            AddInclude(d => d.ApplicationUser);
            AddInclude(d => d.Specialty.Department);
        }

        public DoctorSpecifications(string userId) : base(d => d.ApplicationUserId == userId)
        {
            AddInclude(d => d.ApplicationUser);
            AddInclude(d => d.Specialty.Department);
        }

        public DoctorSpecifications(int id, bool includePatient = false) : base(d => d.Id == id)
        {
            AddInclude(d => d.ApplicationUser);
            AddInclude(d => d.Specialty.Department);

            if (includePatient)
                AddInclude(d => d.ApplicationUser.Patient!);
        }
    }
}
