using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.EndUser.FavoritePage;
using DGS.UI.Attributes;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using DGS.UI.ViewModels.Commudity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DGS.UI.Controllers.Commudity
{
    [SiteSetting]
    [SetLanguage]
    public class FavoriteController : BaseController
    {
        private IUserService _userService;
        private IProductUserService _productUserService;
        private IUnitOfWork _uow;
        public FavoriteController(
            IUserService userService,
            IProductService productService,
            IHttpContextAccessor httpContextAccessor,
            IProductUserService productUserService,
            IDocumentService documentService,
            IPriceDiscountService priceDiscountService,
            IProductTagService productTagService,
            IEntityHelper entityHelper,
            IUnitOfWork uow) : base(userService, productUserService, productService, documentService, priceDiscountService, httpContextAccessor, productTagService, entityHelper)
        {
            _userService = userService;
            _productUserService = productUserService;
            _uow = uow;
        }

        public IActionResult Index()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var model = new FavoriteViewModel();

            if (user != null)
            {
                GetFavoriteCookies(model);
                return View(model);
            }
            else
                return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        [HttpPost]
        public IActionResult GetFavoriteCount()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                return SetFavoriteCount("Favorite" + user.UserName);
            else
                return Json(new { favoriteCount = 0 });
        }

        private ActionResult SetFavoriteCount(string cookieName)
        {
            int count = GetFavoriteCookiesCount(HttpContext, cookieName);
            return Json(new { favoriteCount = count });
        }

        [HttpPost]
        public IActionResult AddToFavorite(int productCode)
        {
            string cartCookieValue = productCode.ToString();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                AddFavoriteCookies(HttpContext, "Favorite" + user.UserName, cartCookieValue);
                return Json(new { success = true, message = FavoritePageResource.Addedtofavorites });
            }
            else
            {
                return Json(new { success = false, needLogin = true, message = FavoritePageResource.Loginfirst });
            }
        }

        [HttpPost]
        public IActionResult RemoveFromFavorite(int productCode)
        {
            string value = productCode.ToString();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                RemoveFromCartCookies(HttpContext, "Favorite" + user.UserName, value);
                return Json(new { success = true, message = FavoritePageResource.Removedfromfavorites });
            }
            else
            {
                return Json(new { success = false, needLogin = true, message = FavoritePageResource.Loginfirst });
            }
        }

        [HttpPost]
        public IActionResult ClearFavorite()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                ExpirCookie(HttpContext, "Favorite" + user.UserName);
                return Json(new { success = true });
            }
            else
                return Json(new { success = false});
        }
    }
}
