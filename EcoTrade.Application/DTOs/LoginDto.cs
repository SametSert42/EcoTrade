using System.ComponentModel.DataAnnotations;

namespace EcoTrade.Application.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        public required string Password { get; set; }
    }
}