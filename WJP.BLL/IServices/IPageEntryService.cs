using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.BLL.IServices
{
    public interface IPageEntryService
    {
        void Save(string ipAddress, long? postId);
    }
}
