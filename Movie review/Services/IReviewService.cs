using Movie_review.DTOs.Requests;
using Movie_review.DTOs.Responses;

namespace Movie_review.Services
{
    public interface IReviewService
    {
        Task<ReviewResponseDto> CreateReviewAsync(int userId, int movieId, CreateReviewRequestDto request);
    }
}
