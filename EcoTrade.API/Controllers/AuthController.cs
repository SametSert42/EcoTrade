using EcoTrade.Application.DTOs; // RegisterDto, LoginDto, AuthResponseDto
using EcoTrade.Application.Interfaces; 
using Microsoft.AspNetCore.Mvc;

namespace EcoTrade.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] 
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        
        
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterDto registerDto)
        {
            var authResponse = await _authService.RegisterAsync(registerDto);

            
            if (authResponse == null)
            {
                return BadRequest("E-posta veya kullanıcı adı zaten kullanımda."); // 400 Bad Request
            }

            return Ok(authResponse);
        }

        
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto loginDto)
        {
            var authResponse = await _authService.LoginAsync(loginDto);

            
            if (authResponse == null)
            {
                return Unauthorized("Geçersiz e-posta veya şifre."); // 401 Unauthorized
            }

            
            return Ok(authResponse);
        }
    }
}