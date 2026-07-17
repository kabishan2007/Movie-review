using Movie_review.Models;

namespace Movie_review.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserByEmailAsync(string Email);
        Task<bool> UserExistsAsync(string Email);
        Task CreateUserAsync(User user);
    }
}
