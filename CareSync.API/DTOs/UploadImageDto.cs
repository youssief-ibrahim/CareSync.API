using System.ComponentModel.DataAnnotations;

namespace CareSync.API.DTOs
{
    public class UploadImageDto
    {
        [Required]
        public IFormFile Image { get; set; } = null!;
    }
}
