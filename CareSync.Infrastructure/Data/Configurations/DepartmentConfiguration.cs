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
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(d => d.NameAr)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(100);

            builder.Property(d => d.NameEn)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(100);

            builder.Property(d => d.DescriptionAr)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(1000);

            builder.Property(d => d.DescriptionEn)
                .IsRequired()
                .IsUnicode()
                .HasMaxLength(1000);

            builder.Property(d => d.PictureUrl)
                .HasMaxLength(500);

            builder.HasIndex(d => d.NameAr)
                .IsUnique();

            builder.HasIndex(d => d.NameEn)
                .IsUnique();
        }
    }
}
