using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Departments;

namespace CareSync.Application.Specifications
{
    public class SpecialtyNameSpecifications : BaseSpecifications<Specialty, int>
    {
        public SpecialtyNameSpecifications(
            string nameAr, string nameEn, int departmentId, int? excludedId = null)
            : base(s => (s.NameAr == nameAr || s.NameEn == nameEn) &&
                s.DepartmentId == departmentId && (excludedId == null || s.Id != excludedId))
        {
        }
    }
}
