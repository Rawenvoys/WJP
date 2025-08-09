using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using WJP.Common.Enums;
using WJP.Common.Helpers;
using WJP.Web.Consts;

namespace WJP.Web.Helpers
{
    public class PermissionManager : AuthorizeAttribute
    {
        public Role Role { get; set; }

        public PermissionManager(Role role)
        {
            this.Role = role;
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (!IsAccountAuthorized())
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(Urls.MAIN_PAGE));
        }

        private bool IsAccountAuthorized()
        {
            var currentUser = SessionManager.GetUser();
            if (currentUser == null)
                return false;

            return currentUser.Role == Role;
        }
    }
}