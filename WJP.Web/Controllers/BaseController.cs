using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WJP.BLL.Services;
using WJP.Common.Models;

namespace WJP.Web.Controllers
{
    public class BaseController : Controller
    {
        protected override void OnException(ExceptionContext exceptionContext)
        {
            //maybe todo;
            base.OnException(exceptionContext);
        }

    }
}