using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.EndUser.CartPage;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Services.Payment;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Commudity;
using DGS.UI.ViewModels.Sale;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DGS.UI.Controllers.Commudity
{
    [SiteSetting]
    [SetLanguage]
    public class CartController : BaseController
    {
        private IUserService _userService;
        private IProductUserService _productUserService;
        private IProductUserBlackListService _productUserBlackListService;
        private ICouponService _couponService;
        private ICouponItemService _couponItemService;
        private IEntityHelper _entityHelper;
        private ICouponOrderItemService _couponOrderItemService;
        private IPriceDiscountService _priceDiscountService;

        public CartController(
            IUserService userService,
            IProductService productService,
            IHttpContextAccessor httpContextAccessor,
            IProductUserService productUserService,
            IProductUserBlackListService productUserBlackListService,
            IDocumentService documentService,
            IPriceDiscountService priceDiscountService,
            IProductTagService productTagService,
            ICouponService couponService,
            ICouponItemService couponItemService,
            ICouponOrderItemService couponOrderItemService,
            IEntityHelper entityHelper) : base(userService, productUserService, productService, documentService, priceDiscountService, httpContextAccessor, productTagService, entityHelper)
        {
            _userService = userService;
            _productUserService = productUserService;
            _productUserBlackListService = productUserBlackListService;
            _couponService = couponService;
            _couponItemService = couponItemService;
            _couponOrderItemService = couponOrderItemService;
            _priceDiscountService = priceDiscountService;
            _entityHelper = entityHelper;
        }

        #region Index
        public IActionResult Index()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null && (user.UserType == UserType.Admin || user.UserType == UserType.SubAdmin))
                return RedirectToAction("Index", "Home");
            else
            {
                var model = new CartViewModel();
                GetCartCookies(model);
                checkUserLogged(model);
                checkCartCouponCookie(model);
                return View(model);
            }
        }

        private void checkUserLogged(CartViewModel model)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                model.CheckUser = Mapper.Map<CheckUserViewModel>(user);
                model.CheckUser.IsLogin = true;
            }
            else
                model.CheckUser.IsLogin = false;
        }

        public async Task<IActionResult> AddToCart(int productUserCode, int quantity)
        {
            var productUser = await _productUserService.GetAll().Include(a => a.Product).Where(a => a.Code == productUserCode).FirstOrDefaultAsync();

            if (productUser != null && productUser.CurrentStatus == Status.Accepted)
            {
                string cartCookieValue = "Code_" + productUserCode.ToString() + "," + quantity.ToString();
                var user = _userService.GetById(CurrentUser.UserId);

                if (productUser.Product.IsPrivate)
                {
                    if (user != null && (user.UserType == UserType.Customer || user.UserType == UserType.Seller))
                    {
                        string otherCartCookieValue = Request.Cookies[Encrypt(user.UserName)];
                        if (string.IsNullOrEmpty(otherCartCookieValue))
                        {
                            var userBlock = await _productUserBlackListService.GetAll().Where(a => a.SellerId == productUser.UserId && a.UserId == user.Id).FirstOrDefaultAsync();
                            if (userBlock == null)
                            {
                                SetCookie("privateProductCookie", "EGADM_UserPrivateProduct");
                                AddCartCookies(HttpContext, user.UserName, cartCookieValue);
                            }
                            else
                                return Json(new { success = false, message = CartPageResource.UserIsBlock });
                        }
                        else
                            return Json(new { success = false, message = Resource.Resource.EndUser.BaseResource.CartProductPrivate });
                    }
                    else
                    {
                        string otherCartCookieValue = Request.Cookies[Encrypt("GuestUser")];
                        if (string.IsNullOrEmpty(otherCartCookieValue))
                        {
                            SetCookie("privateProductCookie", "EGADM_UserPrivaiteProduct");
                            AddCartCookies(HttpContext, "GuestUser", cartCookieValue);
                        }
                        else
                            return Json(new { success = false, message = Resource.Resource.EndUser.BaseResource.CartProductPrivate });
                    }
                }
                else
                {
                    string privateCookieValue = Request.Cookies[Encrypt("privateProductCookie")];
                    if (string.IsNullOrEmpty(privateCookieValue))
                    {
                        if (user != null && (user.UserType == UserType.Customer || user.UserType == UserType.Seller))
                        {
                            var userBlock = _productUserBlackListService.GetAll().Where(a => a.SellerId == productUser.UserId && a.UserId == user.Id).FirstOrDefault();
                            if (userBlock == null)
                                AddCartCookies(HttpContext, user.UserName, cartCookieValue);
                            else
                                return Json(new { success = false, message = CartPageResource.UserIsBlock });
                        }
                        else
                            AddCartCookies(HttpContext, "GuestUser", cartCookieValue);
                    }
                    else
                        return Json(new { success = false, message = Resource.Resource.EndUser.BaseResource.CartProductPublic });
                }
            }
            else
                return Json(new { success = false, message = Resource.Resource.EndUser.BaseResource.AnErrorOccurred });

            return Json(new { success = true });
        }

        [HttpPost]
        public ActionResult GetCartCount()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                return SetCartCount(user.UserName);
            else
                return SetCartCount("GuestUser");
        }

        private ActionResult SetCartCount(string cookieName)
        {
            int count = GetCartCookiesCount(HttpContext, cookieName);
            return Json(new { cartCount = count });
        }

        [HttpPost]
        public ActionResult RemoveFromCart(int productUserCode, int cartCount)
        {
            string value = "Code_" + productUserCode.ToString() + "," + cartCount.ToString();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                RemoveFromCartCookies(HttpContext, user.UserName, value);
                ExpirCookie(HttpContext, user.UserName + "_Coupon_" + productUserCode);
            }
            else
            {
                RemoveFromCartCookies(HttpContext, "GuestUser", value);
                ExpirCookie(HttpContext, "GuestUser_Coupon_" + productUserCode);
            }

            ExpirCookie(HttpContext, "privateProductCookie");
            return Json(new { success = true });
        }

        [HttpPost]
        public ActionResult ClearCart()
        {
            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCart(int productUserCode, int newCount, int previousCount)
        {
            var productUser = await _productUserService.GetAll().Where(a => a.Code == productUserCode).FirstOrDefaultAsync();
            if (productUser != null)
            {
                if (productUser.Stock >= newCount)
                {
                    string oldValue = "Code_" + productUserCode.ToString() + "," + previousCount.ToString();
                    string newValue = "Code_" + productUserCode.ToString() + "," + newCount.ToString();
                    var user = _userService.GetById(CurrentUser.UserId);
                    if (user != null)
                        UpdateCartCookies(HttpContext, user.UserName, oldValue, newValue);
                    else
                        UpdateCartCookies(HttpContext, "GuestUser", oldValue, newValue);

                    return Json(new { success = true });
                }
                else
                    return Json(new { success = false, message = CartPageResource.Outofstock });
            }
            else
                return Json(new { success = false, message = CartPageResource.Productnotfound });
        }
        #endregion

        #region Coupon
        [HttpPost]
        public IActionResult ApplyCoupons(int productUserCode, string couponCode, int quantity, float finalPrice, float discountPrice)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Code == productUserCode).FirstOrDefault();

            if (productUser.IsCanCouponGenerate)
            {
                if (!string.IsNullOrEmpty(couponCode))
                {
                    var coupon = _couponService.GetAll().Include(a => a.CouponItems).Where(a => a.CouponCode.ToLower() == couponCode.ToLower() && (a.ToDate > DateTime.Now || a.ToDate == null) && a.AmountOfUses > 0).FirstOrDefault();
                    if (coupon != null)
                    {
                        var userName = string.Empty;
                        var isLogined = false;
                        var currentUserId = Guid.Empty;
                        var newPrice = discountPrice;
                        var isValid = true;

                        var user = _userService.GetById(CurrentUser.UserId);
                        if (user != null)
                        {
                            isLogined = true;
                            userName = user.UserName;
                        }

                        foreach (var couponItem in coupon.CouponItems)
                            checkCouponItems(coupon, couponItem, quantity, productUserCode, productUser.Id, finalPrice, discountPrice, ref newPrice, isLogined, userName, currentUserId, ref isValid);

                        if (isValid && newPrice < discountPrice)
                        {
                            newPrice = _entityHelper.ConvertFloatValueToTwoDigit(newPrice);

                            return Json(new { success = true, newPrice, message = BaseResource.CouponSuccessfullyAplly });
                        }
                        else
                            return Json(new { success = false, message = BaseResource.CouponInvalid });
                    }
                    else
                        return Json(new { success = false, message = BaseResource.CouponInvalid });
                }
                else
                    return Json(new { success = false, message = BaseResource.CouponInvalid });

            }
            else
                return Json(new { success = false, message = BaseResource.CouponInvalid });
        }

        private void checkCouponItems(Coupon coupon, CouponItems couponItem, int cartQuantity, int productUserCode, Guid productUserId, float finalPrice, float discountPrice, ref float newPrice, bool isLogined, string userName, Guid currentUserId, ref bool isValid)
        {
            if (coupon.CouponType == CouponType.Discount)
            {
                int amountOfUses = coupon.AmountOfUses;
                int quantity = 0;
                if (amountOfUses > cartQuantity)
                    quantity = cartQuantity;
                else
                    quantity = amountOfUses;

                var couponCookieValue = getCouponCookieValue(productUserCode, isLogined, userName);
                var allCouponCookieValue = getAllCouponCookieValue(isLogined, userName);

                if (!string.IsNullOrEmpty(allCouponCookieValue))
                    checkCurrentProductUsedCoupon(couponItem, couponCookieValue, "type1", ref isValid);

                if (isValid)
                {
                    checkAllUsedCoupon(couponItem, allCouponCookieValue, ref quantity, ref isValid, true);

                    if (isValid)
                    {
                        string currencyCookieValue = Request.Cookies[Encrypt("currency")];

                        if (!string.IsNullOrEmpty(currencyCookieValue))
                        {
                            currencyCookieValue = Decrypt(currencyCookieValue, false);
                            var currentCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);

                            if (couponItem.UserId == null || couponItem.UserId == Guid.Empty)
                            {
                                if (isLogined)
                                {
                                    var couponOrderItem = _couponOrderItemService.GetAll().Include(a => a.CouponItems.Coupon).Where(a => a.UserId == CurrentUser.UserId && a.CouponItemsId == couponItem.Id && a.CouponItems.Coupon.CouponType == CouponType.Discount);
                                    if (couponOrderItem.Any())
                                    {
                                        int usesCount = 0;
                                        foreach (var couponOrderItemCount in couponOrderItem)
                                            usesCount += couponOrderItemCount.Quantity;

                                        if (usesCount >= coupon.AmountOfUses)
                                        {
                                            isValid = false;
                                            return;
                                        }
                                        else
                                        {
                                            var remainingQuantity = coupon.AmountOfUses - usesCount;

                                            if (remainingQuantity <= quantity)
                                                quantity = remainingQuantity;
                                            else
                                                quantity = cartQuantity;

                                            reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                        }
                                    }
                                    else
                                    {
                                        if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                                        {
                                            var creator = _userService.GetById(coupon.UserId);
                                            if (creator.UserType == UserType.Admin)
                                                reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                            else
                                            {
                                                var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                                if (productUserIds.Contains(productUserId))
                                                    reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                            }
                                        }
                                        else
                                        {
                                            if (couponItem.ProductUserId == productUserId)
                                                reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                        }
                                    }
                                }
                                else
                                {
                                    if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                                    {
                                        var creator = _userService.GetById(coupon.UserId);
                                        if (creator.UserType == UserType.Admin)
                                            reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                        else
                                        {
                                            var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                            if (productUserIds.Contains(productUserId))
                                                reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                        }
                                    }
                                    else
                                    {
                                        if (couponItem.ProductUserId == productUserId)
                                            reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                    }
                                }
                            }
                            else
                            {
                                if (isLogined)
                                {
                                    if (couponItem.UserId == currentUserId)
                                    {
                                        if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                                        {
                                            var creator = _userService.GetById(coupon.UserId);
                                            if (creator.UserType == UserType.Admin)
                                                reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                            else
                                            {
                                                var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                                if (productUserIds.Contains(productUserId))
                                                    reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                            }
                                        }
                                        else
                                        {
                                            if (couponItem.ProductUserId == productUserId)
                                                reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                                        }
                                    }
                                }
                                else
                                {
                                    isValid = false;
                                    return;
                                }
                            }
                        }
                        else
                        {
                            isValid = false;
                            return;
                        }
                    }
                    else
                        return;
                }
                else
                    return;
            }
            else if (coupon.CouponType == CouponType.InPersonPayment)
            {
                int quantity = cartQuantity;

                var couponCookieValue = getCouponCookieValue(productUserCode, isLogined, userName);

                checkCurrentProductUsedCoupon(couponItem, couponCookieValue, "type0", ref isValid);

                var allCouponCookieValue = getAllCouponCookieValue(isLogined, userName);

                checkAllUsedCoupon(couponItem, allCouponCookieValue, ref quantity, ref isValid, false);

                if (isValid)
                {
                    string currencyCookieValue = Request.Cookies[Encrypt("currency")];

                    if (!string.IsNullOrEmpty(currencyCookieValue))
                    {
                        currencyCookieValue = Decrypt(currencyCookieValue, false);
                        var currentCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);

                        if (couponItem.ProductUserId == productUserId)
                            reduceAmount(coupon, couponItem, quantity, productUserCode, finalPrice, discountPrice, ref newPrice, isLogined, userName, ref isValid, currentCurrency);
                    }
                    else
                    {
                        isValid = false;
                        return;
                    }
                }
                else
                    return;
            }
        }

        private string getCouponCookieValue(int productUserCode, bool isLogined, string userName)
        {
            var couponCookieValue = string.Empty;

            if (isLogined)
            {
                var cookieName = userName + "_Coupon_" + productUserCode;

                couponCookieValue = GetCookiesValue(HttpContext, Encrypt(cookieName));

                ExpirCookie(HttpContext, "GuestUser_Coupon_" + productUserCode);
            }
            else
            {
                var cookieName = "GuestUser_Coupon_" + productUserCode;
                couponCookieValue = GetCookiesValue(HttpContext, Encrypt(cookieName));
            }

            return couponCookieValue;
        }

        private string getAllCouponCookieValue(bool isLogined, string userName)
        {
            var couponCookieValue = string.Empty;

            if (isLogined)
            {
                var cookieName = userName + "_AllCoupon";

                couponCookieValue = GetCookiesValue(HttpContext, Encrypt(cookieName));
            }
            else
            {
                var cookieName = "GuestUser_AllCoupon";
                couponCookieValue = GetCookiesValue(HttpContext, Encrypt(cookieName));
            }

            return couponCookieValue;
        }

        private void checkCurrentProductUsedCoupon(CouponItems couponItem, string couponCookieValue, string type, ref bool isValid)
        {
            if (!string.IsNullOrEmpty(couponCookieValue))
            {
                isValid = false;
                return;
            }
        }

        private void getCurrentProductUsedCoupon(string couponCookieValue, List<CouponOrderItemViewModel> checkUsedCoupons)
        {
            if (!string.IsNullOrEmpty(couponCookieValue))
            {
                couponCookieValue = Decrypt(couponCookieValue, false);

                string[] couponValueSplited = couponCookieValue.Split('|');
                foreach (var item in couponValueSplited)
                {
                    string[] couponLevelOne = item.Split(',');
                    string[] couponLevelTwo = couponLevelOne[0].Split('_');

                    var usedCouponItemId = Guid.Parse(couponLevelTwo[1]);
                    var couponType = couponLevelOne[2];
                    var quantity = Convert.ToInt32(couponLevelOne[1]);

                    var checkUsedCoupon = new CouponOrderItemViewModel
                    {
                        CouponItemId = usedCouponItemId,
                        CouponType = couponType == "type0" ? CouponType.Discount : CouponType.InPersonPayment,
                        Quantity = quantity
                    };

                    checkUsedCoupons.Add(checkUsedCoupon);
                }
            }
        }

        private void checkAllUsedCoupon(CouponItems couponItem, string couponCookieValue, ref int quantity, ref bool isValid, bool inDiscount)
        {
            if (!string.IsNullOrEmpty(couponCookieValue))
            {
                couponCookieValue = Decrypt(couponCookieValue, false);

                string[] couponValueSplited = couponCookieValue.Split('|');
                foreach (var item in couponValueSplited)
                {
                    string[] couponLevelOne = item.Split(',');

                    string[] couponLevelTwo = couponLevelOne[0].Split('_');
                    var amountOfUses = Convert.ToInt32(couponLevelOne[1]);

                    var usedCouponItemId = Guid.Parse(couponLevelTwo[1]);
                    if (usedCouponItemId == couponItem.Id)
                    {
                        isValid = false;
                        return;
                    }
                }
            }
        }

        private void getAllUsedCoupon(string couponCookieValue, List<CheckUsedCouponItemViewModel> checkAllUsedCoupons)
        {
            if (!string.IsNullOrEmpty(couponCookieValue))
            {
                couponCookieValue = Decrypt(couponCookieValue, false);

                string[] couponValueSplited = couponCookieValue.Split('|');
                foreach (var item in couponValueSplited)
                {
                    string[] couponLevelOne = item.Split(',');

                    string[] couponLevelTwo = couponLevelOne[0].Split('_');
                    var amountOfUses = Convert.ToInt32(couponLevelOne[1]);

                    var usedCouponItemId = Guid.Parse(couponLevelTwo[1]);

                    var checkUsedCoupon = new CheckUsedCouponItemViewModel
                    {
                        AmountOfUses = amountOfUses,
                        CouponItemId = usedCouponItemId
                    };

                    checkAllUsedCoupons.Add(checkUsedCoupon);
                }
            }
        }

        private void reduceAmount(Coupon coupon, CouponItems couponItem, int quantity, int productUserCode, float finalPrice, float discountPrice, ref float newPrice, bool isLogined, string userName, ref bool isValid, Currency currency)
        {
            if (coupon.IsSum)
            {
                float newRate = coupon.Rate;
                if (currency != coupon.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                    if (currencyExchange != null)
                        newRate = coupon.Rate * currencyExchange.Rate;
                }

                float totalPrice = 0;

                for (int i = 0; i < quantity; i++)
                {
                    float newFinalPrice = finalPrice - newRate;
                    totalPrice += newFinalPrice;
                }

                addCookieCouponOrderItem(couponItem, quantity, productUserCode, coupon.AmountOfUses, coupon.CouponType, isLogined, userName);
                discountPrice = (discountPrice - (quantity * finalPrice)) + totalPrice;
                newPrice = discountPrice;
                isValid = true;
            }
            else if (coupon.IsPercentage)
            {
                float totalPrice = 0;

                for (int i = 0; i < quantity; i++)
                {
                    float newFinalPrice = finalPrice - (finalPrice * coupon.Rate) / 100;
                    totalPrice += newFinalPrice;
                }

                addCookieCouponOrderItem(couponItem, quantity, productUserCode, coupon.AmountOfUses, coupon.CouponType, isLogined, userName);
                discountPrice = (discountPrice - (quantity * finalPrice)) + totalPrice;
                newPrice = discountPrice;
                isValid = true;
            }
        }

        private void addCookieCouponOrderItem(CouponItems couponItem, int quantity, int productUserCode, int amountOfUses, CouponType couponType, bool isLogined, string userName)
        {
            var cookieName = string.Empty;
            var allCouponCookieName = string.Empty;

            if (isLogined)
            {
                cookieName = userName + "_Coupon_" + productUserCode;
                allCouponCookieName = userName + "_AllCoupon";
            }
            else
            {
                cookieName = "GuestUser_Coupon_" + productUserCode;
                allCouponCookieName = "GuestUser_AllCoupon";
            }

            var type = couponType == CouponType.Discount ? "type0" : "type1";

            var cookieValue = "Coupon_" + couponItem.Id.ToString() + "," + quantity.ToString() + "," + type;

            //ExpirCookie(HttpContext, cookieName);
            AddCouponCookie(HttpContext, cookieName, cookieValue, false);

            var newAmountOfUses = amountOfUses - quantity;

            var allCouponCookieValue = "Coupon_" + couponItem.Id.ToString() + "," + newAmountOfUses.ToString();

            AddCouponCookie(HttpContext, allCouponCookieName, allCouponCookieValue, true);
        }

        private void checkCartCouponCookie(CartViewModel model)
        {
            var allCouponCookieValue = getAllCouponCookieValue(model.CheckUser.IsLogin, model.CheckUser.UserName);

            if (!string.IsNullOrEmpty(allCouponCookieValue))
            {
                getAllUsedCoupon(allCouponCookieValue, model.CheckUsedCouponItems);

                if (model.CheckUsedCouponItems.Count() > 0)
                    model.HasCoupon = true;

                var couponItemList = _couponItemService.GetAll().Include(a => a.Coupon).AsEnumerable();

                foreach (var item in model.ProductCartList)
                {
                    if (model.CheckUser.IsLogin)
                        ExpirCookie(HttpContext, "GuestUser_Coupon_" + item.Code);

                    var couponCookieValue = getCouponCookieValue(item.Code, model.CheckUser.IsLogin, model.CheckUser.UserName);
                    getCurrentProductUsedCoupon(couponCookieValue, item.CouponOrderItems);

                    if (item.CouponOrderItems.Count() > 0)
                    {
                        var currentCouponItem = couponItemList.Join(item.CouponOrderItems, a => a.Id, b => b.CouponItemId, (first, second) => first).AsEnumerable();

                        if (currentCouponItem.Any())
                        {
                            foreach (var couponItem in currentCouponItem)
                            {
                                item.CouponOrderItems.Remove(item.CouponOrderItems.Where(a => a.CouponItemId == couponItem.Id).FirstOrDefault());

                                if (couponItem.Coupon.CouponType == CouponType.Discount)
                                {
                                    int amountOfUses = couponItem.Coupon.AmountOfUses;
                                    int quantity = 0;
                                    if (amountOfUses > item.CartCount)
                                        quantity = item.CartCount;
                                    else
                                        quantity = amountOfUses;

                                    if (couponItem.UserId == null || couponItem.UserId == Guid.Empty)
                                    {
                                        if (model.CheckUser.IsLogin)
                                        {
                                            var couponOrderItem = _couponOrderItemService.GetAll().Include(a => a.CouponItems.Coupon).Where(a => a.UserId == CurrentUser.UserId && a.CouponItemsId == couponItem.Id && a.CouponItems.Coupon.CouponType == CouponType.Discount);
                                            if (couponOrderItem.Any())
                                            {
                                                int usesCount = 0;
                                                foreach (var couponOrderItemCount in couponOrderItem)
                                                    usesCount += couponOrderItemCount.Quantity;

                                                if (usesCount < amountOfUses)
                                                {
                                                    var remainingQuantity = amountOfUses - usesCount;

                                                    if (remainingQuantity <= quantity)
                                                        quantity = remainingQuantity;
                                                    else
                                                        quantity = item.CartCount;

                                                    item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                }
                                            }
                                            else
                                            {
                                                if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                                                {
                                                    var creator = _userService.GetById(couponItem.Coupon.UserId);
                                                    if (creator.UserType == UserType.Admin)
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                    else
                                                    {
                                                        var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                                        if (productUserIds.Contains(item.Id))
                                                            item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                    }
                                                }
                                                else
                                                {
                                                    if (couponItem.ProductUserId == item.Id)
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                                            {
                                                var creator = _userService.GetById(couponItem.Coupon.UserId);
                                                if (creator.UserType == UserType.Admin)
                                                    item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                else
                                                {
                                                    var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                                    if (productUserIds.Contains(item.Id))
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                }
                                            }
                                            else
                                            {
                                                if (couponItem.ProductUserId == item.Id)
                                                    item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (model.CheckUser.IsLogin)
                                        {
                                            if (couponItem.UserId == CurrentUser.UserId)
                                            {
                                                if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                                                {
                                                    var creator = _userService.GetById(couponItem.Coupon.UserId);
                                                    if (creator.UserType == UserType.Admin)
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                    else
                                                    {
                                                        var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                                        if (productUserIds.Contains(item.Id))
                                                            item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                    }
                                                }
                                                else
                                                {
                                                    if (couponItem.ProductUserId == item.Id)
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    int quantity = item.CartCount;

                                    if (couponItem.ProductUserId == item.Id)
                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                }
                            }
                        }
                    }
                }
            }

            model.TotalPrice = calculateFinalPaymentPrice(model.ProductCartList, model.CartCurrency);

            var hasCoupon = model.ProductCartList.Where(a => a.HasProductCoupon).Any();
            if (hasCoupon)
                model.SavePrice = _entityHelper.ConvertFloatValueToTwoDigit(model.SumPrice - model.TotalPrice);
            else
            {
                model.SavePrice = 0;
                model.SumPrice = model.TotalPrice;
            }

        }

        private float reduceCartAmount(Coupon coupon, CouponItems couponItems, ProductDetailCartViewModel model, int quantity, float price, float finalPrice, Currency currency)
        {
            if (coupon.IsSum)
            {
                float newRate = coupon.Rate;
                if (currency != coupon.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                    if (currencyExchange != null)
                        newRate = coupon.Rate * currencyExchange.Rate;
                }

                float totalPrice = 0;

                for (int i = 0; i < quantity; i++)
                {
                    float newFinalPrice = price - newRate;
                    totalPrice += newFinalPrice;
                }

                finalPrice = (finalPrice - (quantity * price)) + totalPrice;
            }
            else if (coupon.IsPercentage)
            {
                float totalPrice = 0;

                for (int i = 0; i < quantity; i++)
                {
                    float newFinalPrice = price - (price * coupon.Rate) / 100;
                    totalPrice += newFinalPrice;
                }

                finalPrice = (finalPrice - (quantity * price)) + totalPrice;
            }

            model.CouponOrderItems.Remove(model.CouponOrderItems.Where(a => a.CouponItemId == couponItems.Id).FirstOrDefault());

            var usedCouponItem = new CouponOrderItemViewModel
            {
                CouponItemId = couponItems.Id,
                CouponType = coupon.CouponType,
                Quantity = quantity,
            };

            model.CouponOrderItems.Add(usedCouponItem);
            model.HasProductCoupon = true;

            if (coupon.CouponType == CouponType.InPersonPayment)
                model.UsedInCashPay = true;

            return finalPrice;
        }

        public float calculateFinalPaymentPrice(List<ProductDetailCartViewModel> models, Currency currency)
        {
            float totalPrice = 0;

            foreach (var item in models)
            {
                float price = 0;
                float finalPrice = 0;

                var productUser = _productUserService.GetById(item.Id);
                price = productUser.Price;

                if (productUser.Currency != currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(productUser.Currency, currency);
                    if (currencyExchange != null)
                        price = price * currencyExchange.Rate;
                }

                if (item.PriceDiscountId != null && item.PriceDiscountId != Guid.Empty)
                {
                    var priceDiscount = _priceDiscountService.GetById((Guid)item.PriceDiscountId);
                    price = price - (price * priceDiscount.Rate) / 100;
                }

                finalPrice = price * item.CartCount;

                if (item.CouponOrderItems.Count() > 0)
                {
                    foreach (var couponOrder in item.CouponOrderItems)
                    {
                        var couponId = _couponItemService.GetById(couponOrder.CouponItemId).CouponId;
                        var coupon = _couponService.GetById(couponId);

                        if (coupon.IsPercentage)
                            finalPrice = finalPrice - (price * (coupon.Rate * couponOrder.Quantity)) / 100;
                        else
                        {
                            if (currency != coupon.Currency)
                            {
                                var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                                if (currencyExchange != null)
                                {
                                    float newRate = coupon.Rate * currencyExchange.Rate;
                                    finalPrice = finalPrice - (newRate * couponOrder.Quantity);
                                }
                                else
                                    finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);

                            }
                            else
                                finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);
                        }
                    }
                }

                totalPrice += finalPrice;
            }

            totalPrice = _entityHelper.ConvertFloatValueToTwoDigit(totalPrice);
            return totalPrice;
        }
        #endregion
    }
}