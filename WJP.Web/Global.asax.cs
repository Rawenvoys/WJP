using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using WJP.BLL.Services;
using WJP.Web.App_Start;

namespace WJP.Web
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AutofaqConfiguration.Configure();
            AppDomain.CurrentDomain.FirstChanceException += FirstChanceHandler;
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        private static void FirstChanceHandler(object sender, FirstChanceExceptionEventArgs e)
        {
            new MonitoringService().SendMailOnError(e.Exception);
        }
    }
}
