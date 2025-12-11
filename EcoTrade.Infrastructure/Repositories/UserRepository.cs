using EcoTrade.Core.Entities;
using EcoTrade.Core.Interfaces;
using EcoTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore; 

namespace EcoTrade.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
           
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
           
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task AddUserAsync(User user)
        {
            
            await _context.Users.AddAsync(user);
        }
    }
}