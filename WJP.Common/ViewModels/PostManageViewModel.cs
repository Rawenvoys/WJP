using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.Common.ViewModels
{
    public class PostManageViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string CreateDate { get; set; }
        public string ShortURL { get; set; } //for preview
        public bool IsDeleted { get; set; }
        public bool IsPreview { get; set; }
    }
}
