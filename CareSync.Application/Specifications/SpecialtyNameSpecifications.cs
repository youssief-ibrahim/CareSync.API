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
            string name, int departmentId, int? excludedId = null)
            : base(s => s.Name == name && s.DepartmentId == departmentId && (excludedId == null || s.Id != excludedId))
        {
        }
    }
}
