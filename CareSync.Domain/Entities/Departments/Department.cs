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
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? PictureUrl { get; set; }

        public ICollection<Specialty> Specialties { get; set; }= new HashSet<Specialty>();
    }
}
