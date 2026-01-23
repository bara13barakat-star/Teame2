using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.Entities;

namespace ToDoList.EF.Implementations.Extentions
{
    public static class ClaimsPrincipleExtention
    {
        public static int GetUserId( this ClaimsPrincipal claimsPrinciple)
        {
            var idClaim = claimsPrinciple.Claims.FirstOrDefault(x => x.Type == "id");
            if (idClaim is null || idClaim.Value is null || !int.TryParse(idClaim.Value, out int id))
                return -1;
            return id;
        }
    }
}
