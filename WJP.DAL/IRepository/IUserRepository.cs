using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.DAL.ADO;
using WJP.DAL.SpResult.User;

namespace WJP.DAL.IRepository
{
    public interface IUserRepository
    {
        AuthorDto GetAuthor(long userId);

        WJPUserDto GetUser(string email);
    }
}
