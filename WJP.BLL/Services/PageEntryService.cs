using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.BLL.IServices;
using WJP.DAL.ADO;
using WJP.DAL.IRepository;

namespace WJP.BLL.Services
{
    public class PageEntryService : IPageEntryService
    {
        private IPageEntryRepository _pageEntryRepository;
        public PageEntryService(IPageEntryRepository pageEntryRepository)
        {
            _pageEntryRepository = pageEntryRepository;
        }

        public void Save(string ipAddress, long? postId)
        {
            DateTime utcNow = DateTime.UtcNow;
            WJPPageEntryDto pageEntry = new WJPPageEntryDto()
            {
                IpAddress = ipAddress,
                EntryDateUTC = utcNow,
                WJPPostId = postId
            };
            _pageEntryRepository.Save(pageEntry);
        }
    }
}
