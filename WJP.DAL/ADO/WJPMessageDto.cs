using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.DAL.ADO
{
    public class WJPMessageDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime CreateDateUTC { get; set; }
    }
}
