using EcoTrade.Core.Entities;
using EcoTrade.Core.Interfaces;
using EcoTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore; 

namespace EcoTrade.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync()
        {
            return await _context.Products.AsNoTracking().ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

       
        public void Update(Product product)
        {
          
            _context.Entry(product).State = EntityState.Modified;
        }

        
        public void Delete(Product product)
        {
            
            _context.Products.Remove(product);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}