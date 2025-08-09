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
    public class MessageRepository : BaseRepository, IMessageRepository
    {
        public void Add(WJPMessageDto message)
        {
            string addQuery = WJPMessageQuery.ADD;
            db.Execute(addQuery, message);
        }

        public List<WJPMessageDto> GetAll()
        {
            string getQuery = WJPMessageQuery.GET_ALL;
            return db.Query<WJPMessageDto>(getQuery).ToList();
        }

        public WJPMessageDto Get(long id)
        {
            string getQuery = string.Format(WJPMessageQuery.GET, id);
            return db.Query<WJPMessageDto>(getQuery).FirstOrDefault();
        }

        public int Delete(long id)
        {
            string deleteQuery = string.Format(WJPMessageQuery.DELETE, id);
            return db.Execute(deleteQuery);
        }
    }
}
