using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WJP.BLL.IServices;
using WJP.BLL.Services;
using WJP.Common.Enums;
using WJP.Common.Helpers;
using WJP.Web.Helpers;

namespace WJP.Web.Controllers
{
    public class PostController : Controller
    {
        private IPostService _postService;
        private IPageEntryService _pageEntryService;

        public PostController(IPostService postService, IPageEntryService pageEntryService)
        {
            _postService = postService;
            _pageEntryService = pageEntryService;
        }
        // GET: Post
        public ActionResult Index(int postType)
        {
            try
            {
                var vm = _postService.GetPostList((PostType)postType);
                return View(vm);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public ActionResult Post(string shortUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(shortUrl))
                    return RedirectToAction("Index", "Home");

                var vm = _postService.GetPost(shortUrl);

                if (vm == null)
                    return RedirectToAction("Index", "Home");

                string ipAddress = IPManager.GetIPAddress(Request);
                _pageEntryService.Save(ipAddress, vm.Id);

                ViewBag.MetaData = vm;

                return View(vm);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return RedirectToAction("Index", "Home");
            }

        }
    }
}