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
    public class DoctorReviewConfiguration : IEntityTypeConfiguration<DoctorReview>
    {
        public void Configure(EntityTypeBuilder<DoctorReview> builder)
        {
            builder.Property(r => r.Comment)
                .HasMaxLength(1000);

            builder.HasOne(r => r.Doctor)
                .WithMany(d => d.DoctorReviews)
                .HasForeignKey(r => r.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Patient)
                .WithMany(p => p.DoctorReviews)
                .HasForeignKey(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => new
            {
                r.DoctorId,
                r.PatientId
            }).IsUnique();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_DoctorReview_Rating",
                    "[Rating] BETWEEN 1 AND 5");
            });
        }
    }
}
