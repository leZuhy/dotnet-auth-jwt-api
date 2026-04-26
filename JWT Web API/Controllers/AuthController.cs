using JWT_Web_API.Models;
using JWT_Web_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServices _authService;

        public AuthController(IAuthServices authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDTO request)
        {
            var user = await _authService.RegistrationAsync(request);
            if (user == null)
            {
                return BadRequest("User already exists");
            }
            return Ok(user);
        }
        [HttpPost("login")]
        public async Task<ActionResult<TokenDTO>> Login(UserDTO request)
        {
            var token = await _authService.LoginAsync(request);
            if(token == null)
            {
                return BadRequest("Invalid username or password");
            }
            return Ok(token);
        }

        [Authorize]
        [HttpGet("authentication-endpoint")]
        public IActionResult AuthenticationEndpoint()
        {
            return Ok("You are authenticated");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-role")]
        public IActionResult AdminRole()
        {
            return Ok("You are an admin");
        }

        [HttpPost("refresh-tokens")]
        public async Task<ActionResult<TokenDTO>> RefreshTokens(RefreshTokenRequestDTO request)
        {
            var tokens = await _authService.RefreshTokensAsync(request);
            if(tokens is null || tokens.AccessToken is null || tokens.RefreshToken is null)
            {
                return Unauthorized("Invalid refresh token");
            }
            return Ok(tokens);
        }
    }
}
