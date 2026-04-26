using JWT_Web_API.Entities;
using JWT_Web_API.Models;

namespace JWT_Web_API.Services
{
    public interface IAuthServices
    {
        Task<User?> RegistrationAsync(UserDTO request);
        Task<TokenDTO?> LoginAsync(UserDTO request);
        Task<TokenDTO> RefreshTokensAsync(RefreshTokenRequestDTO request);
    }
}
