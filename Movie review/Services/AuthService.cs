using Movie_review.DTOs.Requests;
using Movie_review.DTOs.Responses;
using Movie_review.Models;
using Movie_review.Repositories;



namespace Movie_review.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }
        public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
        {
            if (await _userRepository.UserExistsAsync(request.Email))
            {
                throw new Exception("User already exists");
            }
            var User = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.PassWord)
            };
            await _userRepository.CreateUserAsync(User);
            return new AuthResponseDto
            {
                Token = _tokenService.GenerateToken(User),
                UserID = User.Id,
                FullName = User.FullName,
                Email = User.Email
            };
        }
        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
        {
            var User = await _userRepository.GetUserByEmailAsync(request.Email);
            if (User == null )
            {
                throw new Exception("Invalid email or password");
            }

            bool validPassword = BCrypt.Net.BCrypt.Verify(request.Password, User.PasswordHash);
            if (!validPassword)
            {
                throw new Exception("Invalid email or password");
            }
            return new AuthResponseDto
            {
                Token = _tokenService.GenerateToken(User),
                UserID = User.Id,
                FullName = User.FullName,
                Email = User.Email
            };
        }





    }
}
