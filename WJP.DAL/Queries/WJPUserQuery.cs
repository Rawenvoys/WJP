using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.DAL.Queries
{
    public static class WJPUserQuery
    {
        public static readonly string GET_AUTHOR = "SELECT u.Id, u.DisplayName FROM WJPUser u WITH(NOLOCK) WHERE u.Id = {0}";
        public static readonly string GET_USER = "SELECT u.* FROM WJPUser u WITH(NOLOCK) WHERE u.Email = '{0}'";
    }
}
