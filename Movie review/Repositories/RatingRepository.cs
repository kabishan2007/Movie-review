using Microsoft.EntityFrameworkCore;
using Movie_review.Data;
using Movie_review.Models;

namespace Movie_review.Repositories
{
    public class RatingRepository : IRatingRepository
    {
        private readonly AppDbContext _context;
        public RatingRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Rating>> GetRatingsByMovieIdAsync(int MovieId)
        {
            return await _context.Ratings
                .Where(r => r.MovieId == MovieId)
                .ToListAsync();
        }
        public async Task CreateRatingAsync(Rating rating)
        {
            _context.Ratings.Add(rating);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateRatingAsync(Rating rating)
        {
            _context.Ratings.Update(rating);
            await _context.SaveChangesAsync();
        }

    }
}
