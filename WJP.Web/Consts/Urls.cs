using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WJP.Web.Consts
{
    public static class Urls
    {
        #region Blog
        public static readonly string INSTAGRAM = "https://www.instagram.com/olszi358/?igshid=1567tkw1ilhyp";

        public static readonly string MAIN_PAGE = "";
        public static readonly string LOGIN = "login";
        public static readonly string CONTACT = "kontakt";
        public static readonly string ABOUT_ME = "o-mnie";

        public static readonly string SCOUTING = "harcerstwo";
        public static readonly string MOTIVATION = "motywacja";
        public static readonly string PLANS = "planowanie";
        public static readonly string EUROPE = "europa";
        public static readonly string NORTH_AMERICA = "ameryka-północna";

        public static readonly string POST = "wpis/{shortUrl}";
        public static readonly string LOGOUT = "user/logout";
        #endregion

        #region Common
        public static readonly string MESSAGES = "{0}/messages";
        public static readonly string MESSAGE = "{0}/message";
        public static readonly string REMOVE_MESSAGE = "{0}/removemessage";

        public static readonly string POSTS = "{0}/posts";
        public static readonly string PUBLISH_POST = "{0}/publishpost";
        public static readonly string DELETE_POST = "{0}/deletepost";
        public static readonly string UNDELETE_POST = "{0}/undeletepost";
        public static readonly string ADD_POST = "{0}/addpost";
        #endregion
    }
}