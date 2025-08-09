using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Enums;

namespace WJP.Common.Helpers
{
    public static class UrlManager
    {
        public static string GetUrl(string urlSufix, PageType pageType)
        {
            string urlPrefix = GetPrefix(pageType);
            return string.Format(urlSufix, urlPrefix);
        }

        public static string GetPrefix(PageType pageType)
        {
            switch (pageType)
            {
                case PageType.Moderator:
                default:
                    return "moderator";
                case PageType.Owner:
                    return "owner";
                case PageType.Admin:
                    return "admin";
            }
        }

        public static string GetCategoryUrl(string categoryName)
        {
            string url = string.Empty;
            //switch (categoryName)
            //{
                //case "EUROPA":
                //    url = "/" + Urls.EUROPE;
                //    break;
                //case "AMERYKA PÓŁNOCNA":
                //    url = "/" + Urls.NORTH_AMERICA;
                //    break;
            //}
            return url;
        }
    }
}
