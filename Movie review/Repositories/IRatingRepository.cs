using Movie_review.Models;

namespace Movie_review.Repositories
{
    public interface IRatingRepository
    {
        Task<List<Rating>> GetRatingsByMovieIdAsync(int MovieId);
        Task CreateRatingAsync(Rating rating);
        Task UpdateRatingAsync(Rating rating);
        Task<Rating> GetRatingByUserAndMovieAsync(int UserId, int MovieId);
        Task<int> GetAverageRatingForMovieAsync(int MovieId);
    }
}
