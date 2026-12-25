using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Appointments;
using CareSync.Domain.Entities.Departments;
using CareSync.Domain.Entities.Doctors;
using CareSync.Domain.Entities.Patients;
using CareSync.Domain.Entities.user;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CareSync.Infrastructure.Data.DbContext
{
    public class CareSyncDbContext : IdentityDbContext<ApplicationUser>
    {
        public CareSyncDbContext(DbContextOptions<CareSyncDbContext> options): base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(CareSyncDbContext).Assembly);
        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Specialty> Specialties { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<DoctorReview> DoctorReviews { get; set; }
    }
}
