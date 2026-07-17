namespace Movie_review.DTOs.Responses
{
    public class RatingResponseDto
    {
        public int Score { get; set; }
        public int MovieId { get; set; }
        public int UserId { get; set; }
        public int AverageRating { get; set; }
    }
}
