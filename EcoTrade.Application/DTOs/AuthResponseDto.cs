namespace EcoTrade.Application.DTOs
{
   
    public class AuthResponseDto
    {
        public required string UserId { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required string Token { get; set; } //  JWT "giriş biletimiz"
    }
}