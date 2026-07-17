namespace Movie_review.DTOs.Responses
{
    public class MovieResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime ReleaseYear { get; set; }
        public double AverageRating { get; set; }
    }
}
