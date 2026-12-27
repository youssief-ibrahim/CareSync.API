using System.ComponentModel.DataAnnotations;

namespace CareSync.Application.DTOs.DoctorReview
{
    public class CreateOrUpdateDoctorReviewDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Invalid doctor ID.")]
        public int? DoctorId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }
    }
}
