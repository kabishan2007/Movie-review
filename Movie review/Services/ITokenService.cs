using Movie_review.Models;

namespace Movie_review.Services
{
    public interface ITokenService
    {
  
        string GenerateToken(User user);
    }
}
