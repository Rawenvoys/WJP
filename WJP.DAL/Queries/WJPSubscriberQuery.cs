using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.DAL.Queries
{
    public static class WJPSubscriberQuery
    {
        public static string ADD = "INSERT INTO WJPSubscriber (Email, CreateDate, CreateDateUTC) VALUES(@Email, @CreateDate, @CreateDateUTC)";
        public static string GET_BY_EMAIL = "SELECT s.* FROM WJPSubscriber s WITH(NOLOCK) WHERE s.Email = '{0}'";
        public static string GET_ALL = "SELECT s.* FROM WJPSubscriber s WITH(NOLOCK)";
        public static string DELETE = "DELETE FROM WJPSubscriber WHERE Id = {0}";
    }
}
