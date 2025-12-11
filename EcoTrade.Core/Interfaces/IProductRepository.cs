using EcoTrade.Core.Entities;

namespace EcoTrade.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Product>> GetAllAsync();
        Task AddAsync(Product product);

       
        void Update(Product product);
        void Delete(Product product); 

        Task<int> SaveChangesAsync();
    }
}