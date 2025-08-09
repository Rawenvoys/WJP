using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.DAL.ADO;
using WJP.DAL.IRepository;
using WJP.DAL.Queries;

namespace WJP.DAL.Repository
{
    public class PageEntryRepository : BaseRepository, IPageEntryRepository
    {
        public void Save(WJPPageEntryDto pageEntry)
        {
            string addQuery = WJPPageEntryQuery.ADD;
            db.Execute(addQuery, pageEntry);
        }
    }
}
