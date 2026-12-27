using System.ComponentModel.DataAnnotations;

namespace CareSync.Application.DTOs.Patient
{
    public class UpdatePatientDto
    {
        [Required(ErrorMessage = "Full name is required.")]
        public string FullName { get; set; } = string.Empty;

        public DateOnly? DateOfBirth { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }
    }
}
