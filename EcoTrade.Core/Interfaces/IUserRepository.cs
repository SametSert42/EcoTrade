using EcoTrade.Core.Entities; 

namespace EcoTrade.Core.Interfaces
{
    
    public interface IUserRepository
    {
        
        Task<User?> GetUserByEmailAsync(string email);

        
        Task<User?> GetUserByUsernameAsync(string username);

        
        Task AddUserAsync(User user);

        
    }
}