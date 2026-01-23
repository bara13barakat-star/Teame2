using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Core.DTOs.Request.SSO
{
    public class OtpVerificationDto
    {
        public string Email { get; set; }
        public int Otp { get; set; }
    }
}
