using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Enums;

namespace WJP.DAL.ADO
{
    /// <summary>
    /// WJPUser table
    /// </summary>
    public class WJPUserDto
    {
        public long Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string DisplayName { get; set; }
        public Role Role { get; set; }
        public DateTime CreateDateUTC { get; set; }

    }
}
