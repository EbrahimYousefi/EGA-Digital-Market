using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Helper.CategoryHelper;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.SecurityHelper;
using DGS.UI.Helper.SiteMap;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Commudity;
using DGS.UI.ViewModels.Sale;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DGS.UI.Helper.EntityHelper
{
    public class EntityHelper : IEntityHelper
    {
        private ICurrencyExchangeService _currencyExchangeService;
        private IDocumentService _documentService;
        private IProductCategoryService _productCategoryService;
        private IUserService _userService;
        private IProductUserService _productUserService;
        private IPriceDiscountService _priceDiscountService;
        private IProductTagService _productTagService;
        private IProductKeyService _productKeyService;
        private IProductUserBlackListService _productUserBlackListService;
        private IOrderItemService _orderItemService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private IPaymentService _paymentService;
        private IOrderService _orderService;
        private IProfitRangeService _profitRangeService;
        private ICouponOrderItemService _couponOrderItemService;
        private ICouponItemService _couponItemService;
        private ICouponService _couponService;
        private IRolesService _rolesService;
        private IPermissionService _permissionService;
        private IRoleSectionsService _roleSectionsService;
        private IDocumentHelper _documentHelper;
        private ISiteMapHelper _siteMapHelper;
        private ICategoryHelper _categoryHelper;
        private ICompanyService _companyService;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        private IUrlHelper _urlHelper;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private IUserAddressService _userAddressService;
        private IProductService _productService;

        public EntityHelper(
            ICurrencyExchangeService currencyExchangeService,
            IDocumentService documentService,
            IProductCategoryService productCategoryService,
            IUserService userService,
            IProductUserService productUserService,
            IPriceDiscountService priceDiscountService,
            IProductTagService productTagService,
            IProductKeyService productKeyService,
            IProductUserBlackListService productUserBlackListService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IPaymentService paymentService,
            IOrderService orderService,
            IProfitRangeService profitRangeService,
            ICouponOrderItemService couponOrderItemService,
            ICouponItemService couponItemService,
            ICouponService couponService,
            IOrderItemService orderItemService,
            IRolesService rolesService,
            IPermissionService permissionService,
            IRoleSectionsService roleSectionsService,
            IDocumentHelper documentHelper,
            ISiteMapHelper siteMapHelper,
            ICategoryHelper categoryHelper,
            ICompanyService companyService,
            IOptions<AppSettings> settings,
            IUrlHelper urlHelper,
            IViewRenderServices viewRenderServices,
            IEmailSender emailSender,
            IUserAddressService userAddressService,
            IProductService productService,
            IWebHostEnvironment environment)
        {
            _currencyExchangeService = currencyExchangeService;
            _documentService = documentService;
            _productCategoryService = productCategoryService;
            _userService = userService;
            _productUserService = productUserService;
            _priceDiscountService = priceDiscountService;
            _productTagService = productTagService;
            _productKeyService = productKeyService;
            _productUserBlackListService = productUserBlackListService;
            _orderItemService = orderItemService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _paymentService = paymentService;
            _orderService = orderService;
            _profitRangeService = profitRangeService;
            _couponOrderItemService = couponOrderItemService;
            _couponItemService = couponItemService;
            _couponService = couponService;
            _rolesService = rolesService;
            _permissionService = permissionService;
            _roleSectionsService = roleSectionsService;
            _documentHelper = documentHelper;
            _siteMapHelper = siteMapHelper;
            _categoryHelper = categoryHelper;
            _companyService = companyService;
            _settings = settings;
            _environment = environment;
            _urlHelper = urlHelper;
            _viewRenderServices = viewRenderServices;
            _emailSender = emailSender;
            _userAddressService = userAddressService;
            _productService = productService;
        }

        #region Currency
        public SaleCurrencyExchangeViewModel CurrencyExchange(Currency from, Currency to)
        {

            if (from == Currency.USD || to == Currency.USD)
            {
                var currencyExchange = _currencyExchangeService.GetAll().Where(a => a.FromCurrency == from && a.ToCurrency == to).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                if (currencyExchange != null)
                {
                    var model = Mapper.Map<SaleCurrencyExchangeViewModel>(currencyExchange);
                    return model;
                }
                else
                {
                    var reverseCurrencyExchange = _currencyExchangeService.GetAll().Where(a => a.FromCurrency == to && a.ToCurrency == from).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                    if (reverseCurrencyExchange != null)
                    {
                        float reverseRate = reverseCurrencyExchange.AmountFrom / reverseCurrencyExchange.AmountTo;
                        var model = new SaleCurrencyExchangeViewModel
                        {
                            FromCurrency = from,
                            ToCurrency = to,
                            Rate = reverseRate
                        };
                        return model;
                    }
                }
            }
            else
            {
                var currencyExchangeFrom = _currencyExchangeService.GetAll().Where(a => a.FromCurrency == Currency.USD && a.ToCurrency == from).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                var currencyExchangeTo = _currencyExchangeService.GetAll().Where(a => a.FromCurrency == Currency.USD && a.ToCurrency == to).OrderByDescending(a => a.CreatedDate).FirstOrDefault();

                if (currencyExchangeFrom != null && currencyExchangeTo != null)
                {
                    var newRate = currencyExchangeTo.Rate / currencyExchangeFrom.Rate;
                    var model = new SaleCurrencyExchangeViewModel
                    {
                        FromCurrency = from,
                        ToCurrency = to,
                        Rate = newRate
                    };

                    return model;
                }
            }

            return null;
        }

        public Currency GetCurrencyByString(string currency)
        {
            if (currency == Currency.USD.ToString())
                return Currency.USD;
            else if (currency == Currency.EUR.ToString())
                return Currency.EUR;
            else if (currency == Currency.IQD.ToString())
                return Currency.IQD;
            else if (currency == Currency.RUB.ToString())
                return Currency.RUB;
            else if (currency == Currency.GBP.ToString())
                return Currency.GBP;
            else if (currency == Currency.INR.ToString())
                return Currency.INR;
            else if (currency == Currency.TL.ToString())
                return Currency.TL;
            else if (currency == Currency.AED.ToString())
                return Currency.AED;
            else if (currency == Currency.SAR.ToString())
                return Currency.SAR;
            else if (currency == Currency.KWD.ToString())
                return Currency.KWD;
            else return Currency.USD;
        }
        #endregion

        #region Cookies
        public string GetCookiesValue(HttpContext context, string cookieName)
        {
            string cookieValues = "";
            cookieName = CryptographyHelper.Encrypt(cookieName);
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                cookieValues = context.Request.Cookies[cookieName].ToString();
                cookieValues = CryptographyHelper.Decrypt(cookieValues);
            }
            return cookieValues;
        }

        public bool IsFavorite(string favoriteCookieValue, string productCode)
        {
            if (!string.IsNullOrEmpty(favoriteCookieValue) && favoriteCookieValue.Contains(productCode))
                return true;
            else
                return false;
        }
        #endregion

        #region Product
        public Document GetProductDocument(Guid relatedId, DocumentType documentType)
        {
            var document = _documentService.GetAll().Where(a => a.RelatedId == relatedId && a.DocumentType == documentType).FirstOrDefault();
            return document;
        }

        public void GetPlatformoIcon(ProductShowViewModel currentProduct)
        {
            var productTagPlatform = _productTagService.GetAll().Where(a => a.ProductId == currentProduct.Id && a.Tag.TagType == TagType.Platform).Select(t => t.Tag).FirstOrDefault();
            if (productTagPlatform != null)
            {
                var platformIcon = GetProductDocument(productTagPlatform.Id, DocumentType.Icon);
                if (platformIcon != null)
                {
                    currentProduct.PlatformIcon = Mapper.Map<DocumentViewModel>(platformIcon);
                    currentProduct.PlatformIconCode = productTagPlatform.Code;
                    currentProduct.PlatformIconName = platformIcon.FileName;
                }
            }
        }

        public void GetPlatformoIcon(ProductDetailViewModel currentProduct)
        {
            var productTagPlatform = _productTagService.GetAll().Where(a => a.ProductId == currentProduct.Id && a.Tag.TagType == TagType.Platform).Select(t => t.Tag).FirstOrDefault();
            if (productTagPlatform != null)
            {
                var platformIcon = GetProductDocument(productTagPlatform.Id, DocumentType.Icon);
                currentProduct.PlatformIcon = Mapper.Map<DocumentViewModel>(platformIcon);
                currentProduct.PlatformIconCode = productTagPlatform.Code;
            }
        }

        public IEnumerable<Category> GetProductCategories(Guid productId)
        {
            var category = _productCategoryService.GetAll().Where(a => a.ProductId == productId).Select(a => a.Category).AsEnumerable();
            return category;
        }

        public string GetAllCategoryTitle(IEnumerable<Category> categories)
        {
            string titles = "";
            int counter = 1;
            foreach (var categoryitem in categories)
            {
                if (counter == categories.Count())
                {
                    titles += categories.Last().EnglishTitle;
                    break;
                }
                titles += categoryitem.EnglishTitle + ", ";
                counter++;
            }
            return titles;
        }

        public void GetBestOffer(ProductShowViewModel currentProduct, string currencyCookieValue, Guid? userId = null)
        {
            var productUser = GetProductUserList(currentProduct.Id, userId);
            if (productUser.Any())
            {
                foreach (var productOffersItem in productUser)
                    SetOffersPriceDiscount(productOffersItem, currencyCookieValue);

                var bestProductUser = productUser.OrderBy(a => a.FinalPrice).FirstOrDefault();
                currentProduct.ProductOffers = Mapper.Map<ProductOffersViewModel>(bestProductUser);
                currentProduct.ProductOffers.UserName = GetUserName(currentProduct.ProductOffers.UserId);
            }
        }

        public void GetBestOffer(FirstOfferViewModel currentProduct, string currencyCookieValue)
        {
            var productUser = GetProductUserList(currentProduct.ProductId);
            if (productUser.Any())
            {
                foreach (var productOffersItem in productUser)
                    SetOffersPriceDiscount(productOffersItem, currencyCookieValue);

                var bestProductUser = productUser.OrderBy(a => a.FinalPrice).FirstOrDefault();
                currentProduct.ProductOffer = Mapper.Map<ProductOffersViewModel>(bestProductUser);
                currentProduct.ProductOffer.UserName = GetUserName(currentProduct.ProductOffer.UserId);
            }
        }

        public IEnumerable<ProductOffersViewModel> GetProductUserList(Guid productId, Guid? userId = null)
        {
            var model = new List<ProductOffersViewModel>();
            var productUser = _productUserService.GetAll().Where(a => a.ProductId == productId && a.Stock > 0 && a.CurrentStatus == Status.Accepted);
            if (userId != null && userId != Guid.Empty)
                productUser = productUser.Where(a => a.UserId == userId);

            productUser = productUser.OrderBy(a => a.Price);

            if (productUser.Any())
            {
                foreach (var item in productUser)
                {
                    var keyCount = GetCurrntProductUserStock(item.Id);

                    if (keyCount == -1)
                    {
                        var currnetProductOffer = Mapper.Map<ProductOffersViewModel>(item);
                        model.Add(currnetProductOffer);
                    }
                    else if (keyCount != -1 && keyCount > 0)
                    {
                        var currnetProductOffer = Mapper.Map<ProductOffersViewModel>(item);
                        currnetProductOffer.Stock = keyCount;
                        model.Add(currnetProductOffer);
                    }
                }

                //return Mapper.Map<IEnumerable<ProductOffersViewModel>>(productUser);
            }

            return model;
        }

        public void SetOffersPriceDiscount(ProductOffersViewModel productOffersItem, string currencyCookieValue)
        {
            if (!string.IsNullOrEmpty(currencyCookieValue))
            {
                if (productOffersItem.Currency.ToString() != currencyCookieValue)
                {
                    var currentCurrency = GetCurrencyByString(currencyCookieValue);
                    var currencyExchange = CurrencyExchange(productOffersItem.Currency, currentCurrency);
                    if (currencyExchange != null)
                    {
                        productOffersItem.Currency = currencyExchange.ToCurrency;
                        productOffersItem.Price = productOffersItem.Price * currencyExchange.Rate;
                    }
                    productOffersItem.Price = ConvertFloatValueToTwoDigit(productOffersItem.Price);
                }
            }
            var priceDiscount = _priceDiscountService.GetAll().Where(a => a.ProductUserId == productOffersItem.Id && (a.ToDate > DateTime.Now || a.ToDate == null)).OrderByDescending(a => a.FromDate).FirstOrDefault();
            if (priceDiscount != null)
            {
                productOffersItem.PriceDiscountRate = ConvertFloatValueToTwoDigit(priceDiscount.Rate);
                productOffersItem.DiscountPrice = productOffersItem.Price - (productOffersItem.Price * priceDiscount.Rate) / 100;
                productOffersItem.DiscountPrice = ConvertFloatValueToTwoDigit(productOffersItem.DiscountPrice);
            }

            if (productOffersItem.DiscountPrice != 0)
                productOffersItem.FinalPrice = productOffersItem.DiscountPrice;
            else
                productOffersItem.FinalPrice = productOffersItem.Price;

            productOffersItem.FinalPrice = ConvertFloatValueToTwoDigit(productOffersItem.FinalPrice);
        }

        public int GetSaleCount(Guid productUserId) => _orderItemService.GetAll().Where(a => a.ProductUserId == productUserId && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson)).Count();

        public string GetUserName(Guid userId) => _userService.GetById(userId).UserName;

        public float ConvertFloatValueToTwoDigit(float value)
        {
            string rate = value.ToString("0.00");
            value = float.Parse(rate);
            return value;
        }

        public void CheckInPersonPayment(ProductDetailCartViewModel productItem)
        {
            var couponItem = _couponItemService.GetAll().Include(a => a.Coupon).Where(a => a.ProductUserId == productItem.Id && a.Coupon.CouponType == CouponType.InPersonPayment).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
            if (couponItem != null)
            {
                productItem.IsInPersonPayment = true;
                productItem.CouponCode = couponItem.Coupon.CouponCode;
            }
        }

        public List<FinalOrederViewModel> GetAllOrders()
        {
            var productUserPriceList = _productUserPriceHistoryService.GetAll();
            var orderItemList = _orderItemService.GetAll().Include(a => a.PriceDiscount).Where(a => a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson);

            var orderItemListTemp = orderItemList.Join(productUserPriceList, a => a.ProductUserPriceHistoryId, a => a.Id, (first, second) => new
            {
                OrderItemId = first.Id,
                OrderItemCreatedDate = first.CreatedDate,
                OrderItemQuantity = first.Quantity,
                OrderItemPriceDiscountId = first.PriceDiscountId,
                ProductUserId = first.ProductUserId,
                OrderId = first.OrderId,
                OrderItemNo = first.OrderItemNo,
                PriceDiscountRate = first.PriceDiscount.Rate,
                ProductUserPrice = second.Price,
                ProductUserPriceCurrency = second.Currency
            });

            var paymentList = _paymentService.GetAll();
            var orderList = _orderService.GetAll().Include(a => a.User);

            var orderListTemp = orderList.Join(paymentList, a => a.Id, b => b.OrderId, (first, second) => new
            {
                OrderId = first.Id,
                OrderUserId = first.UserId,
                CustomerEmail = first.User.Email,
                PaymentCurrency = second.Currency,
                PaymentType = second.PaymentType,
                PaymentStatus = second.PaymentStatus
            });

            var orderItemOrderTemp = orderItemListTemp.Join(orderListTemp, a => a.OrderId, b => b.OrderId, (first, second) => new
            {
                OrderItemId = first.OrderItemId,
                OrderItemNo = first.OrderItemNo,
                OrderItemCreatedDate = first.OrderItemCreatedDate,
                OrderItemQuantity = first.OrderItemQuantity,
                OrderItemPriceDiscountId = first.OrderItemPriceDiscountId,
                ProductUserId = first.ProductUserId,
                ProductUserPrice = first.ProductUserPrice,
                ProductUserPriceCurrency = first.ProductUserPriceCurrency,
                PriceDiscountRate = first.PriceDiscountRate,
                PaymentCurrency = second.PaymentCurrency,
                PaymentType = second.PaymentType,
                PaymentStatus = second.PaymentType,
                OrderUserId = second.OrderUserId,
                CustomerEmail = second.CustomerEmail,
            });

            //var priceDiscountList = _priceDiscountService.GetAll();

            //var orderItemPriceDiscountListTemp = orderItemOrderTemp.Join(priceDiscountList, a => a.OrderItemPriceDiscountId, b => b.Id, (first, second) => new
            //{
            //    OrderItemId = first.OrderItemId,
            //    OrderItemNo = first.OrderItemNo,
            //    OrderItemCreatedDate = first.OrderItemCreatedDate,
            //    OrderItemQuantity = first.OrderItemQuantity,
            //    OrderItemPriceDiscountId = first.OrderItemPriceDiscountId,
            //    ProductUserId = first.ProductUserId,
            //    ProductUserPrice = first.ProductUserPrice,
            //    ProductUserPriceCurrency = first.ProductUserPriceCurrency,
            //    PaymentCurrency = first.PaymentCurrency,
            //    PaymentType = first.PaymentType,
            //    PaymentStatus = first.PaymentType,
            //    OrderUserId = first.OrderUserId,
            //    CustomerEmail = first.CustomerEmail,
            //    PriceDiscountRate = second.Rate,
            //});

            var profitRange = _profitRangeService.GetAll();
            var productUserList = _productUserService.GetAll();

            var profitRangeTemp = profitRange.Join(productUserList, a => a.Id, b => b.ProfitRangeId, (first, second) => new
            {
                ProductUserId = second.Id,
                ProfitRangeRate = first.Rate,
                ProfitRangeCurrency = first.Currency,
                ProfitRangeIsPercentage = first.IsPercentage,
                ProfitRangeIsSum = first.IsSum
            });

            var orderItemProfitRangeListTemp = orderItemOrderTemp.Join(profitRangeTemp, a => a.ProductUserId, b => b.ProductUserId, (first, second) => new
            {
                OrderItemId = first.OrderItemId,
                OrderItemNo = first.OrderItemNo,
                OrderItemCreatedDate = first.OrderItemCreatedDate,
                OrderItemQuantity = first.OrderItemQuantity,
                OrderItemPriceDiscountId = first.OrderItemPriceDiscountId,
                ProductUserId = first.ProductUserId,
                ProductUserPrice = first.ProductUserPrice,
                ProductUserPriceCurrency = first.ProductUserPriceCurrency,
                PaymentCurrency = first.PaymentCurrency,
                PaymentType = first.PaymentType,
                PaymentStatus = first.PaymentType,
                PriceDiscountRate = first.PriceDiscountRate,
                OrderUserId = first.OrderUserId,
                CustomerEmail = first.CustomerEmail,
                ProfitRangeRate = second.ProfitRangeRate,
                ProfitRangeCurrency = second.ProfitRangeCurrency,
                ProfitRangeIsPercentage = second.ProfitRangeIsPercentage,
                ProfitRangeIsSum = second.ProfitRangeIsSum
            });

            var couponList = _couponService.GetAll();
            var couponItemList = _couponItemService.GetAll();

            var couponListTemp = couponList.Join(couponItemList, a => a.Id, b => b.CouponId, (first, second) => new
            {
                CouponItemId = second.Id,
                CouponRate = first.Rate,
                CouponIsPercentage = first.IsPercentage,
                CouponIsSum = first.IsSum,
                CouponUserId = first.UserId
            });

            var couponOrderItemList = _couponOrderItemService.GetAll();

            var orderItemCouponListTemp = couponListTemp.Join(couponOrderItemList, a => a.CouponItemId, b => b.CouponItemsId, (first, second) => new
            {
                CouponItemId = first.CouponItemId,
                CouponRate = first.CouponRate,
                CouponIsPercentage = first.CouponIsPercentage,
                CouponIsSum = first.CouponIsSum,
                CouponUserId = first.CouponUserId,
                OrderItemId = second.OrderItemId,
                CouponQuantity = second.Quantity
            });

            var finalOrderList = orderItemProfitRangeListTemp.Join(orderItemCouponListTemp, a => a.OrderItemId, b => b.OrderItemId, (first, second) => new
            {
                OrderItemId = first.OrderItemId,
                OrderItemNo = first.OrderItemNo,
                OrderItemCreatedDate = first.OrderItemCreatedDate,
                OrderItemQuantity = first.OrderItemQuantity,
                OrderItemPriceDiscountId = first.OrderItemPriceDiscountId,
                ProductUserId = first.ProductUserId,
                ProductUserPrice = first.ProductUserPrice,
                ProductUserPriceCurrency = first.ProductUserPriceCurrency,
                PaymentCurrency = first.PaymentCurrency,
                PaymentType = first.PaymentType,
                PaymentStatus = first.PaymentType,
                PriceDiscountRate = first.PriceDiscountRate,
                ProfitRangeRate = first.ProfitRangeRate,
                ProfitRangeCurrency = first.ProfitRangeCurrency,
                ProfitRangeIsPercentage = first.ProfitRangeIsPercentage,
                ProfitRangeIsSum = first.ProfitRangeIsSum,
                CustomerEmail = first.CustomerEmail,
                OrderUserId = first.OrderUserId,
                CouponItemId = second.CouponItemId,
                CouponRate = second.CouponRate,
                CouponIsPercentage = second.CouponIsPercentage,
                CouponIsSum = second.CouponIsSum,
                CouponUserId = second.CouponUserId,
                CouponQuantity = second.CouponQuantity
            });

            var model = Mapper.Map<List<FinalOrederViewModel>>(finalOrderList);
            return model;
        }

        public bool CheckUserInStoreBlackList(Guid userId, Guid productUserId)
        {
            bool isBlock = false;

            var productUser = _productUserService.GetById(productUserId);
            if (productUser != null)
            {
                var obj = _productUserBlackListService.GetAll().Where(a => a.SellerId == productUser.UserId && a.UserId == userId).FirstOrDefault();
                if (obj != null)
                    isBlock = true;
            }

            return isBlock;
        }

        public string RemoveHTMLTags(string html)
        {
            var htmlRegex = new Regex("<.*?>", RegexOptions.Compiled);

            return htmlRegex.Replace(html, string.Empty);
        }

        public string RemoveStyleAttribute(string html)
        {
            string pattern = "style=\".*\"";
            var result = string.Empty;

            result = Regex.Replace(html, pattern, "");

            return result;
        }

        public int GetCurrntProductUserStock(Guid productUserId)
        {
            int currentStock = -1;

            var currentProductKeyList = _productKeyService.GetAll().Where(a => a.ProductUserId == productUserId);
            if (currentProductKeyList.Any())
            {
                var keyCount = currentProductKeyList.Where(a => a.IsExpired == false).Count();
                currentStock = keyCount;
            }

            return currentStock;
        }
        #endregion

        #region Roles
        public List<string> GetUserRoles(Guid userId)
        {
            var model = new List<string>();

            var permissionList = _permissionService.GetAll().Where(a => a.UserId == userId);
            if (permissionList.Any())
            {
                var rolesList = _rolesService.GetAll();
                rolesList = rolesList.Join(permissionList, a => a.Id, b => b.RoleId, (first, second) => first);
                if (rolesList.Any())
                {
                    var roleSectionList = _roleSectionsService.GetAll();
                    var roleSectionListUrl = roleSectionList.Join(rolesList, a => a.RolesId, b => b.Id, (first, second) => first).Select(a => a.Url);
                    model = Mapper.Map<List<string>>(roleSectionListUrl);
                }
            }

            return model;
        }

        public List<Guid> GetUserIdByRoleTitle(string roleTitle)
        {
            var model = new List<Guid>();

            var role = _rolesService.GetAll().FirstOrDefault(c => c.Title == roleTitle);
            if (role != null)
            {
                var permissionList = _permissionService.GetAll().Where(a => a.RoleId == role.Id).Select(a => a.UserId);
                if (permissionList.Any())
                    model = Mapper.Map<List<Guid>>(permissionList);
            }

            return model;
        }
        #endregion

        #region Setting
        public void UploadGalleryDocument(MultiFileUploadViewModel attachments, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.ProductGalleryImage)
        {
            if (attachments != null && attachments.ItemsList != null)
            {
                foreach (var item in attachments.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = documentType;
                    document = _documentHelper.UploadFile(document, item, code, entityName, document.DocumentType);
                    setDocumentValue(document, relatedId, entityName);
                    addDocument(document);
                }
            }
        }

        public void UploadDefaultDocument(FileUploadViewModel defaultImage, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.ProductCoverImage)
        {
            if (defaultImage != null && defaultImage.Base64Content != null)
            {
                var document = new DocumentViewModel();
                document.DocumentType = documentType;
                document = _documentHelper.UploadFile(document, defaultImage, code, entityName, document.DocumentType);
                setDocumentValue(document, relatedId, entityName);
                addDocument(document);
            }
        }

        public void UpdateGalleryDocument(MultiFileUploadViewModel attachments, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.ProductGalleryImage)
        {
            var oldDocuments = _documentService.GetAll().Where(c => c.RelatedId == relatedId && c.DocumentType == documentType).AsEnumerable();
            if (attachments != null && attachments.ItemsList != null)
            {
                var existItems = attachments.ItemsList.Join(oldDocuments, c => c.Id, c => c.Id, (first, second) => second);
                var notExistItems = oldDocuments.Except(existItems);
                if (notExistItems.Count() > 0)
                {
                    foreach (var deletedItem in notExistItems)
                    {
                        var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == documentType).FirstOrDefault();
                        _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "Orginal");
                        _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "ThumbNail");
                        _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "Zoom");
                        deleteDocument(deletedItem);
                    }
                }
                var sharedList = attachments.ItemsList.Join(oldDocuments, c => c.Id, c => c.Id, (first, second) => first);
                var mustBeAddedList = attachments.ItemsList.Except(sharedList);
                if (mustBeAddedList.Count() > 0)
                {
                    foreach (var addedItem in mustBeAddedList)
                    {
                        var document = new DocumentViewModel();
                        document.DocumentType = documentType;
                        document = _documentHelper.UploadFile(document, addedItem, code, entityName, document.DocumentType);
                        setDocumentValue(document, relatedId, entityName);
                        addDocument(document);
                    }
                }
            }
            else
            {
                foreach (var deletedItem in oldDocuments)
                {
                    var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == documentType).FirstOrDefault();
                    _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "Orginal");
                    _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "ThumbNail");
                    _documentHelper.DeleteFile(entityName, code, deleteChosenFile.FileName, "Zoom");
                    deleteDocument(deletedItem);
                }
            }
        }

        public void UpdateDefaultDocument(FileUploadViewModel defaultImage, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.ProductCoverImage)
        {
            if (defaultImage.Base64Content != string.Empty)
            {
                var document = _documentService.GetById(defaultImage.Id);
                if (document == null)
                {
                    deleteDefaultDocument(relatedId, code, entityName);
                    UploadDefaultDocument(defaultImage, relatedId, code, entityName, documentType);
                }
            }
        }

        public void DeleteAllDocuments(Guid relatedId, int code, string entityName)
        {
            var documentList = _documentService.GetAll().Where(a => a.RelatedId == relatedId).AsEnumerable();
            if (documentList.Any())
            {
                _documentHelper.DeleteFolder(entityName, code);
                foreach (var documentItem in documentList)
                    deleteDocument(documentItem);
            }
        }

        public List<DocumentViewModel> GetDocumentList(string entityName, Guid relatedId, DocumentType documentType)
        {
            var model = new List<DocumentViewModel>();

            var documentList = _documentService.GetAll().Where(a => a.DocumentType == documentType && a.EntityName == entityName && a.RelatedId == relatedId).AsEnumerable();
            if (documentList.Any())
                model = Mapper.Map<List<DocumentViewModel>>(documentList);

            return model;
        }

        public DocumentViewModel GetCoverImage(string entityName, Guid relatedId, DocumentType documentType)
        {
            var model = new DocumentViewModel();

            var cover = _documentService.GetAll().Where(a => a.DocumentType == documentType && a.EntityName == entityName && a.RelatedId == relatedId).FirstOrDefault();
            if (cover != null)
                model = Mapper.Map<DocumentViewModel>(cover);

            return model;
        }

        private void setDocumentValue(DocumentViewModel document, Guid relatedId, string entityName)
        {
            document.EntityName = entityName;
            document.RelatedId = relatedId;
        }

        private void addDocument(DocumentViewModel document)
        {
            var obj = Mapper.Map<Document>(document);
            _documentService.Add(obj);
        }

        private void deleteDocument(Document deletedItem)
        {
            var document = _documentService.GetById(deletedItem.Id);
            if (document != null)
                _documentService.Delete(document);
        }

        private void deleteDefaultDocument(Guid relatedId, int code, string entityName)
        {
            var existDocumentInDB = _documentService.GetAll().Where(a => a.RelatedId == relatedId && a.DocumentType == DocumentType.ProductCoverImage).FirstOrDefault();
            if (existDocumentInDB != null)
            {
                _documentHelper.DeleteFile(entityName, code, existDocumentInDB.FileName, "Cover");
                _documentService.Delete(existDocumentInDB);
            }
        }

        public void UpdateSiteMap(HttpContext httpContext)
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\siteMap.xml";

            if (!File.Exists(filePath))
            {
                var nodes = _siteMapHelper.GetSitemapNodes(httpContext);
                _siteMapHelper.SetSitemapDocument(nodes);
            }
            else
            {
                File.Delete(filePath);
                var nodes = _siteMapHelper.GetSitemapNodes(httpContext);
                _siteMapHelper.SetSitemapDocument(nodes);
            }
        }

        public void UpdateSectionSiteMap()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\section.xml";

            if (!File.Exists(filePath))
            {
                var nodes = _siteMapHelper.GetSectionSiteMap();
                _siteMapHelper.SetSectionSiteMap(nodes);
            }
            else
            {
                File.Delete(filePath);
                var nodes = _siteMapHelper.GetSectionSiteMap();
                _siteMapHelper.SetSectionSiteMap(nodes);
            }
        }

        public void UpdatePanelSearch()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\searchPanel.xml";

            if (!File.Exists(filePath))
            {
                var nodes = _siteMapHelper.GetPanelSearch();
                _siteMapHelper.SetPanelSearchDocument(nodes);
            }
            else
            {
                File.Delete(filePath);

                var nodes = _siteMapHelper.GetPanelSearch();
                _siteMapHelper.SetPanelSearchDocument(nodes);
            }
        }

        public void UpdateCategorySiteMap()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\categories.xml";

            if (!File.Exists(filePath))
            {
                var nodes = _categoryHelper.GetAllCategories(null, null);
                _categoryHelper.SetCategorySiteMap(nodes);
            }
            else
            {
                File.Delete(filePath);

                var nodes = _categoryHelper.GetAllCategories(null, null);
                _categoryHelper.SetCategorySiteMap(nodes);
            }
        }

        public async Task<bool> GetSiteStatus()
        {
            bool isShutdown = false;

            var siteSetting = await _companyService.GetAll().FirstOrDefaultAsync();
            if (siteSetting != null)
                isShutdown = siteSetting.IsShutdown;

            return isShutdown;
        }

        public string GetCurrentCulture()
        {
            string currentCulture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            if (!string.IsNullOrEmpty(currentCulture) && (currentCulture == "en" || currentCulture == "ku" || currentCulture == "ar" || currentCulture == "ru"))
                return currentCulture;
            else
                return "en";
        }

        public string GetStaticFileVersion()
        {
            var version = "1";

            version = _settings.Value.AppVersion.Version;

            return version;
        }

        [Obsolete]
        public DateTime ConvertUtcToLocalDateTime(DateTime utcDateTime)
        {
            TimeZone timeZone = TimeZone.CurrentTimeZone;

            TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone.StandardName);

            var result = TimeZoneInfo.ConvertTimeFromUtc(utcDateTime, timeZoneInfo);

            return result;
        }
        #endregion

        #region Email
        public void SendFinalPayEmail(Order order, Payment payment, List<GeneralOrderViewModel> generalOrderList, HttpContext httpContext)
        {
            var user = _userService.GetById(order.UserId);

            if (!user.IsVerified && user.VerificationStatus != VerificationStatus.Accepted && order.NeedToVerification)
                senNotVerifiedAccountEmail(user, httpContext);
            else
            {
                var digitalPurchaseList = generalOrderList.Where(a => a.ProductType != ProductType.Physical).ToList();
                if (digitalPurchaseList.Count() > 0)
                {
                    setDigitalPurchaseEmail(digitalPurchaseList, order, payment, httpContext);
                    setDigitalSoldEmail(digitalPurchaseList, order, payment, httpContext);
                }

                var physicalPurchaseList = generalOrderList.Where(a => a.ProductType == ProductType.Physical).ToList();
                if (physicalPurchaseList.Count() > 0)
                {
                    setPhysicalPurchaseEmail(physicalPurchaseList, order, payment, httpContext);
                    setPhysicalSoldEmail(physicalPurchaseList, order, payment, httpContext);
                }

                var outOfStockProductList = generalOrderList.Where(a => a.Stock == 0).ToList();
                if (outOfStockProductList.Count() > 0)
                    setOutOfStockProductEmail(outOfStockProductList, httpContext);
            }
        }

        private void senNotVerifiedAccountEmail(User user, HttpContext httpContext)
        {
            var callBackUrl = _urlHelper.Action("Verify", "Account", values: new { Area = "Customer" }, protocol: httpContext.Request.Scheme);

            var model = new VerifyAccountEmailViewModel
            {
                Email = user.Email,
                Name = user.UserName,
                PageLink = callBackUrl
            };

            sendNotVerifiedAccountEmail(model);
        }

        private void sendNotVerifiedAccountEmail(VerifyAccountEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("NotVerifiedAccountEmail", model);
            _emailSender.SendEmailAsync(model.Email, "Account Verification", viewHtml.Result, null);
        }

        private void setDigitalPurchaseEmail(List<GeneralOrderViewModel> digitalPurchaseList, Order order, Payment payment, HttpContext httpContext)
        {
            string key = string.Empty;
            string fileName = string.Empty;
            int singleOrderItemNo = 0;
            float additionalAmount = 0;

            var callBackUrl = _urlHelper.Action("Index", "Order", values: new { Area = "Customer" }, protocol: httpContext.Request.Scheme);

            var orderQuantity = digitalPurchaseList.Count();
            if (orderQuantity == 1)
            {
                var productUser = _productUserService.GetById(digitalPurchaseList.FirstOrDefault().ProductUserId);

                var digitalQuantity = digitalPurchaseList.FirstOrDefault().Quantity;
                orderQuantity = digitalQuantity;

                if (digitalQuantity == 1 || productUser.ProductUserType == ProductUserType.VariablePriceProduct || productUser.ProductUserType == ProductUserType.PreOrderProduct)
                {
                    if (productUser.ProductUserType != ProductUserType.VariablePriceProduct && productUser.ProductUserType != ProductUserType.PreOrderProduct)
                    {
                        var productKeyId = digitalPurchaseList.FirstOrDefault().ProductKeyId;
                        if (productKeyId != null && productKeyId != Guid.Empty)
                        {
                            var productKey = _productKeyService.GetById(productKeyId);

                            if (productKey.ProductKeyType == ProductKeyType.TextKey)
                                key = CryptographyHelper.Decrypt(productKey.Key);
                            else
                            {
                                string sourcePath = getProductUserFileKeyPath("ProductUser", productUser.Code.ToString(), "Orginal");
                                string targetPath = getEmailFileUploadPath();

                                string sourceFile = Path.Combine(sourcePath, CryptographyHelper.Decrypt(productKey.Key));
                                string destFile = Path.Combine(targetPath, CryptographyHelper.Decrypt(productKey.Key));

                                if (System.IO.File.Exists(sourceFile))
                                {
                                    key = "The purchase file is attached";
                                    System.IO.File.Copy(sourceFile, destFile, true);
                                    fileName = CryptographyHelper.Decrypt(productKey.Key);
                                }
                            }
                        }
                        else
                        {
                            var product = _productService.GetById(productUser.ProductId);
                            if (product != null && product.IsPreorder)
                            {
                                key = string.Format("This is a pre-ordered product. You will receive your key on the {0}.", product.ReleaseDate.ToString());
                            }
                        }
                    }
                    else if (productUser.ProductUserType == ProductUserType.VariablePriceProduct)
                    {
                        key = _orderItemService.GetById(digitalPurchaseList.FirstOrDefault().OrderItemId).VariablePriceProductContent;
                        additionalAmount = _orderItemService.GetById(digitalPurchaseList.FirstOrDefault().OrderItemId).AdditionalPrice;
                    }

                    singleOrderItemNo = digitalPurchaseList.FirstOrDefault().OrderItemNo;
                }
            }

            var model = new PurchaseHistoryEmailViewModel()
            {
                Currency = payment.Currency,
                Date = order.Date,
                CustomerEmail = order.User.Email,
                CustomerName = order.User.EnglishName,
                PaymentType = payment.PaymentType,
                Key = key,
                OrderNo = singleOrderItemNo,
                Quantity = orderQuantity,
                PageLink = callBackUrl
            };

            model.Total = digitalPurchaseList.Sum(a => a.Price * a.Quantity);
            model.AmountPaid = digitalPurchaseList.Sum(a => a.FinalPrice);
            model.Discount = model.Total - model.AmountPaid;

            var orderItemTemp = digitalPurchaseList.GroupBy(a => a.ProductUserId).Select(a => new
            {
                OrderItemId = a.FirstOrDefault().OrderItemId,
                ProductUserId = a.Key,
                PriceDiscountId = a.FirstOrDefault().PriceDiscountId,
                ProductKeyId = a.FirstOrDefault().ProductKeyId,
                OrderItemNo = a.FirstOrDefault().OrderItemNo,
                Quantity = a.FirstOrDefault().Quantity > 1 ? a.FirstOrDefault().Quantity : a.Count(),
                Title = a.FirstOrDefault().Title,
                ProductType = a.FirstOrDefault().ProductType,
                Code = a.FirstOrDefault().Code,
                SellerUserName = a.FirstOrDefault().SellerUserName,
                SellerEmail = a.FirstOrDefault().SellerEmail,
                SellerName = a.FirstOrDefault().SellerName,
                DeliveryTime = a.FirstOrDefault().DeliveryTime,
                Stock = a.FirstOrDefault().Stock,
                Price = ConvertFloatValueToTwoDigit(a.FirstOrDefault().Price),
                OrginalPrice = ConvertFloatValueToTwoDigit(a.FirstOrDefault().Price),
                Currency = a.FirstOrDefault().Currency,
            }).AsEnumerable();

            model.OrderItemList = Mapper.Map<List<GeneralOrderViewModel>>(orderItemTemp);

            model.NewDiscount = ConvertFloatValueToTwoDigit(model.Discount);
            model.AmountPaid = ConvertFloatValueToTwoDigit(model.AmountPaid + additionalAmount);
            model.Total = ConvertFloatValueToTwoDigit(model.Total + additionalAmount);

            sendDigitalPurchaseEmail(model, fileName);
        }

        private void setDigitalSoldEmail(List<GeneralOrderViewModel> digitalPurchaseList, Order order, Payment payment, HttpContext httpContext)
        {
            var callBackUrl = _urlHelper.Action("Index", "Order", values: new { Area = "Admin" }, protocol: httpContext.Request.Scheme);

            var digitalPurchaseListGroups = digitalPurchaseList.GroupBy(a => a.SellerEmail).AsEnumerable();

            foreach (var groupItem in digitalPurchaseListGroups)
            {
                var model = new PurchaseHistoryEmailViewModel()
                {
                    Currency = payment.Currency,
                    Date = order.Date,
                    CustomerEmail = order.User.Email,
                    CustomerName = order.User.EnglishName,
                    SellerEmail = groupItem.Key,
                    SellerName = groupItem.FirstOrDefault().SellerName,
                    PaymentType = payment.PaymentType,
                    PageLink = callBackUrl
                };

                model.Total = groupItem.Sum(a => a.Price * a.Quantity);
                model.AmountPaid = groupItem.Sum(a => a.FinalPrice);
                model.Discount = model.Total - model.AmountPaid;

                var orderItemTemp = groupItem.GroupBy(a => a.ProductUserId).Select(a => new
                {
                    OrderItemId = a.FirstOrDefault().OrderItemId,
                    ProductUserId = a.Key,
                    PriceDiscountId = a.FirstOrDefault().PriceDiscountId,
                    ProductKeyId = a.FirstOrDefault().ProductKeyId,
                    OrderItemNo = a.FirstOrDefault().OrderItemNo,
                    Quantity = a.FirstOrDefault().Quantity > 1 ? a.FirstOrDefault().Quantity : a.Count(),
                    Title = a.FirstOrDefault().Title,
                    ProductType = a.FirstOrDefault().ProductType,
                    Code = a.FirstOrDefault().Code,
                    SellerUserName = a.FirstOrDefault().SellerUserName,
                    SellerEmail = a.FirstOrDefault().SellerEmail,
                    SellerName = a.FirstOrDefault().SellerName,
                    DeliveryTime = a.FirstOrDefault().DeliveryTime,
                    NewStock = (a.FirstOrDefault().Unlimited == false || a.FirstOrDefault().Unlimited == null) ? a.FirstOrDefault().Stock.ToString() : "Unlimited",
                    Stock = a.FirstOrDefault().Stock,
                    Price = ConvertFloatValueToTwoDigit(a.FirstOrDefault().Price),
                    OrginalPrice = ConvertFloatValueToTwoDigit(a.FirstOrDefault().Price),
                    Currency = a.FirstOrDefault().Currency,
                }).AsEnumerable();

                model.OrderItemList = Mapper.Map<List<GeneralOrderViewModel>>(orderItemTemp);

                float additionalAmount = 0;

                if (model.OrderItemList.Count() == 1)
                {
                    additionalAmount = _orderItemService.GetById(model.OrderItemList.FirstOrDefault().OrderItemId).AdditionalPrice;
                }

                model.NewDiscount = ConvertFloatValueToTwoDigit(model.Discount);
                model.AmountPaid = ConvertFloatValueToTwoDigit(model.AmountPaid + additionalAmount);
                model.Total = ConvertFloatValueToTwoDigit(model.Total + additionalAmount);
                sendDigitalSoldEmail(model);
            }
        }

        private void setPhysicalPurchaseEmail(List<GeneralOrderViewModel> physicalPurchaseList, Order order, Payment payment, HttpContext httpContext)
        {
            int singleOrderItemNo = 0;
            var deliveryTime = DateTime.Now;
            var callBackUrl = _urlHelper.Action("Index", "Order", values: new { Area = "Customer" }, protocol: httpContext.Request.Scheme);

            var orderQuantity = physicalPurchaseList.Count();
            if (orderQuantity == 1)
            {
                singleOrderItemNo = physicalPurchaseList.FirstOrDefault().OrderItemNo;
                deliveryTime = deliveryTime.AddDays(physicalPurchaseList.FirstOrDefault().DeliveryTime);
            }

            var model = new PurchaseHistoryEmailViewModel()
            {
                Currency = payment.Currency,
                Date = order.Date,
                CustomerEmail = order.User.Email,
                CustomerName = order.User.EnglishName,
                PaymentType = payment.PaymentType,
                OrderNo = singleOrderItemNo,
                Quantity = orderQuantity,
                DeliveryTime = deliveryTime,
                PageLink = callBackUrl,
                CustomerPhoneNumber = "+" + order.User.MobileCode + "" + order.User.Mobile
            };

            var userDefaultAddress = _userAddressService.GetAll().Where(a => a.UserId == order.UserId && a.IsDefault == true).FirstOrDefault();
            if (userDefaultAddress != null)
                model.Address = Mapper.Map<AddressViewModel>(userDefaultAddress);

            calculationPhysicalPurchaseCashDeliveryAmount(physicalPurchaseList, model);

            model.Total = physicalPurchaseList.Sum(a => a.Price * a.Quantity);
            model.AmountPaid = physicalPurchaseList.Sum(a => a.FinalPrice);
            model.Discount = model.Total - model.AmountPaid;

            model.OrderItemList = physicalPurchaseList;

            model.NewDiscount = ConvertFloatValueToTwoDigit(model.CashDeliveryAmount - model.Discount);
            model.AmountPaid = ConvertFloatValueToTwoDigit(model.AmountPaid);
            model.Total = ConvertFloatValueToTwoDigit(model.Total);
            model.CashDeliveryAmount = ConvertFloatValueToTwoDigit(model.CashDeliveryAmount);

            sendPhysicalPurchaseEmail(model);
        }

        private void setPhysicalSoldEmail(List<GeneralOrderViewModel> physicalPurchaseList, Order order, Payment payment, HttpContext httpContext)
        {
            var deliveryTime = DateTime.Now;
            var callBackUrl = _urlHelper.Action("Index", "Order", values: new { Area = "Admin" }, protocol: httpContext.Request.Scheme);

            var userDefaultAddress = _userAddressService.GetAll().Where(a => a.UserId == order.UserId && a.IsDefault == true).FirstOrDefault();

            var physicalPurchaseListGroups = physicalPurchaseList.GroupBy(a => a.SellerEmail).ToList();

            foreach (var physicalItem in physicalPurchaseListGroups)
            {
                int singleOrderItemNo = 0;

                var orderQuantity = physicalItem.Count();
                if (orderQuantity == 1)
                    singleOrderItemNo = physicalItem.FirstOrDefault().OrderItemNo;

                var model = new PurchaseHistoryEmailViewModel()
                {
                    Currency = payment.Currency,
                    Date = order.Date,
                    CustomerEmail = order.User.Email,
                    CustomerName = order.User.EnglishName,
                    SellerEmail = physicalItem.Key,
                    SellerName = physicalItem.FirstOrDefault().SellerName,
                    PaymentType = payment.PaymentType,
                    OrderNo = singleOrderItemNo,
                    Quantity = orderQuantity,
                    DeliveryTime = deliveryTime,
                    PageLink = callBackUrl,
                    CustomerPhoneNumber = "+" + order.User.MobileCode + "" + order.User.Mobile
                };

                if (userDefaultAddress != null)
                    model.Address = Mapper.Map<AddressViewModel>(userDefaultAddress);

                var physicalList = Mapper.Map<List<GeneralOrderViewModel>>(physicalItem);

                calculationPhysicalPurchaseCashDeliveryAmount(physicalList, model);

                model.Total = physicalItem.Sum(a => a.Price * a.Quantity);
                model.AmountPaid = physicalItem.Sum(a => a.FinalPrice);
                model.Discount = model.Total - model.AmountPaid;

                model.NewDiscount = ConvertFloatValueToTwoDigit(model.CashDeliveryAmount - model.Discount);
                model.AmountPaid = ConvertFloatValueToTwoDigit(model.AmountPaid);
                model.Total = ConvertFloatValueToTwoDigit(model.Total);
                model.CashDeliveryAmount = ConvertFloatValueToTwoDigit(model.CashDeliveryAmount);

                model.OrderItemList = physicalList;

                sendPhysicalSoldEmail(model);
            }
        }

        private void setOutOfStockProductEmail(List<GeneralOrderViewModel> outOfStockProductList, HttpContext httpContext)
        {
            var outOfStockProductListGroups = outOfStockProductList.GroupBy(a => a.SellerEmail).ToList();
            var callBackUrl = _urlHelper.Action("SellerIndex", "ProductUser", values: new { Area = "Admin" }, protocol: httpContext.Request.Scheme);

            foreach (var item in outOfStockProductListGroups)
            {
                var model = new OutOfStockEmailViewModel
                {
                    SellerEmail = item.Key,
                    SellerName = item.FirstOrDefault().SellerName,
                    PageLink = callBackUrl,
                };

                var orderItemTemp = item.GroupBy(a => a.ProductUserId).Select(a => new
                {
                    OrderItemId = a.FirstOrDefault().OrderItemId,
                    ProductUserId = a.Key,
                    PriceDiscountId = a.FirstOrDefault().PriceDiscountId,
                    ProductKeyId = a.FirstOrDefault().ProductKeyId,
                    OrderItemNo = a.FirstOrDefault().OrderItemNo,
                    Quantity = a.FirstOrDefault().Quantity > 1 ? a.FirstOrDefault().Quantity : a.Count(),
                    Title = a.FirstOrDefault().Title,
                    ProductType = a.FirstOrDefault().ProductType,
                    Code = a.FirstOrDefault().Code,
                    SellerUserName = a.FirstOrDefault().SellerUserName,
                    SellerEmail = a.FirstOrDefault().SellerEmail,
                    SellerName = a.FirstOrDefault().SellerName,
                    DeliveryTime = a.FirstOrDefault().DeliveryTime,
                    Stock = a.FirstOrDefault().Stock,
                    Price = ConvertFloatValueToTwoDigit(a.FirstOrDefault().Price),
                    OrginalPrice = ConvertFloatValueToTwoDigit(a.FirstOrDefault().Price),
                    Currency = a.FirstOrDefault().Currency,
                }).AsEnumerable();

                model.ProductList = Mapper.Map<List<GeneralOrderViewModel>>(orderItemTemp);

                sendOutOfStockProductEmail(model);
            }
        }

        private void sendDigitalPurchaseEmail(PurchaseHistoryEmailViewModel model, string fileName = null)
        {
            var fileNameList = new List<string>();

            if (!string.IsNullOrEmpty(fileName))
            {
                fileNameList.Add(fileName);
            }

            var viewHtml = _viewRenderServices.RenderToStringAsync("DigitalPurchaseEmail", model);

            if (fileNameList.Count() > 0)
            {
                _emailSender.SendEmailAsync(model.CustomerEmail, "Receipt of your purchase", viewHtml.Result, fileNameList);

                var emailUploadsRootFolder = getEmailFileUploadPath();

                if (fileNameList.Count() > 0)
                {
                    foreach (var item in fileNameList)
                    {
                        var filePath = $"{emailUploadsRootFolder}\\{item}";
                        _documentHelper.DeleteFile(filePath);
                    }
                }
            }
            else
            {
                _emailSender.SendEmailAsync(model.CustomerEmail, "Receipt of your purchase", viewHtml.Result, null);
            }
        }

        private void sendPhysicalPurchaseEmail(PurchaseHistoryEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("PhysicalPurchaseEmail", model);
            _emailSender.SendEmailAsync(model.CustomerEmail, "Receipt of your purchase", viewHtml.Result, null);
        }

        private void sendDigitalSoldEmail(PurchaseHistoryEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("DigitalSoldHistoryEmail", model);
            _emailSender.SendEmailAsync(model.SellerEmail, "Your product has been sold", viewHtml.Result, null);
        }

        private void sendPhysicalSoldEmail(PurchaseHistoryEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("PhysicalSoldEmail", model);

            var fileName = _viewRenderServices.ConvertToPDF(viewHtml.Result);
            var fileNameList = new List<string>();
            fileNameList.Add(fileName);

            _emailSender.SendEmailAsync(model.SellerEmail, "Your product has been sold", viewHtml.Result, fileNameList);

            var emailUploadsRootFolder = getEmailFileUploadPath();

            if (fileNameList.Count() > 0)
            {
                foreach (var item in fileNameList)
                {
                    var filePath = $"{emailUploadsRootFolder}\\{item}";
                    _documentHelper.DeleteFile(filePath);
                }
            }
        }

        private void sendOutOfStockProductEmail(OutOfStockEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("OutOfStockEmail", model);
            _emailSender.SendEmailAsync(model.SellerEmail, "Products out of Stocked!", viewHtml.Result, null);
        }

        private string getEmailFileUploadPath()
        {
            var emailPhysicalRootPath = _settings.Value.Document.EmailPhysicalRootPath;
            var emailUploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{emailPhysicalRootPath}");
            if (Directory.Exists(emailUploadsRootFolder))
                return emailUploadsRootFolder;
            else
                return null;
        }

        private void calculationPhysicalPurchaseCashDeliveryAmount(List<GeneralOrderViewModel> generalOrderList, PurchaseHistoryEmailViewModel model)
        {
            var couponItemList = _couponItemService.GetAll().Include(a => a.Coupon).AsEnumerable();
            var generalCouponOrderItem = _couponOrderItemService.GetAll();

            float cashDeliveryAmount = 0;
            bool isCashDelivery = false;

            foreach (var orderItem in generalOrderList)
            {
                var couponOrderItem = generalCouponOrderItem.Where(a => a.OrderItemId == orderItem.OrderItemId);
                if (couponOrderItem.Any())
                {
                    var couponList = couponItemList.Join(couponOrderItem, a => a.Id, b => b.CouponItemsId, (first, second) => new
                    {
                        OrderItemId = first.Id,
                        Coupon = first.Coupon,
                        Quantity = second.Quantity,
                    }).AsEnumerable();

                    if (couponList.Any())
                    {
                        isCashDelivery = couponList.Where(a => a.Coupon.CouponType == CouponType.InPersonPayment).Any();

                        foreach (var coupon in couponList)
                        {
                            if (coupon.Coupon.IsPercentage)
                            {
                                if (coupon.Coupon.CouponType == CouponType.InPersonPayment)
                                    cashDeliveryAmount += orderItem.Price * (coupon.Coupon.Rate * coupon.Quantity) / 100;
                            }
                            else
                            {
                                if (model.Currency != coupon.Coupon.Currency)
                                {
                                    var currencyExchange = CurrencyExchange(coupon.Coupon.Currency, model.Currency);
                                    if (currencyExchange != null)
                                    {
                                        float newRate = coupon.Coupon.Rate * currencyExchange.Rate;
                                        if (coupon.Coupon.CouponType == CouponType.InPersonPayment)
                                            cashDeliveryAmount += newRate * coupon.Quantity;
                                    }
                                    else
                                    {
                                        if (coupon.Coupon.CouponType == CouponType.InPersonPayment)
                                            cashDeliveryAmount += coupon.Coupon.Rate * coupon.Quantity;
                                    }
                                }
                                else
                                {
                                    if (coupon.Coupon.CouponType == CouponType.InPersonPayment)
                                        cashDeliveryAmount += coupon.Coupon.Rate * coupon.Quantity;
                                }
                            }
                        }
                    }
                }
            }

            model.CashDeliveryAmount = cashDeliveryAmount;
            model.InPersonPayment = isCashDelivery;
        }

        private string getProductUserFileKeyPath(string entityName, string folderCode, string folderType)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var folderPath = $"{uploadsRootFolder}\\{entityName}\\{folderCode}\\{folderType}";
            if (Directory.Exists(folderPath))
                return folderPath;
            else
                return null;
        }
        #endregion
    }
}