using EcoTrade.Application.DTOs;
using EcoTrade.Application.Interfaces;
using EcoTrade.Core.Entities;
using EcoTrade.Core.Interfaces;

namespace EcoTrade.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IProductRepository _productRepository; 

        
        public AuthService(
            IUserRepository userRepository,
            ITokenService tokenService,
            IProductRepository productRepository) 
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _productRepository = productRepository;
        }

        
        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            
            var user = await _userRepository.GetUserByEmailAsync(loginDto.Email);

            
            if (user == null)
            {
                return null;
            }

           
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);

            
            if (!isPasswordValid)
            {
                return null;
            }

           
            var token = _tokenService.CreateToken(user);

           
            return new AuthResponseDto
            {
                UserId = user.Id.ToString(),
                Username = user.Username,
                Email = user.Email,
                Token = token
            };
        }

        
        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
        {
            
            if (await _userRepository.GetUserByEmailAsync(registerDto.Email) != null)
            {
               
                return null;
            }

            
            if (await _userRepository.GetUserByUsernameAsync(registerDto.Username) != null)
            {
                
                return null;
            }

          
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

           
            var newUser = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = passwordHash,
                Role = "User" 
            };

            
            await _userRepository.AddUserAsync(newUser);

            
            await _productRepository.SaveChangesAsync(); 

            
            var token = _tokenService.CreateToken(newUser);

           
            return new AuthResponseDto
            {
                UserId = newUser.Id.ToString(),
                Username = newUser.Username,
                Email = newUser.Email,
                Token = token
            };
        }
    }
}