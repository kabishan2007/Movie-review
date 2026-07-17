namespace Movie_review.DTOs.Responses
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
    }
}
