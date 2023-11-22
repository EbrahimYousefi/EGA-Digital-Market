using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Authentication;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.ViewModels.Commudity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DGS.UI.Controllers
{
    public class BaseController : Controller
    {
        public int ElementsCountPerPage { get { return 10; } }
        public int FilterProductCountPerPage { get { return 12; } }
        static string key { get; set; } = "A!9HHhi%XjjYY4YP2@Nob009X";
        private IUserService _userService;
        private IProductUserService _productUserService;
        private IProductService _productService;
        private IDocumentService _documentService;
        private IPriceDiscountService _priceDiscountService;
        private IProductTagService _productTagService;
        private IEntityHelper _entityHelper;

        protected LogginedStatus CurrentUser { get; set; }

        public BaseController()
        {
            CurrentUser = new LogginedStatus();
        }

        public BaseController(IUserService userService,
            IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            CurrentUser = new LogginedStatus(userService, httpContextAccessor);
        }

        public BaseController(
            IUserService userService,
            IProductUserService productUserService,
            IProductService productService,
            IDocumentService documentService,
            IPriceDiscountService priceDiscountService,
            IHttpContextAccessor httpContextAccessor,
            IProductTagService productTagService,
            IEntityHelper entityHelper)
        {
            _userService = userService;
            _productUserService = productUserService;
            _productService = productService;
            _documentService = documentService;
            _priceDiscountService = priceDiscountService;
            _productTagService = productTagService;
            _entityHelper = entityHelper;
            CurrentUser = new LogginedStatus(userService, httpContextAccessor);
        }

        public void SetCookie(string cookieName, string value, bool encryptValue = true, bool isRemember = false)
        {
            value = encryptValue ? Encrypt(value) : value;
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            var cookieOption = new CookieOptions
            {
                Expires = isRemember ? DateTime.Now.AddDays(10) : DateTime.Now.AddDays(1),
                Path = "/",
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                IsEssential = true,
            };
            Response.Cookies.Append(cookieName, value, cookieOption);
        }

        protected void AddCartCookies(HttpContext context, string cookieName, string value, bool encryptValue = true)
        {
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                string cartValue = context.Request.Cookies[cookieName].ToString();
                cartValue = Decrypt(cartValue, false);
                string[] allCartValueSplit = value.Split("|");
                if (allCartValueSplit.Length == 1)
                {
                    string[] eachCartValueSplit = allCartValueSplit[0].Split(',');
                    if (!cartValue.Contains(eachCartValueSplit[0]))
                    {
                        string newCartValue = cartValue + "|" + allCartValueSplit[0];
                        Response.Cookies.Delete(cookieName);
                        SetCartCookies(cookieName, newCartValue);
                    }
                }
                else
                {
                    string newCartValue = (!string.IsNullOrEmpty(cartValue)) ? cartValue : string.Empty;
                    for (int i = 0; i < allCartValueSplit.Length; i++)
                    {
                        string[] eachCartValueSplit = allCartValueSplit[i].Split(',');
                        if (!cartValue.Contains(eachCartValueSplit[0]))
                        {
                            newCartValue += (!string.IsNullOrEmpty(newCartValue)) ? "|" + allCartValueSplit[i] : allCartValueSplit[i];
                        }
                    }

                    Response.Cookies.Delete(cookieName);
                    SetCartCookies(cookieName, newCartValue);
                }
            }
            else
                SetCartCookies(cookieName, value);
        }

        protected void AddFavoriteCookies(HttpContext context, string cookieName, string value, bool encryptValue = true)
        {
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                string cartValue = context.Request.Cookies[cookieName].ToString();
                cartValue = Decrypt(cartValue, false);
                if (!cartValue.Contains(value))
                {
                    string newCartValue = cartValue + "|" + value;
                    Response.Cookies.Delete(cookieName);
                    SetCartCookies(cookieName, newCartValue);
                }
            }
            else
                SetCartCookies(cookieName, value);
        }

        public void AddCouponCookie(HttpContext context, string cookieName, string value, bool allCoupon, bool encryptValue = true)
        {
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                if (allCoupon)
                {
                    string couponValue = context.Request.Cookies[cookieName].ToString();
                    couponValue = Decrypt(couponValue, false);
                    string[] allCouponValueSplit = value.Split("|");
                    if (allCouponValueSplit.Length == 1)
                    {
                        string newCouponValue = couponValue + "|" + allCouponValueSplit[0];
                        Response.Cookies.Delete(cookieName);
                        SetCartCookies(cookieName, newCouponValue, true);
                    }
                    else
                    {
                        string newCartValue = (!string.IsNullOrEmpty(couponValue)) ? couponValue : string.Empty;
                        for (int i = 0; i < allCouponValueSplit.Length; i++)
                            newCartValue += (!string.IsNullOrEmpty(newCartValue)) ? "|" + allCouponValueSplit[i] : allCouponValueSplit[i];

                        Response.Cookies.Delete(cookieName);
                        SetCartCookies(cookieName, newCartValue, true);
                    }
                }
                else
                {
                    Response.Cookies.Delete(cookieName);
                    SetCartCookies(cookieName, value, true);
                }
            }
            else
                SetCartCookies(cookieName, value, true);
        }

        private void SetCartCookies(string cookieName, string value, bool isCoupon = false, bool encryptValue = true)
        {
            int cookieTime = 1;
            string favoriteCookieName = Encrypt("Favorite");
            if (cookieName.Contains(favoriteCookieName))
                cookieTime = 30;
            var cookieOption = new CookieOptions
            {
                Expires = isCoupon == true ? DateTime.Now.AddHours(1) : DateTime.Now.AddDays(cookieTime),
                Path = "/",
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                IsEssential = true,
            };

            value = encryptValue ? Encrypt(value) : value;
            Response.Cookies.Append(cookieName, value, cookieOption);
        }

        protected void GetCartCookies(CartViewModel model)
        {
            string cartValues;
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                cartValues = GetCookiesValue(HttpContext, Encrypt(user.UserName));
            else
                cartValues = GetCookiesValue(HttpContext, Encrypt("GuestUser"));

            cartValues = Decrypt(cartValues, false);
            string[] cartValueSplited = cartValues.Split('|');
            if ((cartValueSplited[0] != string.Empty) && (cartValueSplited[0] != null))
            {
                model.SumPrice = 0;
                int count = 0;
                foreach (var item in cartValueSplited)
                {
                    string[] cartItems = item.Split(',');
                    if (Convert.ToInt32(cartItems[1]) > 0)
                    {
                        string[] cart = cartItems[0].Split('_');
                        int productUserCode = int.Parse(cart[1]);
                        var obj = _productUserService.GetAll().Include(p => p.Product).Where(p => p.Code == productUserCode && p.CurrentStatus == Status.Accepted && p.Stock > 0 && p.Product.IsDeleted == false).FirstOrDefault();
                        if (obj != null)
                        {
                            bool isBlock = false;
                            if (user != null)
                                isBlock = _entityHelper.CheckUserInStoreBlackList(user.Id, obj.Id);

                            if (!isBlock)
                            {
                                if (obj.Stock >= Convert.ToInt32(cartItems[1]))
                                {
                                    var currentStock = _entityHelper.GetCurrntProductUserStock(obj.Id);

                                    if (currentStock == 0)
                                        removeFromCookie(user, cartItems, productUserCode);
                                    else if ((currentStock == -1 || currentStock >= Convert.ToInt32(cartItems[1])) && currentStock != 0)
                                    {
                                        count++;
                                        var productUser = Mapper.Map<ProductDetailCartViewModel>(obj);

                                        if (currentStock != -1)
                                            productUser.Stock = currentStock;

                                        if (obj.ProductUserType == ProductUserType.VariablePriceProduct)
                                            gerVariablePriceProductUnit(productUser);

                                        productUser.CartCount = Convert.ToInt32(cartItems[1]);
                                        productUser.ProductEnglishTitle = obj.Product.EnglishTitle;
                                        productUser.ProductCode = obj.Product.Code;
                                        if (obj.Product.IsPreorder && obj.Product.ReleaseDate > DateTime.Now)
                                        {
                                            productUser.IsPreorder = obj.Product.IsPreorder;
                                        }
                                        if (obj.Product.ProductType == ProductType.Physical)
                                            model.IsPhysical = true;
                                        getDefaultDocument(obj, productUser);
                                        getPriceDiscount(model, productUser);
                                        getPlatformInfo(obj, productUser);
                                        productUser.UserName = _entityHelper.GetUserName(obj.UserId);
                                        _entityHelper.CheckInPersonPayment(productUser);
                                        productUser.Price = _entityHelper.ConvertFloatValueToTwoDigit(productUser.Price);
                                        productUser.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(productUser.DiscountPrice);
                                        productUser.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(productUser.FinalPrice);
                                        model.ProductCartList.Add(productUser);
                                    }
                                    else
                                        updateCurrentCookieNewStock(user, cartItems, productUserCode, currentStock);
                                }
                                else
                                    updateCurrentCookieNewStock(user, cartItems, productUserCode, obj.Stock);
                            }
                            else
                                removeFromCookie(user, cartItems, productUserCode);
                        }
                        else
                            removeFromCookie(user, cartItems, productUserCode);
                    }
                }

                model.AllCartCount = count;
                if (model.ProductCartList.Count() > 0)
                    model.CartCurrency = model.ProductCartList.FirstOrDefault().Currency;
                else
                    model.CartCurrency = Currency.USD;
            }
        }

        private void removeFromCookie(User user, string[] cartItems, int productUserCode)
        {
            string value = "Code_" + productUserCode.ToString() + "," + cartItems[1].ToString();
            if (user != null)
                RemoveFromCartCookies(HttpContext, user.UserName, value);
            else
                RemoveFromCartCookies(HttpContext, "GuestUser", value);
        }

        private void updateCurrentCookieNewStock(User user, string[] cartItems, int productUserCode, int stock)
        {
            string value = "Code_" + productUserCode.ToString() + "," + cartItems[1].ToString();
            string newValue = "Code_" + productUserCode.ToString() + "," + stock.ToString();

            if (user != null)
                UpdateCartCookies(HttpContext, user.UserName, value, newValue);
            else
                UpdateCartCookies(HttpContext, "GuestUser", value, newValue);
        }

        private void gerVariablePriceProductUnit(ProductDetailCartViewModel model)
        {
            if (model.VariableItemUnit < 1000)
            {
                model.VariablePriceProductUnitValue = model.VariableItemUnit.ToString();
            }
            else if (model.VariableItemUnit >= 1000 && model.VariableItemUnit <= 100000)
            {
                var unit = model.VariableItemUnit / 1000;
                model.VariablePriceProductUnitValue = unit.ToString() + "K";
            }
            else if (model.VariableItemUnit >= 1000000 && model.VariableItemUnit <= 100000000)
            {
                var unit = model.VariableItemUnit / 1000000;
                model.VariablePriceProductUnitValue = unit.ToString() + "M";
            }
            else if (model.VariableItemUnit >= 1000000000)
            {
                var unit = model.VariableItemUnit / 1000000000;
                model.VariablePriceProductUnitValue = unit.ToString() + "B";
            }
        }

        protected InCartProductViewModel CheckInCartCookiesProduct(int currentProductUserCode)
        {
            var model = new InCartProductViewModel();

            string cartValues;
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                cartValues = GetCookiesValue(HttpContext, Encrypt(user.UserName));
            else
                cartValues = GetCookiesValue(HttpContext, Encrypt("GuestUser"));

            cartValues = Decrypt(cartValues, false);

            string[] cartValueSplited = cartValues.Split('|');

            if ((cartValueSplited[0] != string.Empty) && (cartValueSplited[0] != null))
            {
                foreach (var item in cartValueSplited)
                {
                    string[] cartItems = item.Split(',');

                    if (Convert.ToInt32(cartItems[1]) > 0)
                    {
                        string[] cart = cartItems[0].Split('_');
                        int productUserCode = int.Parse(cart[1]);
                        int quantity = int.Parse(cartItems[1]);

                        var obj = _productUserService.GetAll().Include(p => p.Product).Where(p => p.Code == productUserCode && p.CurrentStatus == Status.Accepted && p.Stock > 0 && p.Product.IsDeleted == false).FirstOrDefault();
                        if (obj != null)
                        {
                            if (obj.Code == currentProductUserCode)
                            {
                                model.InCart = true;
                                model.Quantity = quantity;
                            }
                        }
                    }
                }
            }

            return model;
        }

        protected void GetFavoriteCookies(FavoriteViewModel model)
        {
            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            if (!string.IsNullOrEmpty(favoriteCookieValue))
            {
                string[] favoriteValueSplited = favoriteCookieValue.Split('|');
                if ((favoriteValueSplited != null))
                {
                    int count = 0;
                    foreach (var item in favoriteValueSplited)
                    {
                        if (item != null)
                        {
                            int productCode = int.Parse(item);
                            var product = _productService.GetAll().Where(a => a.Code == productCode && a.IsDeleted == false).FirstOrDefault();
                            if (product != null)
                            {
                                count++;
                                var currentProduct = Mapper.Map<ProductShowViewModel>(product);
                                _entityHelper.GetBestOffer(currentProduct, currencyCookieValue);
                                _entityHelper.GetPlatformoIcon(currentProduct);
                                checkIsPreOrder(currentProduct);
                                getProductCoverImage(currentProduct);
                                if (currentProduct.ProductOffers != null)
                                {
                                    currentProduct.ProductOffers.Price = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.Price);
                                    currentProduct.ProductOffers.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.FinalPrice);
                                    currentProduct.ProductOffers.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.DiscountPrice);
                                }
                                model.ProducList.Add(currentProduct);
                            }
                        }
                    }

                    model.AllFavoriteCount = count;
                }
            }
        }

        private void getPlatformInfo(ProductUser obj, ProductDetailCartViewModel productUser)
        {
            var productTagPlatform = _productTagService.GetAll().Include(a => a.Tag).Where(a => a.ProductId == obj.ProductId && a.Tag.TagType == TagType.Platform).Select(t => t.Tag).FirstOrDefault();
            productUser.PlatformCode = productTagPlatform.Code;
            productUser.PlatformEnglishTitle = productTagPlatform.EnglishTitle;
            var platformIcon = _entityHelper.GetProductDocument(productTagPlatform.Id, DocumentType.Icon);
            productUser.PlatformIcon = Mapper.Map<DocumentViewModel>(platformIcon);
        }

        private void getPriceDiscount(CartViewModel model, ProductDetailCartViewModel productUser)
        {
            string currencyCookieValue = Request.Cookies[Encrypt("currency")];
            if (!string.IsNullOrEmpty(currencyCookieValue))
            {
                currencyCookieValue = Decrypt(currencyCookieValue, false);
                if (productUser.Currency.ToString() != currencyCookieValue)
                {
                    var currentCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                    var currencyExchange = _entityHelper.CurrencyExchange(productUser.Currency, currentCurrency);
                    if (currencyExchange != null)
                    {
                        productUser.Currency = currencyExchange.ToCurrency;
                        productUser.Price = productUser.Price * currencyExchange.Rate;
                    }
                    productUser.Price = _entityHelper.ConvertFloatValueToTwoDigit(productUser.Price);
                }
            }
            var priceDiscount = _priceDiscountService.GetAll().Where(a => a.ProductUserId == productUser.Id && (a.ToDate > DateTime.Now || a.ToDate == null)).OrderByDescending(a => a.FromDate).FirstOrDefault();
            if (priceDiscount != null)
            {
                productUser.PriceDiscountRate = _entityHelper.ConvertFloatValueToTwoDigit(priceDiscount.Rate);
                productUser.DiscountPrice = productUser.Price - (productUser.Price * priceDiscount.Rate) / 100;
                productUser.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(productUser.DiscountPrice);
                model.SumPrice += productUser.DiscountPrice * productUser.CartCount;
                productUser.PriceDiscountId = priceDiscount.Id;
            }
            else
                model.SumPrice += productUser.Price * productUser.CartCount;

            if (productUser.DiscountPrice != 0)
                productUser.FinalPrice = productUser.DiscountPrice;
            else
                productUser.FinalPrice = productUser.Price;

            model.SumPrice = _entityHelper.ConvertFloatValueToTwoDigit(model.SumPrice);
            productUser.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(productUser.FinalPrice);
        }

        private void getDefaultDocument(ProductUser obj, ProductDetailCartViewModel productUser)
        {
            var defaultDocument = _entityHelper.GetProductDocument(obj.ProductId, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
            {
                productUser.DefaultDocument = Mapper.Map<DocumentViewModel>(defaultDocument);
            }
        }

        protected string GetCookiesValue(HttpContext context, string cookieName)
        {
            string cartValues = "";
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
                cartValues = context.Request.Cookies[cookieName].ToString();
            return cartValues;
        }

        protected int GetCartCookiesCount(HttpContext context, string cookieName, bool encryptValue = true)
        {
            int count = 0;
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                string cookieValue = context.Request.Cookies[cookieName].ToString();
                cookieValue = Decrypt(cookieValue, false);
                string[] previousValueSplited = cookieValue.Split('|');
                if (previousValueSplited[0] != null && previousValueSplited[0] != string.Empty)
                {
                    foreach (var item in previousValueSplited)
                    {
                        string[] Temp1 = item.Split(',');
                        if (Convert.ToInt32(Temp1[1]) > 0)
                            count++;
                    }
                }
                return count;
            }
            else return 0;
        }

        protected int GetFavoriteCookiesCount(HttpContext context, string cookieName, bool encryptValue = true)
        {
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                string cookieValue = context.Request.Cookies[cookieName].ToString();
                cookieValue = Decrypt(cookieValue, false);
                string[] previousValueSplited = cookieValue.Split('|');

                return previousValueSplited.Length;
            }
            else
                return 0;
        }

        protected void RemoveFromCartCookies(HttpContext context, string cookieName, string value, bool encryptValue = true)
        {
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                string previousCookieValues = Request.Cookies[cookieName];
                previousCookieValues = Decrypt(previousCookieValues, false);
                int previousValueLengh = previousCookieValues.Length;
                int newValueFirstIndex = previousCookieValues.IndexOf(value);
                int newValueLengh = value.Length;
                if ((newValueFirstIndex + newValueLengh) == previousValueLengh && newValueFirstIndex != 0)
                    previousCookieValues = previousCookieValues.Remove(newValueFirstIndex - 1, newValueLengh + 1);
                else if ((newValueFirstIndex + newValueLengh) == previousValueLengh && newValueLengh == previousValueLengh && newValueFirstIndex == 0)
                    previousCookieValues = previousCookieValues.Remove(newValueFirstIndex, newValueLengh);
                else
                    previousCookieValues = previousCookieValues.Remove(newValueFirstIndex, newValueLengh + 1);

                if (!string.IsNullOrEmpty(previousCookieValues))
                {
                    Response.Cookies.Delete(cookieName);
                    SetCartCookies(cookieName, previousCookieValues);
                }
                else
                {
                    var user = _userService.GetById(CurrentUser.UserId);

                    if (user != null)
                    {
                        ExpirCookie(HttpContext, user.UserName + "_AllCoupon");
                    }
                    else
                    {
                        ExpirCookie(HttpContext, "GuestUser_AllCoupon");
                    }

                    ExpirCookie(HttpContext, cookieName, false);
                }
            }
        }

        protected void UpdateCartCookies(HttpContext context, string cookieName, string value, string newValue, bool encryptValue = true)
        {
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                string previousCookieValues = Request.Cookies[cookieName];
                previousCookieValues = Decrypt(previousCookieValues, false);
                previousCookieValues = previousCookieValues.Replace(value, newValue);
                if (!string.IsNullOrEmpty(previousCookieValues))
                {
                    Response.Cookies.Delete(cookieName);
                    SetCartCookies(cookieName, previousCookieValues);
                }
                else
                    ExpirCookie(HttpContext, cookieName, false);
            }
        }

        protected void ExpirCookie(HttpContext context, string cookieName, bool encryptValue = true)
        {
            cookieName = encryptValue ? Encrypt(cookieName) : cookieName;
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
                Response.Cookies.Delete(cookieName);
        }

        private void getProductCoverImage(ProductShowViewModel currentProduct)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentProduct.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentProduct.Document = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private static void checkIsPreOrder(ProductShowViewModel currentProduct)
        {
            if (currentProduct.IsPreorder && currentProduct.ReleaseDate < DateTime.Now)
            {
                currentProduct.IsPreorder = false;
            }
        }

        public string loadLightModeCookie()
        {
            string value = string.Empty;

            string modeCookieValue = Request.Cookies[Encrypt("lightMode")];
            modeCookieValue = Decrypt(modeCookieValue, false);
            value = modeCookieValue;

            return value;
        }

        protected static string Encrypt(string text)
        {
            using (var md5 = new MD5CryptoServiceProvider())
            {
                using (var tdes = new TripleDESCryptoServiceProvider())
                {
                    tdes.Key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                    tdes.Mode = CipherMode.ECB;
                    tdes.Padding = PaddingMode.PKCS7;

                    try
                    {
                        using (var transform = tdes.CreateEncryptor())
                        {
                            byte[] textBytes = UTF8Encoding.UTF8.GetBytes(text);
                            byte[] bytes = transform.TransformFinalBlock(textBytes, 0, textBytes.Length);
                            return Convert.ToBase64String(bytes, 0, bytes.Length);
                        }
                    }
                    catch (Exception)
                    {
                        return null;
                    }
                }
            }
        }

        protected static string Decrypt(string cipher, bool inKey)
        {
            using (var md5 = new MD5CryptoServiceProvider())
            {
                using (var tdes = new TripleDESCryptoServiceProvider())
                {
                    tdes.Key = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                    tdes.Mode = CipherMode.ECB;
                    tdes.Padding = PaddingMode.PKCS7;

                    try
                    {
                        using (var transform = tdes.CreateDecryptor())
                        {
                            byte[] cipherBytes = Convert.FromBase64String(cipher);
                            byte[] bytes = transform.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                            return UTF8Encoding.UTF8.GetString(bytes);
                        }
                    }
                    catch (Exception)
                    {
                        if (inKey)
                        {
                            return "Warning!!! The key contains unauthorized characters. Please check it. The key is \n" + cipher;
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }
        }
    }
}