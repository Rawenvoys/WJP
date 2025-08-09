using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using WJP.Common.Enums;
using WJP.Common.ViewModels;

namespace WJP.Common.Helpers
{
    public static class SessionManager
    {
        private static readonly string USER_SESSION = "User";

        public static void CreateUserSession(LoginResultViewModel user)
        {
            HttpContext.Current.Session[USER_SESSION] = user;
        }

        public static long? GetCurrentUserId()
        {
            var user = HttpContext.Current.Session[USER_SESSION] as LoginResultViewModel;
            return user != null ? user.Id : (long?)null;
        }


        public static void ClearUserSession()
        {
            HttpContext.Current.Session[USER_SESSION] = null;
        }

        public static bool IsUserLogged()
        {
            return HttpContext.Current.Session[USER_SESSION] != null;
        }

        public static LoginResultViewModel GetUser()
        {
            return HttpContext.Current.Session[USER_SESSION] as LoginResultViewModel;
        }

        public static Role GetUserRole()
        {
            var user = HttpContext.Current.Session[USER_SESSION] as LoginResultViewModel;
            return user != null ? user.Role : Role.Moderator;
        }
    }


}
