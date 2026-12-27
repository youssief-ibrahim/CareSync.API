using System.ComponentModel.DataAnnotations;

namespace CareSync.Application.DTOs.DoctorSchedule
{
    public class CreateOrUpdateDoctorScheduleDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid doctor ID.")]
        public int DoctorId { get; set; }

        [EnumDataType(typeof(DayOfWeek))]
        public required DayOfWeek DayOfWeek { get; set; }

        public required TimeOnly StartTime { get; set; }
        public required TimeOnly EndTime { get; set; }

        [Range(1, 1439, ErrorMessage = "Slot duration must be between 1 and 1439 minutes.")]
        public int SlotDuration { get; set; } = 30;

        public bool IsActive { get; set; } = true;
    }
}
