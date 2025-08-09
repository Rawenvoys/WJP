using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.Common.ViewModels
{
    public class MessageViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CreateDate { get; set; }
        public string Content { get; set; }
    }
}
