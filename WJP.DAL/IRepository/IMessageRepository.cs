using System.Collections.Generic;
using WJP.DAL.ADO;

namespace WJP.DAL.IRepository
{
    public interface IMessageRepository
    {
        void Add(WJPMessageDto message);
        List<WJPMessageDto> GetAll();
        WJPMessageDto Get(long id);
        int Delete(long id);
    }
}
