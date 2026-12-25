using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Entities.Patients;
using Microsoft.AspNetCore.Identity;

namespace CareSync.Domain.Entities.user
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public Doctor? Doctor { get; set; }
        public Patient? Patient { get; set; }
    }
}
