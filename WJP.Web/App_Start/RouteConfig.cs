using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using WJP.Common.Enums;
using WJP.Web.Consts;

namespace WJP.Web
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");


            routes.MapRoute(
                name: "Login",
                url: Urls.LOGIN,
                new { controller = "User", action = "Login" }
            );

            routes.MapRoute(
                name: "Contact",
                url: Urls.CONTACT,
                new { controller = "Home", action = "Contact" }
            );

            routes.MapRoute(
                name: "About",
                url: Urls.ABOUT_ME,
                new { controller = "Home", action = "About" }
            );

            routes.MapRoute(
                name: "Scouting",
                url: Urls.SCOUTING,
                new { controller = "Post", action = "Index", postType = (int)PostType.Scouting }
            );

            routes.MapRoute(
                name: "Motivation",
                url: Urls.MOTIVATION,
                new { controller = "Post", action = "Index", postType = (int)PostType.Motivation }
            );

            routes.MapRoute(
                name: "Plans",
                url: Urls.PLANS,
                new { controller = "Post", action = "Index", postType = (int)PostType.Plans }
            );

            routes.MapRoute(
                 name: "Europe",
                 url: Urls.EUROPE,
                 new { controller = "Post", action = "Index", postType = (int)PostType.Europe }
            );

            routes.MapRoute(
                 name: "NorthAmerica",
                 url: Urls.NORTH_AMERICA,
                 new { controller = "Post", action = "Index", postType = (int)PostType.NorthAmerica }
            );


            routes.MapRoute(
                name: "Post",
                url: Urls.POST,
                new { controller = "Post", action = "Post", shortUrl = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "OwnerMessages",
                url: "Owner/Messages",
                new { controller = "Owner", action = "Messages", shortUrl = UrlParameter.Optional }
            );

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );

        }
    }
}
