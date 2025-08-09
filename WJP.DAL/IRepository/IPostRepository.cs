using System.Collections.Generic;
using WJP.Common.Enums;
using WJP.DAL.ADO;
using WJP.DAL.SpResult.Post;

namespace WJP.DAL.IRepository
{
    public interface IPostRepository
    {
        PostWithImageDto GetPost(string shortUrl);

        List<WJPPostDto> GetAllEnabled();

        List<PostWithImageDto> GetPostsByPostTypeArray(string postTypeIds, int top);

        List<P_WJPGetPostListByPostTypeDto> GetPostList(PostType postType);

        List<WJPPostDto> GetAll();
        void Publish(long id);
        void SetIsDeleted(long id, int isDeleted);
    }
}
