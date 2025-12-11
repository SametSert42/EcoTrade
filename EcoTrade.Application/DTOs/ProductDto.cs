using System;

namespace EcoTrade.Application.DTOs
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        // Bu iki satır EKSİKTİ, o yüzden hata alıyordun:
        public int StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
    }
}