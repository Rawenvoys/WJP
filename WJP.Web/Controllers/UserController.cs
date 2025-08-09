using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using WJP.BLL.IServices;
using WJP.Common.Consts;
using WJP.Common.Helpers;
using WJP.Common.ViewModels;
using WJP.Web.Consts;
using WJP.Web.Helpers;

namespace WJP.Web.Controllers
{
    public class UserController : BaseController
    {
        private IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: User
        [HttpGet]
        public ActionResult Login()
        {
            try
            {
                string ipAddress = IPManager.GetIPAddress(Request);
                string message = string.Format("Someone try to access Login Page from {0} IP address", ipAddress);
                NLogManager.Warn(typeof(UserController).Name, MethodBase.GetCurrentMethod().Name, message);

                var currentUser = SessionManager.GetUser();
                if (currentUser != null)
                {
                    switch (currentUser.Role)
                    {
                        case Common.Enums.Role.Owner:
                            return Redirect(Url.Action(ActionResource.INDEX, ControllerResource.OWNER));
                        case Common.Enums.Role.Administrator:
                            return Redirect(Url.Action(ActionResource.INDEX, ControllerResource.ADMIN));
                        default:
                        case Common.Enums.Role.Moderator:
                            return Redirect(Url.Action("Index", "Home"));
                    }
                }


                LoginViewModel vm = new LoginViewModel();
                return View(vm);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return View();
            }
        }


        //todo
        [HttpPost]
        public ActionResult Login(LoginViewModel vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(vm);

                var loginResult = _userService.Login(vm);
                if (!loginResult.Status)
                {
                    ModelState.AddModelError("Password", loginResult.ErrorMessage);
                    return View(vm);
                }
                else
                {
                    SessionManager.CreateUserSession(loginResult);
                    switch (loginResult.Role)
                    {
                        case Common.Enums.Role.Owner:
                            return Redirect(Url.Action(ActionResource.INDEX, ControllerResource.OWNER));
                        case Common.Enums.Role.Administrator:
                            return Redirect(Url.Action(ActionResource.INDEX, ControllerResource.ADMIN));
                        case Common.Enums.Role.Moderator:
                        default:
                            return Redirect(Url.Action("Index", "Home"));
                    }
                }
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return View();
            }
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public ActionResult Logout()
        {
            SessionManager.ClearUserSession();
            return RedirectToAction("Index", "Home");
        }

    }
}