using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Departments;

namespace CareSync.Application.Specifications
{
    public class SpecialtySpecifications : BaseSpecifications<Specialty, int>
    {
        public SpecialtySpecifications()
        {
            AddInclude(s => s.Department);
        }

        public SpecialtySpecifications(int id) : base(s => s.Id == id)
        {
            AddInclude(s => s.Department);
        }
    }
}
