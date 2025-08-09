using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.Common.ViewModels
{
    public class HomePageViewModel
    {
        public List<TripPostViewModel> TripPosts { get; set; }

        public List<PostViewModel> OtherPosts { get; set; }

    }
}
