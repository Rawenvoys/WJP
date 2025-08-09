using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.DAL.ADO;
using WJP.DAL.IRepository;
using WJP.DAL.Queries;
using WJP.DAL.SpResult.User;

namespace WJP.DAL.Repository
{
    public class UserRepository : BaseRepository, IUserRepository
    {
        public AuthorDto GetAuthor(long userId)
        {
            try
            {
                string getAuthorQuery = string.Format(WJPUserQuery.GET_AUTHOR, userId);
                return db.Query<AuthorDto>(getAuthorQuery).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public WJPUserDto GetUser(string email)
        {
            string getUserQuery = string.Format(WJPUserQuery.GET_USER, email);
            return db.Query<WJPUserDto>(getUserQuery).FirstOrDefault();
        }
    }
}
