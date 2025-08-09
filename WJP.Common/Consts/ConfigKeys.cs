using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.Common.Consts
{
    public static class ConfigKeys
    {
        #region WEB

        public static readonly string WEB_SMTP_MONITORING_ADDRESS = "Smtp.Monitoring.Address";
        public static readonly string WEB_SMTP_MONITORING_PASSWORD = "Smtp.Monitoring.Password";
        public static readonly string WEB_SMTP_MONITORING_HOST = "Smtp.Monitoring.Host";
        public static readonly string WEB_SMTP_MONITORING_PORT = "Smtp.Monitoring.Port";
        public static readonly string WEB_SMTP_MONITORING_NAME = "Smtp.Monitoring.Name";

        public static readonly string WEB_IS_LOG_SEND_BY_MAIL = "IsLogSendByMail";
        public static readonly string WEB_URL = "Url";

        #endregion
    }
}
