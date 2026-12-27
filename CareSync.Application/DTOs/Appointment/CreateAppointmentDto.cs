using System.ComponentModel.DataAnnotations;

namespace CareSync.Application.DTOs.Appointment
{
    public class CreateAppointmentDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid doctor ID.")]
        public int DoctorId { get; set; }

        public required DateOnly AppointmentDate { get; set; }
        public required TimeOnly StartTime { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}
