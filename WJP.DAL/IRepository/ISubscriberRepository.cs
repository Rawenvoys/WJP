using System.Collections.Generic;
using WJP.DAL.ADO;

namespace WJP.DAL.IRepository
{
    public interface ISubscriberRepository
    {
        void Add(WJPSubscriberDto subscriber);
        WJPSubscriberDto Get(string email);
        List<WJPSubscriberDto> GetAll();
        int Delete(long id);
    }
}
