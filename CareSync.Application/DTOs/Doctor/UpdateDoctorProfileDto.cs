using System.ComponentModel.DataAnnotations;

namespace CareSync.Application.DTOs.Doctor
{
    public class UpdateDoctorProfileDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string FullNameAr { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string BioAr { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string BioEn { get; set; } = string.Empty;
    }
}
