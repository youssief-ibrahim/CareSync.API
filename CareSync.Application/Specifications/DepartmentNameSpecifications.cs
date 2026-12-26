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
        public DepartmentNameSpecifications(string name, int? excludedId = null)
            : base(d => d.Name == name &&(excludedId == null || d.Id != excludedId))
        {
        }
    }
}
