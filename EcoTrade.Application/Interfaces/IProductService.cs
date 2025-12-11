using EcoTrade.Application.DTOs;
using EcoTrade.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcoTrade.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto> GetProductByIdAsync(Guid id);

        // Yeni metodumuz bu (Product nesnesi alıyor):
        Task<ProductDto> AddProductAsync(Product product);

        Task<ProductDto> UpdateProductAsync(Guid id, UpdateProductDto productDto);
        Task<bool> DeleteProductAsync(Guid id);
    }
}