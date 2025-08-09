using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WJP.Common.Enums;
using WJP.Web.Helpers;

namespace WJP.Web.Areas.Owner.Controllers
{
    [PermissionManager(Role.Owner)]
    public class PanelController : Controller
    {
        // GET: Owner/Panel
        public ActionResult Index()
        {
            return View();
        }
    }
}