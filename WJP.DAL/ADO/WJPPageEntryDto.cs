using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.DAL.ADO
{
    public class WJPPageEntryDto
    {
        public long Id { get; set; }
        public string IpAddress { get; set; }
        public DateTime EntryDateUTC { get; set; }
        public long? WJPPostId { get; set; }

    }
}
