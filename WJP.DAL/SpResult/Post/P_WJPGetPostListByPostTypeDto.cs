using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Enums;

namespace WJP.DAL.SpResult.Post
{
    public class P_WJPGetPostListByPostTypeDto
    {
        public string Title { get; set; }
        public PostType PostType { get; set; }
        public string ContentPath { get; set; }
        public DateTime CreateDate { get; set; }
        public string ShortURL { get; set; }
        public long AuthorId { get; set; }
        public string AuthorName { get; set; }
        public string ImageURL { get; set; }
    }
}
