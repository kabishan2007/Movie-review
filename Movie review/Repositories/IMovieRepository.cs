using Movie_review.Models;

namespace Movie_review.Repositories
{
    public interface IMovieRepository
    {
        Task<Movie> GetMovieByIdAsync(int Id);
        Task<List<Movie>> GetAllMoviesAsync();
        Task UpdateMovieAsync(Movie movie);
    }
}
