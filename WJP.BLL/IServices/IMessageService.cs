using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.ViewModels;
using WJP.DAL.ADO;

namespace WJP.BLL.IServices
{
    public interface IMessageService
    {
        bool SaveMessage(SaveMessageViewModel vm);
        MessageListViewModel GetMessages();

        MessageViewModel GetMessage(long id);

        bool DeleteMessage(long id);
    }
}
