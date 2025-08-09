using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.Common.Models
{
    public class SmtpClientData
    {
        public string Address { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public string DisplayName { get; set; }

        public SmtpClientData(string address, string password, string host, int port, string displayName)
        {
            this.Address = address;
            this.Password = password;
            this.Host = host;
            this.Port = port;
            this.DisplayName = displayName;
        }

        public SmtpClientData()
        {

        }
    }
}
