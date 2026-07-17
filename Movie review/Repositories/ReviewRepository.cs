using Microsoft.EntityFrameworkCore;
using Movie_review.Data;
using Movie_review.Models;

namespace Movie_review.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _context;
        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Review>> GetReviewsByMovieIdAsync(int movieId)
        {
            return await _context.Reviews

                .Where(r => r.MovieId == movieId)
                .ToListAsync();
        }
        public async Task<List<Review>> GetReviewByUserIdAsync(int UserId)
        {
            return await _context.Reviews
                .Where(r => r.UserId == UserId)
                .ToListAsync();
        }
        public async Task<Review> GetReviewByIdAsync(int Id)
        {
            return await _context.Reviews.FindAsync(Id);
        }
        public async Task CreateReviewAsync(Review review)
        {
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateReviewByIdAsync(Review review)
        {
            _context.Reviews.Update(review);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteReviewByIdAsync(Review review)
        {
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
        }

    
    }
}
