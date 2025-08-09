using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.DAL.Queries
{
    public static class WJPPageEntryQuery
    {
        public static string ADD = "INSERT INTO WJPPageEntry (IpAddress, EntryDateUTC, WJPPostId)" +
            " VALUES(@IpAddress, @EntryDateUTC, @WJPPostId)";

    }
}
