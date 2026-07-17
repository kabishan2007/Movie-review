using Movie_review.DTOs.Responses;
using Movie_review.Repositories;

namespace Movie_review.Services
{
    public class ReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IMovieRepository _movieRepository;

        public ReviewService(IReviewRepository reviewRepository, IMovieRepository movieRepository)
        {
            _reviewRepository = reviewRepository;
            _movieRepository = movieRepository;
        }
        public async Task<ReviewResponseDto> CreateReviewAsync(int UserId, int MovieId);
        
        
    }
}
