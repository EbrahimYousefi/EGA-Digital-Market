using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Review;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Review;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.EndUser.ProductDetailsPage;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Review;
using DGS.UI.Attributes;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.HttpHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Commudity;
using DGS.UI.ViewModels.Communication;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Newtonsoft.Json;

namespace DGS.UI.Controllers.Commudity
{
    [SiteSetting]
    [SetLanguage]
    public class ProductsController : BaseController
    {
        private IProductService _productService;
        private IProductCountryService _productCountryService;
        private IUserService _userService;
        private IUserAddressService _userAddressService;
        private IUserContactService _userContactService;
        private IProductUserService _productUserService;
        private IDocumentService _documentService;
        private IProductCategoryService _productCategoryService;
        private IProductTagService _productTagService;
        private ICategoryService _categoryService;
        private ICouponItemService _couponItemService;
        private IOrderItemService _orderItemService;
        private ITagService _tagService;
        private ICommentService _commentService;
        private INotificationsService _notificationsService;
        private IEntityHelper _entityHelper;
        private IYoutubeLinkService _youtubeLinkService;
        private IClientIP _clientIP;
        private ICountryService _countryService;
        private IPriceDiscountService _priceDiscountService;
        private IUnitOfWork _uow;
        public ProductsController(
            IProductService productService,
            IProductCountryService productCountryService,
            ICategoryService categoryService,
            ICouponItemService couponItemService,
            IDocumentService documentService,
            IProductTagService productTagService,
            IProductUserService productUserService,
            IUserService userService,
            IUserAddressService userAddressService,
            IUserContactService userContactService,
            ITagService tagService,
            IOrderItemService orderItemService,
            ICommentService commentService,
            IHttpContextAccessor httpContextAccessor,
            INotificationsService notificationsService,
            IEntityHelper entityHelper,
            IYoutubeLinkService youtubeLinkService,
            IClientIP clientIP,
            ICountryService countryService,
            IPriceDiscountService priceDiscountService,
            IUnitOfWork uow,
            IProductCategoryService productCategoryService) : base(userService, productUserService, productService, documentService, priceDiscountService, httpContextAccessor, productTagService, entityHelper)
        {
            _productService = productService;
            _productCountryService = productCountryService;
            _categoryService = categoryService;
            _couponItemService = couponItemService;
            _documentService = documentService;
            _productTagService = productTagService;
            _tagService = tagService;
            _userService = userService;
            _userAddressService = userAddressService;
            _userContactService = userContactService;
            _productCategoryService = productCategoryService;
            _orderItemService = orderItemService;
            _productUserService = productUserService;
            _commentService = commentService;
            _notificationsService = notificationsService;
            _entityHelper = entityHelper;
            _youtubeLinkService = youtubeLinkService;
            _clientIP = clientIP;
            _countryService = countryService;
            _priceDiscountService = priceDiscountService;
            _uow = uow;
        }

        #region Filter
        public IActionResult Index(int categoryCode, string categoryTitle)
        {
            return View(model: categoryCode);
        }

        public IActionResult FilterProduct(int categoryCode, string filterParameters, Guid? userId = null, int pageNumber = 1)
        {
            var model = new ProductListViewModel();
            var category = _categoryService.GetAll().Where(a => a.Code == categoryCode).FirstOrDefault();
            if (category != null)
            {
                var categoryId = category.Id;
                model.CategoryTitle = category.EnglishTitle;
                model.CategoryCode = categoryCode;
                model.FilterParameters = filterParameters;
                var categoryListLevel2 = _categoryService.GetAll().Include(a => a.ProductCategories).Where(a => a.ParentId == categoryId).AsEnumerable();
                if (categoryListLevel2.Any())
                {
                    var categoryListLevel3 = _categoryService.GetAll().Include(a => a.ProductCategories).Join(categoryListLevel2, c => c.ParentId, cc => cc.Id, (first, second) => first).AsEnumerable();
                    if (categoryListLevel3.Any())
                        getProductsForHighLevelCategory(model, categoryListLevel3, filterParameters);
                    else
                        getProductsForHighLevelCategory(model, categoryListLevel2, filterParameters);
                }
                else
                    getProductsForLowLevelCategory(model, categoryId, filterParameters);
            }
            else
            {
                model.CategoryTitle = "Categories";
                getAllProduct(model, filterParameters);
            }
            getPaginateResult(pageNumber, model);
            return View(model);
        }

        public IActionResult FilterBox(int categoryCode)
        {
            var model = new ProductFilterViewModel();
            getFilterModelCategory(categoryCode, model);
            setFilterModelCurrency(model);
            getFilterModelPlatforms(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult GetCategoryTitle(int categoryCode)
        {
            var category = _categoryService.GetAll().Where(a => a.Code == categoryCode).FirstOrDefault();
            if (category != null)
            {
                string title = Regex.Replace(category.EnglishTitle, @"[^\w\d]", "-");
                return Json(new { success = true, categoryTitle = title });
            }
            else
                return Json(new { success = true, categoryTitle = "all-categories" });
        }

        [HttpPost]
        public IActionResult SerializeFilterModel(ProductFilterViewModel model)
        {
            var result = JsonConvert.SerializeObject(model);
            return Json(new { success = true, result });
        }
        #endregion

        #region Detail
        public IActionResult Details(int productCode, string productTitle, string store = "")
        {
            var product = _productService.GetAll().Where(a => a.Code == productCode && a.Status == Status.Accepted && a.IsDeleted == false).FirstOrDefault();
            if (product != null)
            {
                string favoriteCookieValue = string.Empty;
                var user = _userService.GetById(CurrentUser.UserId);
                if (user != null)
                    favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

                var model = Mapper.Map<ProductDetailViewModel>(product);
                if (model.IsPreorder && model.ReleaseDate < DateTime.Now)
                {
                    model.IsPreorder = false;
                    model.ReleaseDate = null;
                }

                model.IsFavorite = checkIsFavorite(favoriteCookieValue, model.Code);

                if (!string.IsNullOrEmpty(store) && store != "product")
                {
                    var seller = _userService.GetAll().Where(a => a.UserName == store).FirstOrDefault();
                    if (seller != null)
                    {
                        var productUser = _productUserService.GetAll().Where(a => a.UserId == seller.Id && a.ProductId == product.Id && a.CurrentStatus == Status.Accepted).FirstOrDefault();
                        if (productUser != null)
                        {
                            model.SellerId = seller.Id;
                            model.SellerUserName = seller.UserName;
                            model.HasSeller = true;
                        }
                    }
                }

                _entityHelper.GetPlatformoIcon(model);
                getProductCoverImage(model);
                getProductDocuments(model);
                getProductCategories(model);
                getProductTags(model);
                return View(model);
            }
            else
                return RedirectToAction("Index", "Home");
        }

        public IActionResult GetProductOffers(Guid productId, string sortBy)
        {
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var productUser = _productUserService.GetAll().Where(a => a.ProductId == productId && a.CurrentStatus == Status.Accepted).AsEnumerable();
            var models = Mapper.Map<List<ProductOffersViewModel>>(productUser);
            foreach (var productOffersItem in models)
            {
                _entityHelper.SetOffersPriceDiscount(productOffersItem, currencyCookieValue);
                productOffersItem.UserName = _entityHelper.GetUserName(productOffersItem.UserId);
                productOffersItem.SaleCount = _entityHelper.GetSaleCount(productOffersItem.Id);
                checkInPersonPayment(productOffersItem);
                getOffersCommentInformation(productOffersItem);

                productOffersItem.Price = _entityHelper.ConvertFloatValueToTwoDigit(productOffersItem.Price);
                productOffersItem.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(productOffersItem.DiscountPrice);
                productOffersItem.PriceDiscountRate = _entityHelper.ConvertFloatValueToTwoDigit(productOffersItem.PriceDiscountRate);
                productOffersItem.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(productOffersItem.FinalPrice);

                var keyCount = _entityHelper.GetCurrntProductUserStock(productOffersItem.Id);

                if (keyCount != -1)
                    productOffersItem.Stock = keyCount;
            }

            if (sortBy == "price")
            {
                var hasStockProduct = Mapper.Map<List<ProductOffersViewModel>>(models.Where(a => a.Stock > 0).OrderBy(a => a.FinalPrice));
                var outOfStockProduct = Mapper.Map<List<ProductOffersViewModel>>(models.Where(a => a.Stock == 0).OrderBy(a => a.FinalPrice));

                var newModels = new List<ProductOffersViewModel>();

                if (hasStockProduct.Any())
                    newModels.AddRange(hasStockProduct);

                if (outOfStockProduct.Any())
                    newModels.AddRange(outOfStockProduct);

                return View(newModels);

            }
            else
            {
                var hasStockProduct = Mapper.Map<List<ProductOffersViewModel>>(models.Where(a => a.Stock > 0).OrderByDescending(p => p.CommentPositiveRate));
                var outOfStockProduct = Mapper.Map<List<ProductOffersViewModel>>(models.Where(a => a.Stock == 0).OrderByDescending(p => p.CommentPositiveRate));

                var newModels = new List<ProductOffersViewModel>();

                if (hasStockProduct.Any())
                    newModels.AddRange(hasStockProduct);

                if (outOfStockProduct.Any())
                    newModels.AddRange(outOfStockProduct);

                return View(newModels);

            }

        }

        private void checkInPersonPayment(ProductOffersViewModel productOffersItem)
        {
            var couponItem = _couponItemService.GetAll().Include(a => a.Coupon).Where(a => a.ProductUserId == productOffersItem.Id && a.Coupon.CouponType == CouponType.InPersonPayment).FirstOrDefault();
            if (couponItem != null)
                productOffersItem.IsInPersonPayment = true;
        }

        public IActionResult GetFirstProductOffer(Guid productUserId, Guid productId, Guid sellerId)
        {
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var model = new FirstOfferViewModel();
            var product = _productService.GetById(productId);

            if (product != null)
            {
                model.ProductId = product.Id;
                model.ProductTitle = product.EnglishTitle;
            }

            if (productUserId == Guid.Empty || productUserId == null)
                return View(model);
            else if (sellerId == Guid.Empty || sellerId == null)
            {
                var productUser = _productUserService.GetById(productUserId);
                bool hasOffer = checkHasOffer(productUserId);

                if (productUser != null && productUser.Stock > 0 && hasOffer && productUser.CurrentStatus == Status.Accepted)
                {
                    getCurrentBestOffer(currencyCookieValue, model, productUser);
                    return View(model);
                }
                else
                {
                    _entityHelper.GetBestOffer(model, currencyCookieValue);

                    if (model.ProductOffer != null)
                    {
                        gerBestOfferSellerInfo(model);
                        model.ProductOffer.SaleCount = _entityHelper.GetSaleCount(model.ProductOffer.Id);
                        getOffersCommentInformation(model.ProductOffer);
                        loadBestOfferUserProfileImage(model);

                        model.ProductOffer.Price = _entityHelper.ConvertFloatValueToTwoDigit(model.ProductOffer.Price);
                        model.ProductOffer.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(model.ProductOffer.DiscountPrice);
                        model.ProductOffer.PriceDiscountRate = _entityHelper.ConvertFloatValueToTwoDigit(model.ProductOffer.PriceDiscountRate);
                        model.ProductOffer.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(model.ProductOffer.FinalPrice);

                        if (model.ProductOffer.ProductUserType == ProductUserType.VariablePriceProduct)
                        {
                            gerVariablePriceProductUnit(model);
                            var checkCart = CheckInCartCookiesProduct(model.ProductOffer.Code);
                            if (checkCart.InCart)
                            {
                                model.ProductOffer.InCart = true;
                                model.ProductOffer.PreviousCartQuantity = checkCart.Quantity;
                            }
                        }
                    }

                    return View(model);
                }
            }
            else
            {
                var sellerProductUser = _productUserService.GetAll().Where(a => a.ProductId == productId && a.UserId == sellerId && a.CurrentStatus == Status.Accepted && a.Stock > 0).FirstOrDefault();

                if (sellerProductUser != null)
                {
                    bool hasOffer = checkHasOffer(sellerProductUser.Id);
                    if (hasOffer)
                        getCurrentBestOffer(currencyCookieValue, model, sellerProductUser);
                }

                return View(model);
            }
        }

        private bool checkHasOffer(Guid productUserId)
        {
            var keyCount = _entityHelper.GetCurrntProductUserStock(productUserId);
            var hasOffer = true;

            if (keyCount != -1 && keyCount == 0)
                hasOffer = false;

            return hasOffer;
        }

        private void getCurrentBestOffer(string currencyCookieValue, FirstOfferViewModel model, ProductUser sellerProductUser)
        {
            model.ProductOffer = Mapper.Map<ProductOffersViewModel>(sellerProductUser);
            _entityHelper.SetOffersPriceDiscount(model.ProductOffer, currencyCookieValue);
            gerBestOfferSellerInfo(model);

            model.ProductOffer.SaleCount = _entityHelper.GetSaleCount(model.ProductOffer.Id);
            getOffersCommentInformation(model.ProductOffer);
            loadBestOfferUserProfileImage(model);

            model.ProductOffer.Price = _entityHelper.ConvertFloatValueToTwoDigit(model.ProductOffer.Price);
            model.ProductOffer.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(model.ProductOffer.DiscountPrice);
            model.ProductOffer.PriceDiscountRate = _entityHelper.ConvertFloatValueToTwoDigit(model.ProductOffer.PriceDiscountRate);
            model.ProductOffer.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(model.ProductOffer.FinalPrice);

            if (model.ProductOffer.ProductUserType == ProductUserType.VariablePriceProduct)
            {
                gerVariablePriceProductUnit(model);
                var checkCart = CheckInCartCookiesProduct(model.ProductOffer.Code);
                if (checkCart.InCart)
                {
                    model.ProductOffer.InCart = true;
                    model.ProductOffer.PreviousCartQuantity = checkCart.Quantity;
                }
            }
        }

        private void gerBestOfferSellerInfo(FirstOfferViewModel model)
        {
            var user = _userService.GetById(model.ProductOffer.UserId);
            if (user != null)
            {
                model.ProductOffer.UserName = user.UserName;
                model.ProductOffer.UserCode = user.Code;
            }
        }

        private void gerVariablePriceProductUnit(FirstOfferViewModel model)
        {
            if (model.ProductOffer.VariableItemUnit < 1000)
            {
                model.ProductOffer.VariablePriceProductUnitValue = model.ProductOffer.VariableItemUnit.ToString();
            }
            else if (model.ProductOffer.VariableItemUnit >= 1000 && model.ProductOffer.VariableItemUnit <= 100000)
            {
                var unit = model.ProductOffer.VariableItemUnit / 1000;
                model.ProductOffer.VariablePriceProductUnitValue = unit.ToString() + "K";
            }
            else if (model.ProductOffer.VariableItemUnit >= 1000000 && model.ProductOffer.VariableItemUnit <= 100000000)
            {
                var unit = model.ProductOffer.VariableItemUnit / 1000000;
                model.ProductOffer.VariablePriceProductUnitValue = unit.ToString() + "M";
            }
            else if (model.ProductOffer.VariableItemUnit >= 1000000000)
            {
                var unit = model.ProductOffer.VariableItemUnit / 1000000000;
                model.ProductOffer.VariablePriceProductUnitValue = unit.ToString() + "B";
            }
        }

        public IActionResult GetProductAvailbleOnIcons(Guid productId)
        {
            var productTagAvailableOn = _productTagService.GetAll().Include(t => t.Tag).Where(a => a.ProductId == productId && a.Tag.TagType == TagType.AvailableOn).Select(t => t.Tag);
            if (productTagAvailableOn.Any())
            {
                var models = Mapper.Map<List<AvailableOnTagViewModel>>(productTagAvailableOn);
                foreach (var availableOnItem in models)
                {
                    var availableOnIcon = _documentService.GetAll().Where(a => a.RelatedId == availableOnItem.Id && a.DocumentType == DocumentType.Icon).FirstOrDefault();
                    if (availableOnIcon != null)
                    {
                        availableOnItem.Icon = Mapper.Map<DocumentViewModel>(availableOnIcon);
                    }
                }
                return View(models);
            }
            return View();

        }

        public IActionResult GetProductDescription(Guid productUserId)
        {
            if (productUserId == Guid.Empty || productUserId == null)
                return View();
            else
            {
                var productUser = _productUserService.GetById(productUserId);
                if (productUser != null)
                {
                    var model = Mapper.Map<ProductOffersViewModel>(productUser);
                    return View(model);
                }
                else
                    return View();
            }
        }

        public IActionResult GetProductComments(Guid productUserId)
        {
            if (productUserId == Guid.Empty || productUserId == null)
                return View();
            else
            {

                var productUser = _productUserService.GetAll().Include(a => a.Product).Include(a => a.User).Where(a => a.Id == productUserId).FirstOrDefault();
                if (productUser != null)
                {
                    var user = _userService.GetById(CurrentUser.UserId);
                    var model = Mapper.Map<ProductOffersViewModel>(productUser);
                    if (user != null && user.Id == productUser.UserId)
                        model.IsSeller = true;
                    model.UserName = _entityHelper.GetUserName(model.UserId);
                    model.SaleCount = _entityHelper.GetSaleCount(model.Id);
                    getOfferAllComments(model);
                    getSellerRefunds(model);
                    setCommentInformation(model);
                    loadUserProfileImage(model);
                    return View(model);
                }
                else
                    return View();
            }
        }

        public IActionResult RelatedGames(Guid productId, string filterParameters)
        {
            var models = new List<ProductShowViewModel>();
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");

            var categoryTitleList = new List<string>();

            try
            {
                categoryTitleList = JsonConvert.DeserializeObject<List<string>>(filterParameters);
            }
            catch
            {
            }

            var categories = _categoryService.GetAll().AsEnumerable();
            categories = categories.Join(categoryTitleList, a => a.EnglishTitle.ToLower(), b => b.ToLower(), (first, second) => first).AsEnumerable();
            var products = _productCategoryService.GetAll().Include(a => a.Product).Where(a => a.Product.Id != productId && a.Product.IsDeleted == false && (a.Product.IsPrivate == false || a.Product.IsPublic == true)).AsEnumerable().Join(categories, a => a.CategoryId, b => b.Id, (first, second) => first).Select(a => a.Product).AsEnumerable();
            products = products.GroupBy(a => a.Id).Select(g => g.First()).AsEnumerable();
            if (products.Any())
            {
                foreach (var productItem in products)
                {
                    var currentProduct = Mapper.Map<ProductShowViewModel>(productItem);
                    _entityHelper.GetBestOffer(currentProduct, currencyCookieValue);
                    _entityHelper.GetPlatformoIcon(currentProduct);
                    getProductCoverImage(currentProduct);
                    if (currentProduct.ProductOffers != null)
                    {
                        currentProduct.ProductOffers.Price = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.Price);
                        currentProduct.ProductOffers.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.FinalPrice);
                        currentProduct.ProductOffers.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.DiscountPrice);
                    }
                    models.Add(currentProduct);
                }
            }

            models = models.OrderBy(a => Guid.NewGuid()).Take(4).ToList();

            return View(models);
        }

        public IActionResult YoutubeVideo(Guid productId)
        {
            var model = new ProductYoutubeVideoViewModel();

            var product = _productService.GetById(productId);
            if (product != null)
            {
                model.ProductTitle = product.EnglishTitle;

                var youtubeLinkList = _youtubeLinkService.GetAll().Where(a => a.RelatedId == product.Id && a.LinkType == LinkType.Product);
                if (youtubeLinkList.Any())
                {
                    model.YoutubeLinkList = Mapper.Map<List<YoutubeLinkList>>(youtubeLinkList);
                    setYoutubeThumbNailLink(model.YoutubeLinkList);
                }
            }

            return View(model);
        }

        public IActionResult ShowYoutubeVideo(string videoId)
        {
            return View(model: videoId);
        }

        public IActionResult CountryRestrictions(Guid productId)
        {
            var model = new CountryRestrictionsViewModel();

            var product = _productService.GetById(productId);
            if (product != null)
            {
                model.ProductId = product.Id;

                var ip = _clientIP.GetClientIPAddress(HttpContext);

                var location = _clientIP.GetClientLocation(ip);

                if (!string.IsNullOrEmpty(location.countryCode) && location.countryCode != "-")
                {
                    model.Title = location.countryName;
                    model.Iso = location.countryCode;

                    var country = _countryService.GetAll().Where(a => a.Iso.ToLower() == model.Iso.ToLower()).FirstOrDefault();
                    if (country == null)
                        model.IsInValid = true;
                    else
                    {
                        var productCountry = _productCountryService.GetAll().Where(a => a.ProductId == product.Id);
                        if (productCountry.Any())
                        {
                            var activCountry = productCountry.Where(a => a.CountryId == country.Id).FirstOrDefault();
                            if (activCountry != null)
                                model.IsActivates = true;
                        }
                        else
                            model.IsActivates = true;
                    }
                }
                else
                    model.IsInValid = true;
            }

            return View(model);
        }

        public IActionResult CountryActivationCheck(Guid productId, string title, string iso)
        {
            var model = new CountryActivationCheckViewModel();

            var product = _productService.GetById(productId);

            if (product != null)
            {
                checkCurrentCountry(title, iso, model);
                laodCountries(model);

                var productCountry = _productCountryService.GetAll().Where(a => a.ProductId == product.Id);

                if (productCountry.Any())
                    model.CountryActiveList = Mapper.Map<List<Guid>>(productCountry.Select(a => a.CountryId));
                else
                    model.IsActivates = true;
            }

            return View(model);
        }

        public IActionResult CartRelatedGames()
        {
            var models = new List<ProductShowViewModel>();
            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var rand = new Random();
            var products = _productService.GetAll().Where(a => a.Status == Status.Accepted && a.IsDeleted == false && (a.IsPrivate == false || a.IsPublic == true)).OrderByDescending(a => a.CreatedDate);

            var randProducts = products.OrderBy(a => Guid.NewGuid()).Take(6).ToList();

            if (randProducts.Any())
            {
                foreach (var productItem in randProducts)
                {
                    var currentProduct = Mapper.Map<ProductShowViewModel>(productItem);
                    _entityHelper.GetBestOffer(currentProduct, currencyCookieValue);
                    _entityHelper.GetPlatformoIcon(currentProduct);
                    checkIsFavorite(favoriteCookieValue, currentProduct);
                    getProductCoverImage(currentProduct);
                    if (currentProduct.ProductOffers != null)
                    {
                        currentProduct.ProductOffers.Price = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.Price);
                        currentProduct.ProductOffers.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.FinalPrice);
                        currentProduct.ProductOffers.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.DiscountPrice);
                    }
                    models.Add(currentProduct);
                }
            }

            models = models.Take(4).ToList();

            return View(models);
        }

        [HttpPost]
        public IActionResult AddReplyComment(string description, Guid commentId)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var comment = _commentService.GetById(commentId);
                if (comment != null)
                {
                    var productUser = _productUserService.GetAll().Include(p => p.Product).Where(a => a.Id == comment.ProductUserId).FirstOrDefault();
                    if (user.Id == productUser.UserId)
                    {
                        var replyComment = new Comment
                        {
                            Id = Guid.NewGuid(),
                            CreatedDate = DateTime.Now,
                            Date = DateTime.Now,
                            OrderItemId = comment.OrderItemId,
                            Description = description,
                            ParentId = comment.Id,
                            ProductUserId = comment.ProductUserId,
                            CommentTypes = CommentType.Reply,
                            Status = CommentStatus.Accepted,
                            UserId = user.Id
                        };
                        _commentService.Add(replyComment);
                        senReplyCommentNotification(description, comment, productUser);
                        _uow.Save();
                        return Json(new { success = true, message = ProductDetailsPageResource.ReplySuccessMessage });
                    }
                    else
                        return Json(new { success = false, message = ProductDetailsPageResource.ReplyErrorMessage });
                }
                else
                    return Json(new { success = false, message = ProductDetailsPageResource.ReplyErrorMessage });
            }
            else
                return Json(new { success = false, message = ProductDetailsPageResource.ReplyErrorMessage });
        }

        [HttpPost]
        public IActionResult EditReplyComment(string description, Guid commentId)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var comment = _commentService.GetById(commentId);
                if (comment != null)
                {
                    var productUser = _productUserService.GetById(comment.ProductUserId);
                    if (user.Id == productUser.UserId)
                    {
                        comment.Description = description;
                        comment.Date = DateTime.Now;
                        _uow.Save();
                        return Json(new { success = true, message = ProductDetailsPageResource.ReplySuccessMessage });
                    }
                    else
                        return Json(new { success = false, message = ProductDetailsPageResource.ReplyErrorMessage });
                }
                else
                    return Json(new { success = false, message = ProductDetailsPageResource.ReplyErrorMessage });
            }
            else
                return Json(new { success = false, message = ProductDetailsPageResource.ReplyErrorMessage });
        }

        [HttpPost]
        public IActionResult DeleteReplyComment(Guid commentId)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var comment = _commentService.GetById(commentId);
                if (comment != null)
                {
                    var productUser = _productUserService.GetById(comment.ProductUserId);
                    if (user.Id == productUser.UserId)
                    {
                        _commentService.Delete(comment);
                        _uow.Save();
                        return Json(new { success = true, message = ProductDetailsPageResource.DeleteReplySuccessMessage });
                    }
                    else
                        return Json(new { success = false, message = ProductDetailsPageResource.ReplyErrorMessage });
                }
                else
                    return Json(new { success = false, message = ProductDetailsPageResource.ReplyErrorMessage });
            }
            else
                return Json(new { success = false, message = ProductDetailsPageResource.ReplyErrorMessage });
        }
        #endregion

        #region Seller Store
        public IActionResult Store(string userName)
        {
            if (!string.IsNullOrEmpty(userName))
            {
                var user = _userService.GetAll().Where(a => a.UserName == userName && a.UserType == UserType.Seller).FirstOrDefault();

                if (user != null)
                {
                    var model = Mapper.Map<SellerStoreInformationViewModel>(user);
                    getSellerInformation(model);
                    loadUserProfileImage(model);
                    return View(model);
                }
                else
                    return RedirectToAction("Index", "Home");
            }
            else
                return RedirectToAction("Index", "Home");
        }

        public IActionResult GetSellerComments(Guid userId)
        {
            var model = new SellerDetailCommentViewModel();

            var user = _userService.GetById(userId);
            if (user != null)
            {
                model.UserName = user.UserName;
                model.UserId = user.Id;
                model.UserCode = user.Code;
                loadUserProfileImage(model);
                if (CurrentUser.UserId == user.Id)
                    model.IsSeller = true;

                var productUserList = _productUserService.GetAll().Where(a => a.UserId == userId && a.CurrentStatus == Status.Accepted);

                var orderItemList = _orderItemService.GetAll();
                var orderItemListTemp = orderItemList.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, seconde) => first);
                if (orderItemListTemp.Any())
                    model.TotalSale = orderItemListTemp.Count();

                var commentList = _commentService.GetAll().Include(a => a.User).Include(a => a.ProductUser.Product).Where(a => a.CommentTypes != CommentType.Reply);
                var commentListTemp = commentList.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, second) => first);
                if (commentListTemp.Any())
                {
                    model.Comments = Mapper.Map<List<SellerCommentViewModel>>(commentListTemp);
                    foreach (var commentItem in model.Comments)
                    {
                        var replyComment = _commentService.GetAll().Where(a => a.ParentId == commentItem.Id && a.CommentTypes == CommentType.Reply && a.Status == CommentStatus.Accepted).FirstOrDefault();
                        if (replyComment != null)
                            commentItem.ReplyComment = Mapper.Map<SellerCommentViewModel>(replyComment);
                    }

                    int commentCount = commentListTemp.Where(a => a.CommentTypes != CommentType.Reply).Count();
                    model.CommentNegativeCount = commentListTemp.Where(a => a.CommentTypes == CommentType.Dislike).Count();
                    model.CommentPositiveCount = commentListTemp.Where(a => a.CommentTypes == CommentType.Like).Count();

                    if (model.CommentPositiveCount >= model.CommentNegativeCount)
                    {
                        model.CommentPositiveRate = (int)Math.Round((double)(100 * model.CommentPositiveCount) / commentCount);
                    }
                    else
                    {
                        model.CommentPositiveRate = (int)Math.Round((double)(100 * (-model.CommentNegativeCount)) / commentCount);
                    }
                }
            }

            return View(model);
        }

        public IActionResult SellerFilterProduct(Guid userId, int categoryCode, string filterParameters, int pageNumber = 1)
        {
            if (pageNumber.ToString() == "undefined")
            {
                pageNumber = 1;
            }

            var model = new ProductListViewModel();

            var user = _userService.GetById(userId);
            if (user != null)
                model.SellerUserName = user.UserName;
            else
                model.SellerUserName = "product";

            var category = _categoryService.GetAll().Where(a => a.Code == categoryCode).FirstOrDefault();
            if (category != null)
            {
                var categoryId = category.Id;
                model.CategoryTitle = category.EnglishTitle;
                model.CategoryCode = categoryCode;
                model.FilterParameters = filterParameters;
                var categoryListLevel2 = _categoryService.GetAll().Include(a => a.ProductCategories).Where(a => a.ParentId == categoryId).AsEnumerable();
                if (categoryListLevel2.Any())
                {
                    var categoryListLevel3 = _categoryService.GetAll().Include(a => a.ProductCategories).Join(categoryListLevel2, c => c.ParentId, cc => cc.Id, (first, second) => first).AsEnumerable();
                    if (categoryListLevel3.Any())
                        getProductsForHighLevelCategory(model, categoryListLevel3, filterParameters, userId);
                    else
                        getProductsForHighLevelCategory(model, categoryListLevel2, filterParameters, userId);
                }
                else
                    getProductsForLowLevelCategory(model, categoryId, filterParameters, userId);
            }
            else
            {
                model.CategoryTitle = "Categories";
                getAllProduct(model, filterParameters, userId);
            }
            getPaginateResult(pageNumber, model);
            return View(model);
        }

        public IActionResult SellerFilterBox(int categoryCode)
        {
            var model = new ProductFilterViewModel();
            getFilterModelCategory(categoryCode, model);
            setFilterModelCurrency(model);
            getFilterModelPlatforms(model);
            return View(model);
        }

        private void getSellerInformation(SellerStoreInformationViewModel model)
        {
            var productUserList = _productUserService.GetAll().Where(a => a.UserId == model.Id && a.CurrentStatus == Status.Accepted);
            model.NumberOfProduct = productUserList.Count();

            var orderItemList = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid);
            var orderItemListTemp = orderItemList.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, seconde) => first);
            if (orderItemListTemp.Any())
                model.TotalSale = orderItemListTemp.Count();

            var commentList = _commentService.GetAll();
            var commentListTemp = commentList.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, second) => first);
            if (commentListTemp.Any())
            {
                int commentCount = commentListTemp.Where(a => a.CommentTypes != CommentType.Reply).Count();
                model.CommentNegativeCount = commentListTemp.Where(a => a.CommentTypes == CommentType.Dislike).Count();
                model.CommentPositiveCount = commentListTemp.Where(a => a.CommentTypes == CommentType.Like).Count();

                if (model.CommentPositiveCount >= model.CommentNegativeCount)
                {
                    model.CommentPositiveRate = (int)Math.Round((double)(100 * model.CommentPositiveCount) / commentCount);
                }
                else
                {
                    model.CommentPositiveRate = (int)Math.Round((double)(100 * (-model.CommentNegativeCount)) / commentCount);
                }
            }

            var userAdrress = _userAddressService.GetAll().Where(a => a.UserId == model.Id && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (userAdrress != null)
            {
                model.State = userAdrress.State;
                model.City = userAdrress.City;
                model.ZipCode = userAdrress.ZipCode;
                model.Street = userAdrress.Street;
            }

            var userContact = _userContactService.GetAll().Where(a => a.UserId == model.Id).FirstOrDefault();
            if (userContact != null)
            {
                model.CompanyName = userContact.CompanyName;
                model.CompanyPhone = userContact.CompanyPhone;
            }
        }

        private void loadUserProfileImage(SellerStoreInformationViewModel model)
        {
            var userProfileImage = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProfileImage).FirstOrDefault();
            if (userProfileImage != null)
                model.ProfileImage = Mapper.Map<DocumentViewModel>(userProfileImage);
        }

        private void loadUserProfileImage(SellerDetailCommentViewModel model)
        {
            var userProfileImage = _documentService.GetAll().Where(c => c.RelatedId == model.UserId && c.DocumentType == DocumentType.ProfileImage).FirstOrDefault();
            if (userProfileImage != null)
                model.ProfileImage = Mapper.Map<DocumentViewModel>(userProfileImage);
        }
        #endregion

        #region Other Function
        private void getAllProduct(ProductListViewModel model, string filterParameters, Guid? userId = null)
        {
            var isSellerStore = false;
            if (userId != null && userId != Guid.Empty)
                isSellerStore = true;

            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var productUserList = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted);

            var productList = _productService.GetAll().Where(a => a.Status == Status.Accepted && a.IsDeleted == false).AsEnumerable();

            if (isSellerStore)
                productList = productList.Where(a => a.IsPrivate == false || a.UserId == userId);
            else
                productList = productList.Where(c => (c.IsPrivate == false || c.IsPublic == true));

            if (isSellerStore)
            {
                productUserList = productUserList.Where(a => a.UserId == userId);
                productList = productList.Join(productUserList, a => a.Id, b => b.ProductId, (first, second) => first);
            }

            foreach (var productItem in productList)
            {
                var currentProduct = Mapper.Map<ProductShowViewModel>(productItem);
                _entityHelper.GetPlatformoIcon(currentProduct);
                _entityHelper.GetBestOffer(currentProduct, currencyCookieValue, userId);
                checkIsPreOrder(currentProduct);
                checkIsFavorite(favoriteCookieValue, currentProduct);
                getProductCoverImage(currentProduct);
                getProductCategories(currentProduct);
                if (currentProduct.ProductOffers != null)
                {
                    currentProduct.ProductOffers.Price = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.Price);
                    currentProduct.ProductOffers.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.FinalPrice);
                    currentProduct.ProductOffers.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.DiscountPrice);
                }
                model.ProducList.Add(currentProduct);
            }
            if (!string.IsNullOrEmpty(filterParameters))
            {
                getFilterProductValues(model, filterParameters);
            }
        }

        private void getProductsForLowLevelCategory(ProductListViewModel model, Guid categoryId, string filterParameters, Guid? userId = null)
        {
            var isSellerStore = false;
            if (userId != null && userId != Guid.Empty)
                isSellerStore = true;

            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var productUserList = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted);

            var productList = _productCategoryService.GetAll().Include(p => p.Product).Where(c => c.CategoryId == categoryId && c.Product.Status == Status.Accepted && c.Product.IsDeleted == false);

            if (isSellerStore)
                productList = productList.Where(a => a.Product.IsPrivate == false || a.Product.UserId == userId);
            else
                productList = productList.Where(c => (c.Product.IsPrivate == false || c.Product.IsPublic == true));

            if (isSellerStore)
            {
                productUserList = productUserList.Where(a => a.UserId == userId);
                productList = productList.Join(productUserList, a => a.ProductId, b => b.ProductId, (first, second) => first);
            }
            var productListTemp = productList.Select(p => p.Product).AsEnumerable();
            var productListDistinct = productListTemp.GroupBy(g => g.Id).Select(g => g.First()).ToList();
            foreach (var productItem in productListDistinct)
            {
                var currentProduct = Mapper.Map<ProductShowViewModel>(productItem);
                _entityHelper.GetPlatformoIcon(currentProduct);
                _entityHelper.GetBestOffer(currentProduct, currencyCookieValue, userId);
                checkIsPreOrder(currentProduct);
                checkIsFavorite(favoriteCookieValue, currentProduct);
                getProductCoverImage(currentProduct);
                getProductCategories(currentProduct);
                if (currentProduct.ProductOffers != null)
                {
                    currentProduct.ProductOffers.Price = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.Price);
                    currentProduct.ProductOffers.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.FinalPrice);
                    currentProduct.ProductOffers.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.DiscountPrice);
                }
                model.ProducList.Add(currentProduct);
            }
            if (!string.IsNullOrEmpty(filterParameters))
            {
                getFilterProductValues(model, filterParameters);
            }
        }

        private void getProductsForHighLevelCategory(ProductListViewModel model, IEnumerable<Category> categoryList, string filterParameters, Guid? userId = null)
        {
            var isSellerStore = false;
            if (userId != null && userId != Guid.Empty)
                isSellerStore = true;

            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var productUserList = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted);

            var productList = _productCategoryService.GetAll().Include(p => p.Product).Where(c => c.Product.Status == Status.Accepted && c.Product.IsDeleted == false);
            if (isSellerStore)
                productList = productList.Where(a => a.Product.IsPrivate == false || a.Product.UserId == userId);
            else
                productList = productList.Where(c => (c.Product.IsPrivate == false || c.Product.IsPublic == true));

            if (isSellerStore)
            {
                productUserList = productUserList.Where(a => a.UserId == userId);
                productList = productList.Join(productUserList, a => a.ProductId, b => b.ProductId, (first, second) => first);
            }

            var productListTemp = productList.Join(categoryList, p => p.CategoryId, pc => pc.Id, (first, second) => first).Select(p => p.Product).AsEnumerable();
            var productListDistinct = productListTemp.GroupBy(g => g.Id).Select(g => g.First()).ToList();
            foreach (var productItem in productListDistinct)
            {
                var currentProduct = Mapper.Map<ProductShowViewModel>(productItem);
                _entityHelper.GetPlatformoIcon(currentProduct);
                _entityHelper.GetBestOffer(currentProduct, currencyCookieValue, userId);
                checkIsPreOrder(currentProduct);
                checkIsFavorite(favoriteCookieValue, currentProduct);
                getProductCoverImage(currentProduct);
                getProductCategories(currentProduct);
                if (currentProduct.ProductOffers != null)
                {
                    currentProduct.ProductOffers.Price = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.Price);
                    currentProduct.ProductOffers.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.FinalPrice);
                    currentProduct.ProductOffers.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.DiscountPrice);
                }
                model.ProducList.Add(currentProduct);
            }
            if (!string.IsNullOrEmpty(filterParameters))
            {
                getFilterProductValues(model, filterParameters);
            }
        }

        private static void checkIsPreOrder(ProductShowViewModel currentProduct)
        {
            if (currentProduct.IsPreorder && currentProduct.ReleaseDate < DateTime.Now)
            {
                currentProduct.IsPreorder = false;
            }
        }

        private void getProductCategories(ProductShowViewModel currentProduct)
        {
            var category = _entityHelper.GetProductCategories(currentProduct.Id);
            if (category.Any())
            {
                currentProduct.CategoryTitle = _entityHelper.GetAllCategoryTitle(category);
            }
        }

        private void getProductCategories(ProductDetailViewModel currentProduct)
        {
            var category = _entityHelper.GetProductCategories(currentProduct.Id);
            if (category.Any())
            {
                currentProduct.CategoryTitle = _entityHelper.GetAllCategoryTitle(category);
                foreach (var item in category)
                    currentProduct.CategoryEnglishTitle.Add(item.EnglishTitle);
            }
        }

        private void getProductDocuments(ProductDetailViewModel model)
        {
            var documentList = _documentService.GetAll().Where(a => a.RelatedId == model.Id && a.DocumentType == DocumentType.ProductGalleryImage).AsEnumerable();
            if (documentList.Any())
            {
                model.GalleryDocumentList = Mapper.Map<List<DocumentViewModel>>(documentList);
            }
        }

        private void getProductCoverImage(ProductDetailViewModel currentProduct)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentProduct.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentProduct.DefaultDocument = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private void getProductCoverImage(ProductShowViewModel currentProduct)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentProduct.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentProduct.Document = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private void getProductTags(ProductDetailViewModel model)
        {
            var tags = _tagService.GetAll();
            var productTags = _productTagService.GetAll().Where(a => a.ProductId == model.Id).AsEnumerable();
            if (productTags.Any())
            {
                tags = tags.Join(productTags, t => t.Id, c => c.TagId, (first, second) => first);
                model.LanguagesTagEnglishTitle.AddRange(Mapper.Map<List<string>>(tags.Where(t => t.TagType == TagType.Language).Select(t => t.EnglishTitle)));
                model.PlatformTitle = tags.Where(a => a.TagType == TagType.Platform).FirstOrDefault().EnglishTitle;

                var productTagAvailableOn = tags.Where(a => a.TagType == TagType.AvailableOn);
                model.AvailableOnTagList = Mapper.Map<List<AvailableOnTagViewModel>>(productTagAvailableOn);

                foreach (var availableOnItem in model.AvailableOnTagList)
                {
                    var availableOnIcon = _documentService.GetAll().Where(a => a.RelatedId == availableOnItem.Id && a.DocumentType == DocumentType.Icon).FirstOrDefault();
                    if (availableOnIcon != null)
                        availableOnItem.Icon = Mapper.Map<DocumentViewModel>(availableOnIcon);
                }
            }
        }

        private void getOffersCommentInformation(ProductOffersViewModel productOffersItem)
        {
            var commentList = _commentService.GetAll().Where(a => a.ProductUserId == productOffersItem.Id && a.Status == CommentStatus.Accepted && a.CommentTypes != CommentType.Reply);
            if (commentList.Any())
            {
                productOffersItem.CommentPositiveCount = commentList.Where(a => a.CommentTypes == CommentType.Like && a.Status == CommentStatus.Accepted).Count();
                productOffersItem.CommentNegativeCount = commentList.Where(a => a.CommentTypes == CommentType.Dislike && a.Status == CommentStatus.Accepted).Count();

                if (productOffersItem.CommentPositiveCount >= productOffersItem.CommentNegativeCount)
                    productOffersItem.CommentPositiveRate = (int)Math.Round((double)(100 * productOffersItem.CommentPositiveCount) / commentList.Count());
                else
                {
                    productOffersItem.CommentPositiveRate = (int)Math.Round((double)(100 * (-productOffersItem.CommentNegativeCount)) / commentList.Count());
                }
            }
        }

        private void getOfferAllComments(ProductOffersViewModel model)
        {
            var productUserComments = _commentService.GetAll().Include(a => a.User).Where(a => a.ProductUserId == model.Id && a.Status == CommentStatus.Accepted && a.CommentTypes != CommentType.Reply).AsEnumerable();
            if (productUserComments.Any())
            {
                model.Comments = Mapper.Map<List<CommentViewModel>>(productUserComments);

                foreach (var commentItem in model.Comments)
                {
                    var replyComment = _commentService.GetAll().Where(a => a.ProductUserId == model.Id && a.ParentId == commentItem.Id && a.CommentTypes == CommentType.Reply && a.Status == CommentStatus.Accepted).FirstOrDefault();
                    if (replyComment != null)
                    {
                        commentItem.ReplyComment = Mapper.Map<CommentViewModel>(replyComment);
                    }
                }
            }
        }

        private void setCommentInformation(ProductOffersViewModel model)
        {
            if (model.Comments.Count() > 0)
            {
                model.CommentNegativeCount = model.Comments.Where(a => a.CommentTypes == CommentType.Dislike).Count();
                model.CommentPositiveCount = model.Comments.Where(a => a.CommentTypes == CommentType.Like).Count();
                if (model.CommentPositiveCount >= model.CommentNegativeCount)
                {
                    model.CommentPositiveRate = (int)Math.Round((double)(100 * model.CommentPositiveCount) / model.Comments.Count());
                }
                else
                {
                    model.CommentPositiveRate = (int)Math.Round((double)(100 * (-model.CommentNegativeCount)) / model.Comments.Count());
                }
            }
        }

        private void getFilterModelCategory(int categoryCode, ProductFilterViewModel model)
        {
            var category = _categoryService.GetAll().Where(a => a.Code == categoryCode).FirstOrDefault();
            if (category != null)
            {
                var currentCategoryParent = _categoryService.GetById(category.ParentId);
                if (currentCategoryParent != null)
                {
                    model.CurrentCategoryParentCode = currentCategoryParent.Code;
                    model.CurrentCategoryParentTitle = currentCategoryParent.EnglishTitle;
                }
                else
                {
                    model.CurrentCategoryParentCode = 0;
                    model.CurrentCategoryParentTitle = "all categories";
                }
                var categoryList = _categoryService.GetAll().Where(a => a.ParentId == category.Id).AsEnumerable();
                if (categoryList.Any())
                {
                    model.SubCategory = Mapper.Map<List<CategoryViewModel>>(categoryList);
                }
                else
                {
                    if (currentCategoryParent != null)
                    {
                        var previousCategoryList = _categoryService.GetAll().Where(a => a.ParentId == currentCategoryParent.Id).AsEnumerable();
                        if (previousCategoryList.Any())
                        {
                            model.SubCategory = Mapper.Map<List<CategoryViewModel>>(previousCategoryList);
                        }
                    }
                }
                model.CurrentCategoryCode = category.Code;
                string title = Regex.Replace(category.EnglishTitle, @"[^\w\d]", "-");
                model.CurrentCategoryTitle = title;
            }
            else
            {
                var allCategories = _categoryService.GetAll().Where(a => a.ParentId == null || a.ParentId == Guid.Empty).AsEnumerable();
                model.SubCategory = Mapper.Map<List<CategoryViewModel>>(allCategories);
                model.CurrentCategoryCode = 0;
                model.CurrentCategoryTitle = "all-categories";
                model.CurrentCategoryParentCode = -1;
                model.CurrentCategoryParentTitle = string.Empty;
            }
        }

        private void setFilterModelCurrency(ProductFilterViewModel model)
        {
            string currencyCookieValue = Request.Cookies[Encrypt("currency")];
            model.Currency = Decrypt(currencyCookieValue, false);
        }

        private void getFilterModelPlatforms(ProductFilterViewModel model)
        {
            var tags = _tagService.GetAll().Where(a => a.TagType == TagType.Platform).AsEnumerable();
            if (tags.Any())
            {
                model.Platforms = Mapper.Map<List<TagViewModel>>(tags);
            }
        }

        private void getFilterProductValues(ProductListViewModel model, string filterParameters)
        {
            var filterModel = JsonConvert.DeserializeObject<ProductFilterViewModel>(filterParameters);
            if (filterModel != null)
            {
                if (filterModel.PlatformIds != null)
                {
                    if (filterModel.PlatformIds.Count() > 0)
                    {
                        var allProductTag = _productTagService.GetAll();
                        var productTag = filterModel.PlatformIds.Join(allProductTag, a => a, b => b.TagId, (first, second) => second);
                        model.ProducList = model.ProducList.Join(productTag, a => a.Id, b => b.ProductId, (first, second) => first).ToList();
                    }
                }
                if (!string.IsNullOrEmpty(filterModel.Keyword))
                {
                    model.ProducList = model.ProducList.Where(a => a.EnglishTitle.ToLower().Contains(filterModel.Keyword.ToLower())).ToList();
                }
                if (filterModel.FromPrice != null)
                {
                    model.ProducList = model.ProducList.Where(a => a.ProductOffers != null && a.ProductOffers.FinalPrice >= filterModel.FromPrice).ToList();
                }
                if (filterModel.ToPrice != null)
                {
                    model.ProducList = model.ProducList.Where(a => a.ProductOffers != null && a.ProductOffers.FinalPrice <= filterModel.ToPrice).ToList();
                }
                if (filterModel.SortBy == ProductSortBy.BestMatch)
                {
                    model.ProducList = model.ProducList.OrderByDescending(a => a.CreatedDate).ToList();
                }
                else if (filterModel.SortBy == ProductSortBy.LatestRelease)
                {
                    model.ProducList = model.ProducList.OrderByDescending(a => a.CreatedDate).ToList();
                }
                else if (filterModel.SortBy == ProductSortBy.LowestPrice)
                {
                    var noOfferProductList = Mapper.Map<List<ProductShowViewModel>>(model.ProducList.Where(a => a.ProductOffers == null));
                    model.ProducList = model.ProducList.Where(a => a.ProductOffers != null).OrderBy(a => a.ProductOffers.FinalPrice).ToList();
                    model.ProducList.AddRange(noOfferProductList);
                }
                else if (filterModel.SortBy == ProductSortBy.HighestPrice)
                {
                    var noOfferProductList = Mapper.Map<List<ProductShowViewModel>>(model.ProducList.Where(a => a.ProductOffers == null));
                    model.ProducList = model.ProducList.Where(a => a.ProductOffers != null).OrderByDescending(a => a.ProductOffers.FinalPrice).ToList();
                    model.ProducList.AddRange(noOfferProductList);
                }
                else if (filterModel.SortBy == ProductSortBy.PreOrders)
                {
                    model.ProducList = model.ProducList.Where(a => a.IsPreorder == true && a.ReleaseDate > DateTime.Now).ToList();
                }
            }
        }

        private void getPaginateResult(int pageNumber, ProductListViewModel model)
        {
            model.PaginateViewModel.PageSize = FilterProductCountPerPage;
            model.PaginateViewModel.Count = model.ProducList.Count();
            model.PaginateViewModel.CurrentPage = pageNumber;
            model.PaginateViewModel.TotalPages = (int)Math.Ceiling(decimal.Divide(model.PaginateViewModel.Count, FilterProductCountPerPage));
            model.PaginateViewModel.ShowPrevious = model.PaginateViewModel.CurrentPage > 1;
            model.PaginateViewModel.ShowNext = model.PaginateViewModel.CurrentPage < model.PaginateViewModel.TotalPages;
            model.ProducList = model.ProducList.Skip((model.PaginateViewModel.CurrentPage - 1) * FilterProductCountPerPage).Take(FilterProductCountPerPage).ToList();
        }

        private void checkIsFavorite(string favoriteCookieValue, ProductShowViewModel currentProduct)
        {
            bool isFavorite = _entityHelper.IsFavorite(favoriteCookieValue, currentProduct.Code.ToString());
            if (isFavorite)
                currentProduct.IsFavorite = true;
        }

        private void senReplyCommentNotification(string description, Comment comment, ProductUser productUser)
        {
            Guid reciverId = comment.UserId;
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = reciverId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.ReplyComment, productUser.Product.EnglishTitle),
                Message = description,
                NotificationType = NotificationType.Typical,
                EntityType = EntityType.CommentList,
                RelatedId = comment.Id,
            };
            _notificationsService.SendNotification(model);
        }

        public void getSellerRefunds(ProductOffersViewModel model)
        {
            model.NumberofRefunds = _orderItemService.GetAll().Where(a => a.ProductUserId == model.Id && a.OrderStatus == OrderStatus.Refunded).Count();
        }

        private void loadUserProfileImage(ProductOffersViewModel model)
        {
            var userProfileImage = _documentService.GetAll().Where(c => c.RelatedId == model.UserId && c.DocumentType == DocumentType.ProfileImage).FirstOrDefault();
            if (userProfileImage != null)
                model.ProfileImage = Mapper.Map<DocumentViewModel>(userProfileImage);
        }

        private bool checkIsFavorite(string favoriteCookieValue, int code)
        {
            bool isFavorite = _entityHelper.IsFavorite(favoriteCookieValue, code.ToString());

            return isFavorite;
        }

        private void loadBestOfferUserProfileImage(FirstOfferViewModel model)
        {
            var userProfileImage = _documentService.GetAll().Where(c => c.RelatedId == model.ProductOffer.UserId && c.DocumentType == DocumentType.ProfileImage).FirstOrDefault();
            if (userProfileImage != null)
                model.ProductOffer.ProfileImage = Mapper.Map<DocumentViewModel>(userProfileImage);
        }

        private void setYoutubeThumbNailLink(List<YoutubeLinkList> youtubeLinks)
        {
            foreach (var item in youtubeLinks)
            {
                var videoId = getYouTubeVideoIdFromUrl(item.Link);
                var thumbNailLink = String.Format("https://img.youtube.com/vi/{0}/hqdefault.jpg", videoId);
                item.ThumbNailLink = thumbNailLink;
                item.LinkId = videoId;
            }
        }

        private string getYouTubeVideoIdFromUrl(string url)
        {
            Uri uri = null;

            if (!Uri.TryCreate(url, UriKind.Absolute, out uri))
            {
                try
                {
                    uri = new UriBuilder("http", url).Uri;
                }
                catch
                {
                    return "";
                }
            }

            string host = uri.Host;
            string[] youTubeHosts = { "www.youtube.com", "youtube.com", "youtu.be", "www.youtu.be" };
            if (!youTubeHosts.Contains(host))
                return "";

            var query = HttpUtility.ParseQueryString(uri.Query);

            if (query.AllKeys.Contains("v"))
            {
                return Regex.Match(query["v"], @"^[a-zA-Z0-9_-]{11}$").Value;
            }
            else if (query.AllKeys.Contains("u"))
            {
                return Regex.Match(query["u"], @"/watch\?v=([a-zA-Z0-9_-]{11})").Groups[1].Value;
            }
            else
            {
                var last = uri.Segments.Last().Replace("/", "");
                if (Regex.IsMatch(last, @"^v=[a-zA-Z0-9_-]{11}$"))
                    return last.Replace("v=", "");

                string[] segments = uri.Segments;
                if (segments.Length > 2 && segments[segments.Length - 2] != "v/" && segments[segments.Length - 2] != "watch/")
                    return "";

                return Regex.Match(last, @"^[a-zA-Z0-9_-]{11}$").Value;
            }
        }

        private void checkCurrentCountry(string title, string iso, CountryActivationCheckViewModel model)
        {
            if (!string.IsNullOrEmpty(iso) && iso != "-")
            {
                model.Iso = iso;
                model.Title = title;

                var country = _countryService.GetAll().Where(a => a.Iso.ToLower() == model.Iso.ToLower()).FirstOrDefault();
                if (country == null)
                    model.IsInValid = true;
                else
                    model.CurrentCountryId = country.Id;
            }
            else
                model.IsInValid = true;
        }

        private void laodCountries(CountryActivationCheckViewModel model)
        {
            var countries = _countryService.GetAll().OrderBy(a => a.Title).AsEnumerable();
            model.CountryList = countries.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }
        #endregion
    }
}
