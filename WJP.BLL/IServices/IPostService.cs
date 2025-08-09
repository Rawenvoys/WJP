using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Enums;
using WJP.Common.ViewModels;
using WJP.DAL.ADO;

namespace WJP.BLL.IServices
{
    public interface IPostService
    {
        PostViewModel GetPost(string shortUrl);
        PostListViewModel GetPostList(PostType postType);
        HomePageViewModel GetMainPagePosts();
        LayoutViewModel GetLayoutContent();
        string ResolveClassForCategory(bool isEnabled);
        PostManageListViewModel GetPostsToManage();
        void Publish(long id);
        void Delete(long id);
        void Undelete(long id);
    }
}
