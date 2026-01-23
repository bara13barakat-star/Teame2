using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Core.Interfaces.Services
{
    public interface IMailSenderService
    {
        public Task<bool> SendAsync(string to, string subject, string body);
    }
}
