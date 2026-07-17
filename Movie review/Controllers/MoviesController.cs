using Microsoft.AspNetCore.Mvc;
using Movie_review.Services;


namespace Movie_review.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

      
        [HttpGet]
        public async Task<IActionResult> GetAllMovies()
        {
            var movies = await _movieService.GetAllMoviesAsync();
            return Ok(movies);
        }

        [HttpGet("{movieId}")]
        public async Task<IActionResult> GetMovieById(int movieId)
        {
            var movie = await _movieService.GetMovieByIdAsync(movieId);
            if (movie is null)
            {
                return NotFound(new { message = "Movie not found." }); 
            }
            return Ok(movie);
        }
    }
}