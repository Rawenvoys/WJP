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
    public class SubscriberRepository : BaseRepository, ISubscriberRepository
    {
        public void Add(WJPSubscriberDto subscriber)
        {
            string addQuery = WJPSubscriberQuery.ADD;
            db.Execute(addQuery, subscriber);
        }

        public int Delete(long id)
        {
            string deleteQuery = string.Format(WJPSubscriberQuery.DELETE, id);
            return db.Execute(deleteQuery);
        }

        public WJPSubscriberDto Get(string email)
        {
            string getQuery = string.Format(WJPSubscriberQuery.GET_BY_EMAIL, email);
            return db.Query<WJPSubscriberDto>(getQuery).FirstOrDefault();
        }

        public List<WJPSubscriberDto> GetAll()
        {
            string getAllQuery = WJPSubscriberQuery.GET_ALL;
            return db.Query<WJPSubscriberDto>(getAllQuery).ToList();
        }
    }
}
