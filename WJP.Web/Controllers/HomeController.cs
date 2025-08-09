using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using WJP.BLL.IServices;
using WJP.BLL.Services;
using WJP.Common.Helpers;
using WJP.Common.ViewModels;
using WJP.Web.Consts;
using WJP.Web.Helpers;

namespace WJP.Web.Controllers
{
    public class HomeController : BaseController
    {
        private IPostService _postService;
        private IMessageService _messageService;
        private ISubscriberService _subscriberService;
        private IPageEntryService _pageEntryService;
        public HomeController(IPostService postService, IMessageService messageService, ISubscriberService subscriberService, IPageEntryService pageEntryService)
        {
            _postService = postService;
            _messageService = messageService;
            _subscriberService = subscriberService;
            _pageEntryService = pageEntryService;
        }

        public ActionResult Index()
        {
            try
            {
                string ipAddress = IPManager.GetIPAddress(Request);
                NLogManager.Trace(typeof(HomeController).Name, MethodBase.GetCurrentMethod().Name, ipAddress);
                var vm = _postService.GetMainPagePosts();
                _pageEntryService.Save(ipAddress, null);
                return View(vm);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return View();
            }
        }

        [HttpGet]
        public ActionResult Contact()
        {
            try
            {
                string ipAddress = IPManager.GetIPAddress(Request);
                NLogManager.Trace(typeof(HomeController).Name, MethodBase.GetCurrentMethod().Name, ipAddress);
                SaveSubscriberViewModel vm = new SaveSubscriberViewModel();
                return View(vm);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return View();
            }
        }


        [HttpPost]
        public ActionResult SaveMessage(SaveMessageViewModel vm)
        {
            try
            {
                _messageService.SaveMessage(vm);
                //in future redirect to some type of thaanks page
                return RedirectToRoute("Contact");

            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return RedirectToRoute("Contact");
            }
        }

        [HttpPost]
        public ActionResult SaveSubscriber(SaveSubscriberViewModel vm)
        {
            try
            {
                var result = _subscriberService.SaveSubscriber(vm);
                if (!result.Status)
                {
                    ModelState.AddModelError("Email", result.ErrorMessage);
                    return View("Contact");
                }



                //in future redirect to some type of thaanks page
                return RedirectToRoute("Contact");
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return RedirectToRoute("Contact");
            }
        }

        public ActionResult About()
        {
            try
            {
                string ipAddress = IPManager.GetIPAddress(Request);
                NLogManager.Trace(typeof(HomeController).Name, MethodBase.GetCurrentMethod().Name, ipAddress);
                return View();
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return View();
            }
        }
    }
}