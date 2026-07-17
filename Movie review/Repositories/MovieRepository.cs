using Microsoft.EntityFrameworkCore;
using Movie_review.Data;
using Movie_review.Models;

namespace Movie_review.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _context;
        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Movie> GetMovieByIdAsync(int Id)
        {
            return await _context.Movies.FindAsync(Id);
        }
        public async Task<List<Movie>> GetAllMoviesAsync()
        {
            return await _context.Movies.ToListAsync();
        }
    
       

    }
}
