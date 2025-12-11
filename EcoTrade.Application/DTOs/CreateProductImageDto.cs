using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace EcoTrade.Application.DTOs
{
    // Bu DTO, hem metinleri hem de dosyayı taşıyacak
    public class CreateProductImageDto
    {
        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        // İŞTE KİLİT NOKTA: Dosyayı tutacak özellik
        public IFormFile? ImageFile { get; set; }
    }
}