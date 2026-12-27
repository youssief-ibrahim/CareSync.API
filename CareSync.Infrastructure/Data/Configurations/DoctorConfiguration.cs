using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Doctors;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CareSync.Infrastructure.Data.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.FullNameAr)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(200);

            builder.Property(d => d.BioAr)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(2000);

            builder.Property(d => d.BioEn)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(2000);

            builder.Property(d => d.PictureUrl)
                .HasMaxLength(500);

            builder.Property(d => d.ConsultationFee)
                .HasPrecision(18, 2);

            builder.HasOne(d => d.ApplicationUser)
                .WithOne(u => u.Doctor)
                .HasForeignKey<Doctor>(d => d.ApplicationUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.Specialty)
                .WithMany(s => s.Doctors)
                .HasForeignKey(d => d.SpecialtyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
