using System.ComponentModel.DataAnnotations;

namespace CareSync.Application.DTOs.Doctor
{
    public class UpdateDoctorDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string FullNameAr { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(256)]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string BioAr { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string BioEn { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int YearsOfExperience { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
        public decimal ConsultationFee { get; set; }

        public bool IsAvailable { get; set; } = true;

        [Range(1, int.MaxValue, ErrorMessage = "Invalid specialty ID.")]
        public int SpecialtyId { get; set; }

        public string? PictureUrl { get; set; }
    }
}
