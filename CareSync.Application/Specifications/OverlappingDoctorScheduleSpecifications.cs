using CareSync.Application.DTOs.DoctorSchedule;
using CareSync.Domain.Entities.Doctors;

namespace CareSync.Application.Specifications
{
    public class OverlappingDoctorScheduleSpecifications : BaseSpecifications<DoctorSchedule, int>
    {
        public OverlappingDoctorScheduleSpecifications(CreateOrUpdateDoctorScheduleDto dto, int? excludeId = null)
            : base(s => s.DoctorId == dto.DoctorId && s.DayOfWeek == dto.DayOfWeek &&
                (!excludeId.HasValue || s.Id != excludeId) &&
                s.StartTime < dto.EndTime && s.EndTime > dto.StartTime)
        {
        }
    }
}
