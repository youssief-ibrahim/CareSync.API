using System.ComponentModel.DataAnnotations;

namespace CareSync.Application.DTOs.Doctor
{
    public class UpdateDoctorProfileDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Bio { get; set; } = string.Empty;
    }
}
