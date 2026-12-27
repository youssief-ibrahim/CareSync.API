using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Entities.Departments;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace CareSync.Infrastructure.Data.Configurations
{
    public class SpecialtyConfiguration : IEntityTypeConfiguration<Specialty>
    {
        public void Configure(EntityTypeBuilder<Specialty> builder)
        {
            builder.Property(s => s.NameAr)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(100);

            builder.Property(s => s.NameEn)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(100);

            builder.Property(s => s.DescriptionAr)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(1000);

            builder.Property(s => s.DescriptionEn)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(1000);

            builder.HasIndex(s => new { s.NameAr, s.DepartmentId })
                .IsUnique();

            builder.HasIndex(s => new { s.NameEn, s.DepartmentId })
                .IsUnique();

            builder.HasOne(s => s.Department)
                .WithMany(d => d.Specialties)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
