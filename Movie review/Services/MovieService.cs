using Movie_review.DTOs.Responses;
using Movie_review.Repositories;

namespace Movie_review.Services
{
    public class MovieService   : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }
        public async Task<List<MovieResponseDto>> GetAllMoviesAsync()
        {
            var Movie = await _movieRepository.GetAllMoviesAsync();
            return Movie.Select(movie => new MovieResponseDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                ReleaseYear = movie.ReleaseYear,
                AverageRating = movie.AverageRating
            }).ToList();

        }

        public async Task<MovieResponseDto> GetMovieByIdAsync(int Id)
        {
            var Movie = await _movieRepository.GetMovieByIdAsync(Id);
            Models.Movie movie = Movie;
            if (movie == null)
            {
                return null;
            }
            return new MovieResponseDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                ReleaseYear = movie.ReleaseYear,       
                AverageRating = movie.AverageRating
            };

        }
    }
}
