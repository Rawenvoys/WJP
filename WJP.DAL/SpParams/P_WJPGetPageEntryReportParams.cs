using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.DAL.SpParams
{
    public class P_WJPGetPageEntryReportParams
    {
        public long? WJJPPostId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public byte ShowUniqueEntries { get; set; }
    }
}
