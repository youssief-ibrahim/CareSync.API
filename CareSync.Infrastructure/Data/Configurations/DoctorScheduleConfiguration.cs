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
    public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.HasIndex(s => new
            {
                s.DoctorId,
                s.DayOfWeek,
                s.StartTime
            }).IsUnique();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("CK_DoctorSchedule_Time",
                    "[EndTime] > [StartTime]");

                t.HasCheckConstraint("CK_DoctorSchedule_SlotDuration",
                    "[SlotDuration] > 0");
            });
        }
    }
}
