namespace JWT_Web_API.Models
{
    public class RefreshTokenRequestDTO
    {
        public Guid userId { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
    }
}
