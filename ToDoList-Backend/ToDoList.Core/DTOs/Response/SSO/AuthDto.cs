using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Core.DTOs.Response.SSO
{
    public record AuthDto(int Id, string FullName, string Email, string? Token, string? RefToken, bool IsConfirmed);


}
