using MimeKit;
using System;
using System.Collections.Generic;
using System.Configuration;
using WJP.Common.Consts;
using WJP.Common.Helpers;
using WJP.Common.Models;

namespace WJP.BLL.Services
{
    public class MonitoringService
    {
        public List<MonitoringUser> GetMonitoringUsers()
        {
            var result = new List<MonitoringUser>();

            //in future from db
            result.Add(new MonitoringUser("lwisniewski@lbpro.pl", "Łukasz Wiśniewski"));
            result.Add(new MonitoringUser("aszadurska@lbpro.pl", "Anna Szadurska"));

            return result;
        }

        public bool SendErrorLog(Exception exceptionToSend, MonitoringUser monitoringUser, SmtpClientData client)
        {
            try
            {
                var address = new MailboxAddress(monitoringUser.DisplayName, monitoringUser.Address);
                return new SmtpManager().SendLogError(exceptionToSend, address, client);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex, "Send monitoring messages fail");
                return false;
            }
        }

        public void SendMailOnError(Exception exception)
        {
            try
            {
                var isLogSendByMail = Convert.ToBoolean(ConfigurationManager.AppSettings[ConfigKeys.WEB_IS_LOG_SEND_BY_MAIL]);
                if (isLogSendByMail)
                {
                    var monitoringService = new MonitoringService();
                    var monitoringUser = monitoringService.GetMonitoringUsers();
                    var address = ConfigurationManager.AppSettings[ConfigKeys.WEB_SMTP_MONITORING_ADDRESS];
                    var password = ConfigurationManager.AppSettings[ConfigKeys.WEB_SMTP_MONITORING_PASSWORD];
                    var host = ConfigurationManager.AppSettings[ConfigKeys.WEB_SMTP_MONITORING_HOST];
                    var port = Int32.Parse(ConfigurationManager.AppSettings[ConfigKeys.WEB_SMTP_MONITORING_PORT]);
                    var displayName = ConfigurationManager.AppSettings[ConfigKeys.WEB_SMTP_MONITORING_NAME];
                    var monitoringClient = new SmtpClientData(address, password, host, port, displayName);
                    foreach (var user in monitoringUser)
                        monitoringService.SendErrorLog(exception, user, monitoringClient);
                }
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex, "[MonitoringService][SendMailOnError]");
            }
        }


    }
}
