using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.Entities;
using ToDoList.Core.Interfaces.Services;

namespace ToDoList.EF.Implementations.Services
{
    public class TokenService(IConfiguration configurationManager) : ITokenSerivce
    {
        public string GenerateToken(User user)
        {
            List<Claim> claims = [
            new(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email,user.Email),
            new(JwtRegisteredClaimNames.GivenName,user.FullName),
            new("id",user.Id.ToString())
            ];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configurationManager["Token:IssuerSigningKey"]!));
            var signingCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(issuer: configurationManager["Token:Issuer"], audience: configurationManager["Token:Audience"], claims: claims, expires: DateTime.UtcNow.AddMinutes(int.Parse(configurationManager["Token:ExpInMinuites"]!)),
                signingCredentials: signingCredentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public string GenerateToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Convert.ToBase64String(bytes);
        }
        public int GetIdFromToken(ClaimsPrincipal claimsPrincipal)
        {
            var idClaim = claimsPrincipal.Claims.FirstOrDefault(x => x.Type == "id");
            if (idClaim is null || idClaim.Value is null || !int.TryParse(idClaim.Value, out int id))
                return -1;
            return id;
        }

    }
}
