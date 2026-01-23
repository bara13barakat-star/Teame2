using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Core.Interfaces.Services;

namespace ToDoList.EF.Implementations.Services
{
    public class MailSenderService(IConfiguration configurationManager) : IMailSenderService
    {
        public async Task<bool> SendAsync(string to, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(configurationManager["MailService:Name"], configurationManager["MailService:Email"]));
            message.To.Add(MailboxAddress.Parse(to));
            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body=bodyBuilder.ToMessageBody();
            message.Subject = subject;
            try
            {
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(configurationManager["MailService:Host"], int.Parse(configurationManager["MailService:Port"]!), SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(configurationManager["MailService:Email"], configurationManager["MailService:Password"]);
                await smtp.SendAsync(message);
                return true;
            }
            catch (Exception ex) {
                Console.WriteLine(ex.Message);
                return false;
            }

        }
    }
}
