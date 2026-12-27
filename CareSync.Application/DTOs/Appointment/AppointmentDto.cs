using CareSync.Domain.Enums;

namespace CareSync.Application.DTOs.Appointment
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public decimal ConsultationFee { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}
