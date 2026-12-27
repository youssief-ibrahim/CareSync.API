using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;
using CareSync.Domain.Entities.Doctors;

namespace CareSync.Domain.Entities.Departments
{
    public class Specialty: BaseEntity<int>
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public Department Department { get; set; } = null!;

        public ICollection<Doctor> Doctors { get; set; } = new HashSet<Doctor>();
    }
}
