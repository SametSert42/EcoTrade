using System.ComponentModel.DataAnnotations;

namespace EcoTrade.Application.DTOs
{
    
    public class RecommendPriceDto
    {
        [Required]
        public required string Name { get; set; }

        public string? Description { get; set; }
    }
}