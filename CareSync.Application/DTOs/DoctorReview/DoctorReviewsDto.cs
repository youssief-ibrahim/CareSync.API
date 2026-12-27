namespace CareSync.Application.DTOs.DoctorReview
{
    public class DoctorReviewsDto
    {
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public IReadOnlyList<DoctorReviewDto> Reviews { get; set; } = [];
    }
}
