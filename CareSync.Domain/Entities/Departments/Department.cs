using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;

namespace CareSync.Domain.Entities.Departments
{
    public class Department:BaseEntity<int>
    {
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public string DescriptionAr { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public string? PictureUrl { get; set; }

        public ICollection<Specialty> Specialties { get; set; }= new HashSet<Specialty>();
    }
}
