using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WJP.BLL.IServices;
using WJP.Common.Enums;
using WJP.Common.Helpers;
using WJP.Common.ViewModels;
using WJP.Web.Helpers;

namespace WJP.Web.Controllers
{
    [PermissionManager(Role.Owner)]
    public class OwnerController : Controller
    {
        private IMessageService _messageService;
        private IPostService _postService;

        public OwnerController(IMessageService messageService, IPostService postService)
        {
            _messageService = messageService;
            _postService = postService;
            ViewBag.PageType = PageType.Owner;
        }

        public ActionResult Index()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return RedirectToActionPermanent("Index", "Home");
            }

        }

        [HttpGet]
        public ActionResult Messages()
        {
            try
            {
                var vm = _messageService.GetMessages();
                return View(vm);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return RedirectToActionPermanent("Index");
            }
        }


        [HttpGet]
        public ActionResult Message(long id)
        {
            try
            {
                var vm = _messageService.GetMessage(id);
                return View(vm);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return RedirectToActionPermanent("Messages");
            }
        }

        [HttpGet]
        public ActionResult RemoveMessage(long id)
        {
            try
            {
                _messageService.DeleteMessage(id);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
            }
            return RedirectToActionPermanent("Messages");
        }

        [HttpGet]
        public ActionResult Posts()
        {
            try
            {
                var vm = _postService.GetPostsToManage();
                return View(vm);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return RedirectToActionPermanent("Index");
            }
        }

        [HttpGet]
        public ActionResult PublishPost(long id)
        {
            try
            {
                _postService.Publish(id);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
            }
            return RedirectToActionPermanent("Posts");
        }

        [HttpGet]
        public ActionResult DeletePost(long id)
        {
            try
            {
                _postService.Delete(id);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
            }
            return RedirectToActionPermanent("Posts");
        }

        [HttpGet]
        public ActionResult UndeletePost(long id)
        {
            try
            {
                _postService.Undelete(id);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
            }
            return RedirectToActionPermanent("Posts");
        }

        [HttpGet]
        public ActionResult AddPost()
        {
            try
            {
                AddPostViewModel vm = new AddPostViewModel();
                return View(vm);
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
                return RedirectToActionPermanent("Posts");
            }
        }

        [HttpPost]
        public ActionResult AddPost(AddPostViewModel vm)
        {
            try
            {
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
            }
            return RedirectToActionPermanent("Posts");
        }

    }
}