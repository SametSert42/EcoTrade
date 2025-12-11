using System.ComponentModel.DataAnnotations;

namespace EcoTrade.Application.DTOs
{
    // API'den yeni bir ürün oluşturma isteği 
    public class CreateProductDto
    {
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [MaxLength(200)]
        public required string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stok negatif olamaz.")]
        public int StockQuantity { get; set; }
    }
}