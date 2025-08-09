using Dapper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Enums;
using WJP.DAL.ADO;
using WJP.DAL.IRepository;
using WJP.DAL.Queries;
using WJP.DAL.SpResult.Post;

namespace WJP.DAL.Repository
{
    public class PostRepository : BaseRepository, IPostRepository
    {
        public PostWithImageDto GetPost(string shortUrl)
        {
            try
            {
                string getByShortUrlQuery = string.Format(WJPPostQuery.GET_BY_SHORTURL, shortUrl);
                return db.Query<PostWithImageDto>(getByShortUrlQuery).FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<WJPPostDto> GetAllEnabled()
        {
            try
            {
                string getAllPostsQuery = WJPPostQuery.GET_ALL_ENABLED;
                return db.Query<WJPPostDto>(getAllPostsQuery).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<PostWithImageDto> GetPostsByPostTypeArray(string postTypeIds, int top)
        {
            try
            {
                string getTripPostsQuery = string.Format(WJPPostQuery.GET_TOP_POSTS_BY_POSTTYPE_IDS, postTypeIds, top);
                return db.Query<PostWithImageDto>(getTripPostsQuery).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<P_WJPGetPostListByPostTypeDto> GetPostList(PostType postType)
        {
            var parameters = new { PostType = (byte)postType };
            return db.Query<P_WJPGetPostListByPostTypeDto>(WJPPostQuery.P_WJPGetPostListByPostType, parameters, commandType: CommandType.StoredProcedure).ToList();
        }

        public List<WJPPostDto> GetAll()
        {
            try
            {
                string getAllQuery = WJPPostQuery.GET_ALL;
                return db.Query<WJPPostDto>(getAllQuery).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Publish(long id)
        {
            try
            {
                string publishQuery = string.Format(WJPPostQuery.SET_NOT_PREVIEW, id);
                db.Execute(publishQuery);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SetIsDeleted(long id, int isDeleted)
        {
            try
            {
                string changeDeleteFlag = string.Format(WJPPostQuery.SET_IS_DELETED, id, isDeleted);
                db.Execute(changeDeleteFlag);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
