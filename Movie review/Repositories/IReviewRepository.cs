using Movie_review.Models;

namespace Movie_review.Repositories
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetReviewsByMovieIdAsync(int movieId);
        Task<List<Review>> GetReviewByUserIdAsync(int UserId);
        Task <Review>GetReviewByIdAsync(int Id);
        Task CreateReviewAsync(Review review);
        Task UpdateReviewByIdAsync(Review review);
        Task DeleteReviewByIdAsync(Review review);




    }
}
