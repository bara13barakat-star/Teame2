using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsConfirmed { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; }
        public ICollection<ToDo> Tasks { get; set; }
        public OtpEmail OtpEmail { get; set; }
    }
}
