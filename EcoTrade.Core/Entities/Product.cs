using System.ComponentModel.DataAnnotations;

namespace EcoTrade.Core.Entities
{
    public class Product : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public required string Name { get; set; } 

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }
        // Mevcut özelliklerin altına ekle:
        public byte[]? ImageData { get; set; } // Resim zorunlu olmasın diye '?' koyduk
    }
}