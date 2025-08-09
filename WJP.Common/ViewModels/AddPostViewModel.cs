using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Enums;

namespace WJP.Common.ViewModels
{
    public class AddPostViewModel
    {
        public string Title { get; set; }
        public PostType Type { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime CreateDateUTC { get; set; }
        public string Content { get; set; }
    }
}
