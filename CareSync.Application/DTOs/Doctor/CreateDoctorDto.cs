using System.ComponentModel.DataAnnotations;

namespace CareSync.Application.DTOs.Doctor
{
    public class CreateDoctorDto : UpdateDoctorDto
    {
        [Required]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9]).+$",
            ErrorMessage = "Password must contain an uppercase letter, a lowercase letter, and a number.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
