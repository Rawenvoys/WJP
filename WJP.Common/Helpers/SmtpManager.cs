using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Models;

namespace WJP.Common.Helpers
{
    public class SmtpManager
    {
        public bool SendLogError(Exception incomeEx, MailboxAddress toAddress, SmtpClientData client)
        {
            try
            {
                var mail = new MimeMessage();
                mail.From.Add(new MailboxAddress(client.DisplayName, client.Address)); 
                mail.To.Add(toAddress);
                mail.Subject = "wszedziejestpieknie.gear.host"; //need to be from config or etc
                mail.Body = new TextPart("html") { Text = GetBodyFromMessage(incomeEx.Message) };
                using (var smtpClient = new SmtpClient())
                {
                    smtpClient.Connect(client.Host, client.Port);
                    smtpClient.AuthenticationMechanisms.Remove("XOAUTH2");
                    smtpClient.Authenticate(client.Address, client.Password);
                    smtpClient.Send(mail);
                    smtpClient.Disconnect(true);
                }
                return true;
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return false;
            }
        }

        public string GetBodyFromMessage(string message)
        {
            StringBuilder result = new StringBuilder();
            DateTime utcNow = DateTime.UtcNow;
            result.AppendLine("<div>");
            result.AppendLine("Error on wszedziejestpieknie.gear.host: " + utcNow.ToString());
            result.AppendLine("<p>");
            result.AppendLine(message);
            result.AppendLine("</p>");
            result.AppendLine("</div>");
            return result.ToString();
        }
    }
}
