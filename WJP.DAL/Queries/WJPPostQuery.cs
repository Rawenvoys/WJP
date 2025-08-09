using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.DAL.Queries
{
    public static class WJPPostQuery
    {
        public static readonly string GET_ALL_ENABLED = "SELECT p.* FROM WJPPost p WITH(NOLOCK) WHERE p.IsDeleted = 0 AND p.IsPreview = 0";
        public static readonly string GET_BY_SHORTURL = @"SELECT p.*, i.URL AS 'ImageURL'
                                                          FROM WJPPost p WITH(NOLOCK)
                                                          LEFT JOIN WJPPostImagePrimary pip WITH(NOLOCK) ON pip.WJPPostId = p.Id
                                                          LEFT JOIN WJPImage i WITH(NOLOCK) ON i.Id = pip.WJPImageId 
                                                          WHERE p.ShortURL = '{0}'";
        public static readonly string GET_BY_POSTTYPE = "SELECT p.* FROM WJPPost p WITH(NOLOCK) WHERE p.PostType = {0} AND p.IsPreview = 0 ";
        public static readonly string GET_TOP_POSTS_BY_POSTTYPE_IDS = @"SELECT TOP {1} 
                                                                          p.*
                                                                        , i.URL AS 'ImageURL'
                                                                        FROM WJPPost p WITH(NOLOCK) 
                                                                        LEFT JOIN WJPPostImagePrimary pip WITH(NOLOCK) ON pip.WJPPostId = p.Id
                                                                        LEFT JOIN WJPImage i WITH(NOLOCK) ON i.Id = pip.WJPImageId
                                                                        WHERE p.PostType IN ({0}) 
                                                                        AND p.IsDeleted = 0 
                                                                        AND p.IsPreview = 0 
                                                                        ORDER BY p.CreateDate DESC";
        public static readonly string GET_ALL = "SELECT p.* FROM WJPPost p WITH(NOLOCK)";
        public static readonly string SET_NOT_PREVIEW = "UPDATE WJPPost SET IsPreview = 0 WHERE Id = {0}";
        public static readonly string SET_IS_DELETED = "UPDATE WJPPost SET IsDeleted = {1} WHERE Id = {0}";

        public static readonly string P_WJPGetPostListByPostType = "P_WJPGetPostListByPostType";
    }
}
