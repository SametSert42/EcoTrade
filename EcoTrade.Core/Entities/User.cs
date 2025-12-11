using System.ComponentModel.DataAnnotations;

namespace EcoTrade.Core.Entities
{
    public class User : BaseEntity
    {
        [Required]
        [MaxLength(100)]
        public required string Username { get; set; } 

        [Required]
        [EmailAddress]
        [MaxLength(200)]
        public required string Email { get; set; } 

        [Required]
        public required string PasswordHash { get; set; } 

        [MaxLength(100)]
        public string? FirstName { get; set; }

        [MaxLength(100)]
        public string? LastName { get; set; }

        public string Role { get; set; } = "User";
    }
}