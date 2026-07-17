using Movie_review.DTOs.Responses;

namespace Movie_review.Services
{
    public interface IMovieService
    {
        Task <List<MovieResponseDto>> GetAllMoviesAsync();
        Task<MovieResponseDto> GetMovieByIdAsync(int Id);
    }
}
