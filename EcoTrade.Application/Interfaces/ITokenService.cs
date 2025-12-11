using EcoTrade.Core.Entities; 

namespace EcoTrade.Application.Interfaces
{
    
    public interface ITokenService
    {
        
        string CreateToken(User user);
    }
}