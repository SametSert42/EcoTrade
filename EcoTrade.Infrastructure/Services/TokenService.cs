using EcoTrade.Application.Interfaces; // ITokenService'i tanımak için
using EcoTrade.Core.Entities; // User'ı tanımak için
using Microsoft.Extensions.Configuration; // appsettings.json'ı okumak için
using Microsoft.IdentityModel.Tokens; // SymmetricSecurityKey için
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt; 
using System.Security.Claims; 
using System.Text; 

namespace EcoTrade.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly SymmetricSecurityKey _key;

        public TokenService(IConfiguration config)
        {
            _config = config;
            
            _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
        }

        public string CreateToken(User user)
        {
           
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.NameId, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
               
                
            };

            
            var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha512Signature);

            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims), 
                Expires = DateTime.Now.AddDays(365), 
                SigningCredentials = creds, 
                Issuer = _config["Jwt:Issuer"], 
                Audience = _config["Jwt:Audience"] 
            };

            
            var tokenHandler = new JwtSecurityTokenHandler();

            // Token'ı oluştur
            var token = tokenHandler.CreateToken(tokenDescriptor);

          
            return tokenHandler.WriteToken(token);
        }
    }
}