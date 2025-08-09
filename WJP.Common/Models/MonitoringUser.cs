using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.Common.Models
{
    public class MonitoringUser
    {
        public string Address { get; set; }
        public string DisplayName { get; set; }

        public MonitoringUser(string address, string displayName)
        {
            this.Address = address;
            this.DisplayName = displayName;
        }

        public MonitoringUser()
        {

        }
    }
}
