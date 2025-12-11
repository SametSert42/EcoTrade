using EcoTrade.Application.DTOs;

namespace EcoTrade.Application.Interfaces
{
    
    public interface IAuthService
    {
        
        Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto);

       
        Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    }
}