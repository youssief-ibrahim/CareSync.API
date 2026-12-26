using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Departments;

namespace CareSync.Application.Specifications
{
    public class SpecialtyByDepartmentSpecifications: BaseSpecifications<Specialty, int>
    {
        public SpecialtyByDepartmentSpecifications(int departmentId)
            : base(s => s.DepartmentId == departmentId)
        {
        }
    }
}
