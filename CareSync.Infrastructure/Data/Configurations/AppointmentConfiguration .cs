using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Appointments;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CareSync.Infrastructure.Data.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.Property(a => a.Notes)
                .HasMaxLength(1000);

            builder.Property(a => a.ConsultationFee)
                .HasPrecision(18, 2);

            builder.HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => new
            {
                a.DoctorId,
                a.AppointmentDate,
                a.StartTime
            })
            .IsUnique()
            .HasFilter("[Status] <> 3");

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Appointment_Time",
                    "[EndTime] > [StartTime]");

                t.HasCheckConstraint("CK_Appointment_ConsultationFee",
                    "[ConsultationFee] >= 0");
            });
        }
    }
}
