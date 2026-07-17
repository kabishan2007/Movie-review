using Microsoft.VisualBasic;

namespace Movie_review.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateAndTime ReleaseYear { get; set; }
        public int AverageRating { get; set; }
        public DateTime CreatedAt { get; set; }
        public ICollection<Rating> Ratings { get; set; }
        public ICollection<Review> Reviews { get; set; }



    }
}
