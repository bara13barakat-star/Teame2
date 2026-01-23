using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.Entities;

namespace ToDoList.Core.Interfaces.Services
{
    public interface ITokenSerivce
    {
        /// <summary>
        /// Generate JWT Token
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        string GenerateToken(User user);
        /// <summary>
        /// Generate Refresh Token string
        /// </summary>
        /// <returns></returns>
        string GenerateToken();
        int GetIdFromToken(ClaimsPrincipal claimsPrincipal);
    }
}
