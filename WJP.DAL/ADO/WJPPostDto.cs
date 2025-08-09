using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Enums;

namespace WJP.DAL.ADO
{
    /// <summary>
    /// WJPPost table
    /// </summary>
    public class WJPPostDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public PostType PostType { get; set; }
        public long WJPUserId { get; set; }
        public string ContentPath { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime CreateDateUTC { get; set; }
        public string ShortURL { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsPreview { get; set; }
    }
}
