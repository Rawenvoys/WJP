using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.DAL.Queries
{
    public static class WJPMessageQuery
    {
        public static string ADD = "INSERT INTO WJPMessage (Name, Email, Content, CreateDate, CreateDateUTC) VALUES(@Name, @Email, @Content, @CreateDate, @CreateDateUTC)";
        public static string GET_ALL = "SELECT m.* FROM WJPMessage m WITH(NOLOCK)";
        public static string GET = "SELECT m.* FROM WJPMessage m WITH(NOLOCK) WHERE m.Id = {0}";
        public static string DELETE = "DELETE FROM WJPMessage WHERE Id = {0}";
    }
}
