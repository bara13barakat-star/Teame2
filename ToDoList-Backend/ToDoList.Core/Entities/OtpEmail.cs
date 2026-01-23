using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Core.Entities
{
    public class OtpEmail
    {
        public int Id { get; set; }
        public int Otp { get; set; }
        public int UserId { get; set; }
        public DateTime ExpDate { get; set; }
        public User User { get; set; }
    }
}
