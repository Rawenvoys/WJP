using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.DAL.Repository
{
    public class BaseRepository
    {
        protected IDbConnection db = null;

        public BaseRepository()
        {
            var connStringColl = ConfigurationManager.ConnectionStrings;
            var connectionStringSetting = connStringColl["WJP"];
            db = new SqlConnection(connectionStringSetting.ConnectionString);
        }
    }
}
