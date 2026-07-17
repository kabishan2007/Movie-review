using Movie_review.DTOs.Requests;
using Movie_review.DTOs.Responses;

namespace Movie_review.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    }
}
