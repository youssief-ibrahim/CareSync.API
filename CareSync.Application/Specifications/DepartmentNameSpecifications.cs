using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Departments;

namespace CareSync.Application.Specifications
{
    public class DepartmentNameSpecifications : BaseSpecifications<Department, int>
    {
        public DepartmentNameSpecifications(string nameAr, string nameEn, int? excludedId = null)
            : base(d => (d.NameAr == nameAr || d.NameEn == nameEn) &&
                (excludedId == null || d.Id != excludedId))
        {
        }
    }
}
