using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CareSync.Domain.Common;

namespace CareSync.Domain.Entities.Doctors
{
    public class DoctorSchedule : BaseEntity<int>
    {
        public DayOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int SlotDuration { get; set; } = 30; // مده الكشف
        public bool IsActive { get; set; } = true;

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;
    }
}
