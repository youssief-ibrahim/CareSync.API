using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Doctors;

namespace CareSync.Application.Specifications
{
    public class DoctorBySpecialtySpecifications: BaseSpecifications<Doctor, int>
    {
        public DoctorBySpecialtySpecifications(int specialtyId) : base(d => d.SpecialtyId == specialtyId)
        {
        }
    }
}
