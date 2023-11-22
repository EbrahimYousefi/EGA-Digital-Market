using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.XPath;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Review;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Balance;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Review;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.HttpHelper;
using DGS.UI.Helper.SiteMap;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RestSharp.Extensions;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Management
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
    public class ManagementController : BaseController
    {
        private IUserService _userService;
        private IProductUserService _productUserService;
        private IOrderItemService _orderItemService;
        private IDocumentService _documentService;
        private ICommentService _commentService;
        private IPaymentService _paymentService;
        private IWalletUserAccountService _walletUserAccountService;
        private IEntityHelper _entityHelper;
        private ISiteMapHelper _siteMapHelper;
        private IClientIP _clientIP;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        public ManagementController(
             IUserService userService,
             IProductUserService productUserService,
             IOrderItemService orderItemService,
             IDocumentService documentService,
             ICommentService commentService,
             IPaymentService paymentService,
             IWalletUserAccountService walletUserAccountService,
             IEntityHelper entityHelper,
             ISiteMapHelper siteMapHelper,
             IClientIP clientIP,
             IOptions<AppSettings> settings,
             IWebHostEnvironment environment,
             IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _productUserService = productUserService;
            _orderItemService = orderItemService;
            _documentService = documentService;
            _commentService = commentService;
            _paymentService = paymentService;
            _entityHelper = entityHelper;
            _siteMapHelper = siteMapHelper;
            _clientIP = clientIP;
            _walletUserAccountService = walletUserAccountService;
            _settings = settings;
            _environment = environment;
        }

        #region Index
        [Route("dashboard")]
        public IActionResult Index()
        {
            checkSearchPanelSiteMap();

            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<UserInformationViewModel>(user);
                if (!model.IsVerified)
                    needToverificationAccount(model);

                if (model.UserType == UserType.SubAdmin)
                    model.UserRoles = _entityHelper.GetUserRoles(user.Id);

                loadUserProfileImage(model);
                return View(model);
            }


            return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        public IActionResult WalletSummary()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = new WalletSummaryViewModel();
                model.UserType = user.UserType;

                var walletBalance = _walletUserAccountService.GetAll().Where(a => a.UserId == user.Id).FirstOrDefault();
                if (walletBalance != null)
                    model.Balance = _entityHelper.ConvertFloatValueToTwoDigit(walletBalance.CurrentAmount);

                return View(model);
            }

            return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        private void loadUserProfileImage(UserInformationViewModel model)
        {
            var userProfileImage = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProfileImage).FirstOrDefault();
            if (userProfileImage != null)
                model.ProfilePhoto = Mapper.Map<DocumentViewModel>(userProfileImage);
        }

        private void needToverificationAccount(UserInformationViewModel model)
        {
            var orderList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == model.Id && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson) && a.Order.NeedToVerification == true);
            if (orderList.Any())
                model.NeedToVerification = true;
        }
        #endregion

        #region Layout
        public IActionResult GetUserInformation()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<UserInformationViewModel>(user);
                return View(model);
            }

            return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        public IActionResult IPGeolocation(string ip)
        {
            var model = _clientIP.IPGeolocation(ip);
            return View(model);
        }
        #endregion

        #region Statistics
        public IActionResult Statistics()
        {
            var model = new StatisticsViewModel();
            model.NumberOfSeller = _userService.GetAll().Where(a => a.UserType == UserType.Seller).Count();
            model.NumberOfCustomers = _userService.GetAll().Where(a => a.UserType == UserType.Customer).Count();
            model.AvailableProducts = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted).Count();
            model.NumberOfSales = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid).Count();

            loadSalesIncomeHistory(model);
            weeklySale(model);
            usersStatistics(model);

            model.WeekIncome = _entityHelper.ConvertFloatValueToTwoDigit(model.WeekIncome);
            model.DayIncome = _entityHelper.ConvertFloatValueToTwoDigit(model.DayIncome);

            var user = _userService.GetById(CurrentUser.UserId);
            model.UserType = user.UserType;

            if (user.UserType == UserType.SubAdmin)
                model.UserRoles = _entityHelper.GetUserRoles(user.Id);

            return View(model);
        }

        public IActionResult SellerStatistics()
        {
            var model = new SellerStatisticsViewModel();

            model.AvailableProducts = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted && a.UserId == CurrentUser.UserId).Count();
            model.NumberOfSales = _orderItemService.GetAll().Include(a => a.ProductUser).Where(a => a.ProductUser.UserId == CurrentUser.UserId && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson)).Count();
            model.HappyCustomers = _commentService.GetAll().Include(a => a.ProductUser).Where(a => a.CommentTypes == CommentType.Like && a.ProductUser.UserId == CurrentUser.UserId).Count();
            model.NumberOfComplaint = _commentService.GetAll().Include(a => a.ProductUser).Where(a => a.CommentTypes == CommentType.Dislike && a.ProductUser.UserId == CurrentUser.UserId).Count();

            loadSellerSalesIncomeHistory(model);
            weeklySellerSale(model);

            model.WeekIncome = _entityHelper.ConvertFloatValueToTwoDigit(model.WeekIncome);
            model.DayIncome = _entityHelper.ConvertFloatValueToTwoDigit(model.DayIncome);

            return View(model);
        }

        private void loadSalesIncomeHistory(StatisticsViewModel model)
        {
            var orderItem = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid).AsEnumerable();
            var paymentList = _paymentService.GetAll().Where(a => a.PaymentStatus == PaymentStatus.Paid || a.PaymentStatus == PaymentStatus.InPerson).AsEnumerable();

            var successPaymentList = paymentList.Join(orderItem, a => a.OrderId, b => b.OrderId, (first, second) => first).ToList();
            successPaymentList = successPaymentList.GroupBy(a => a.OrderId).Select(a => a.First()).ToList();

            var dateTimeNow = DateTime.Now;

            if (orderItem.Any())
            {
                model.DaySales = orderItem.Where(a => a.CreatedDate.Date == dateTimeNow.Date).Count();

                model.WeekSales = orderItem.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddDays(-7)).Count();
            }

            if (successPaymentList.Any())
            {
                var dayPayment = successPaymentList.Where(a => a.CreatedDate.Date == dateTimeNow.Date);
                float dayIncome = 0;

                if (dayPayment.Any())
                {
                    foreach (var item in dayPayment)
                    {
                        float payAmount = item.Total;

                        if (item.Currency != Currency.USD)
                        {
                            var currencyExchange = _entityHelper.CurrencyExchange(item.Currency, Currency.USD);
                            if (currencyExchange != null)
                                payAmount = payAmount * currencyExchange.Rate;
                        }

                        dayIncome += payAmount;
                    }
                }

                var weekPayment = successPaymentList.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddDays(-7));
                float weekIncome = 0;

                if (weekPayment.Any())
                {
                    foreach (var item in weekPayment)
                    {
                        float payAmount = item.Total;

                        if (item.Currency != Currency.USD)
                        {
                            var currencyExchange = _entityHelper.CurrencyExchange(item.Currency, Currency.USD);
                            if (currencyExchange != null)
                                payAmount = payAmount * currencyExchange.Rate;
                        }

                        weekIncome += payAmount;
                    }
                }

                model.WeekIncome = weekIncome;
                model.DayIncome = dayIncome;
            }
        }

        private void loadSellerSalesIncomeHistory(SellerStatisticsViewModel model)
        {
            var productUser = _productUserService.GetAll().Where(a => a.UserId == CurrentUser.UserId && a.CurrentStatus == Status.Accepted).AsEnumerable();
            var orderItem = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid).AsEnumerable();
            var paymentList = _paymentService.GetAll().Where(a => a.PaymentStatus == PaymentStatus.Paid || a.PaymentStatus == PaymentStatus.InPerson).AsEnumerable();

            orderItem = orderItem.Join(productUser, a => a.ProductUserId, b => b.Id, (first, second) => first).AsEnumerable();

            var successPaymentList = paymentList.Join(orderItem, a => a.OrderId, b => b.OrderId, (first, second) => first).ToList();
            successPaymentList = successPaymentList.GroupBy(a => a.OrderId).Select(a => a.First()).ToList();

            var dateTimeNow = DateTime.Now;

            if (orderItem.Any())
            {
                model.DaySales = orderItem.Where(a => a.CreatedDate.Date == dateTimeNow.Date).Count();

                model.WeekSales = orderItem.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddDays(-7)).Count();
            }

            if (successPaymentList.Any())
            {
                var dayPayment = successPaymentList.Where(a => a.CreatedDate.Date == dateTimeNow.Date);
                float dayIncome = 0;

                if (dayPayment.Any())
                {
                    foreach (var item in dayPayment)
                    {
                        float payAmount = item.Total;

                        if (item.Currency != Currency.USD)
                        {
                            var currencyExchange = _entityHelper.CurrencyExchange(item.Currency, Currency.USD);
                            if (currencyExchange != null)
                                payAmount = payAmount * currencyExchange.Rate;
                        }

                        dayIncome += payAmount;
                    }
                }

                var weekPayment = successPaymentList.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddDays(-7));
                float weekIncome = 0;

                if (weekPayment.Any())
                {
                    foreach (var item in weekPayment)
                    {
                        float payAmount = item.Total;

                        if (item.Currency != Currency.USD)
                        {
                            var currencyExchange = _entityHelper.CurrencyExchange(item.Currency, Currency.USD);
                            if (currencyExchange != null)
                                payAmount = payAmount * currencyExchange.Rate;
                        }

                        weekIncome += payAmount;
                    }
                }

                model.WeekIncome = weekIncome;
                model.DayIncome = dayIncome;
            }
        }

        private void weeklySale(StatisticsViewModel model)
        {
            var dayOfWeek = new List<string>();
            var dayOfWeekSale = new List<int>();

            var orderItem = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid);

            var dateTimeNow = DateTime.Now;

            for (int i = 6; i >= 0; i--)
            {
                dayOfWeek.Add(dateTimeNow.AddDays(-i).ToString("ddd"));
                var daySaleCount = orderItem.Where(a => a.CreatedDate.Date == dateTimeNow.AddDays(-i).Date).Count();
                dayOfWeekSale.Add(daySaleCount);
            }

            model.DayOfWeek = dayOfWeek;
            model.DayOfWeekSale = dayOfWeekSale;
        }

        private void weeklySellerSale(SellerStatisticsViewModel model)
        {
            var dayOfWeek = new List<string>();
            var dayOfWeekSale = new List<int>();

            var productUser = _productUserService.GetAll().Where(a => a.UserId == CurrentUser.UserId && a.CurrentStatus == Status.Accepted).AsEnumerable();
            var orderItem = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid).AsEnumerable();

            orderItem = orderItem.Join(productUser, a => a.ProductUserId, b => b.Id, (first, second) => first).AsEnumerable();

            var dateTimeNow = DateTime.Now;

            for (int i = 6; i >= 0; i--)
            {
                dayOfWeek.Add(dateTimeNow.AddDays(-i).ToString("ddd"));
                var daySaleCount = orderItem.Where(a => a.CreatedDate.Date == dateTimeNow.AddDays(-i).Date).Count();
                dayOfWeekSale.Add(daySaleCount);
            }

            model.DayOfWeek = dayOfWeek;
            model.DayOfWeekSale = dayOfWeekSale;
        }

        private void usersStatistics(StatisticsViewModel model)
        {
            var userList = _userService.GetAll().Where(a => a.UserType == UserType.Customer || a.UserType == UserType.Seller);
            if (userList.Any())
            {
                var dateTimeNow = DateTime.Now;
                model.RegistrationDay = userList.Where(a => a.CreatedDate.Date == dateTimeNow.Date).Count();
                model.WeeklyRegistration = userList.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddDays(-7)).Count();

                var dayOfWeekAdd = new List<int>();

                for (int i = 6; i >= 0; i--)
                {
                    var dayAddCount = userList.Where(a => a.CreatedDate.Date == dateTimeNow.AddDays(-i).Date).Count();
                    dayOfWeekAdd.Add(dayAddCount);
                }

                model.DayOfWeekAdd = dayOfWeekAdd;
            }
        }
        #endregion

        #region Search
        [HttpPost]
        public IActionResult GetSearchList()
        {
            var content = _siteMapHelper.GetSearchPanelDocument();
            if (content != null)
            {
                var resultList = content.Root.Elements("url");

                var searchResultList = resultList.Select(a => new PanelSearchViewModel()
                {
                    EnglishTitle = a.Element("title").Value.ToString(),
                    Url = a.Element("loc").Value.ToString(),
                    ModalId = a.Element("modalId").Value.ToString(),
                    ModalTitle = a.Element("modalTitle").Value.ToString(),
                    ModalSize = a.Element("modalSize").Value.ToString(),
                    ProductUserUserId = a.XPathSelectElement("userId") != null ? Guid.Parse(a.Element("userId").Value) : Guid.Empty
                }).ToList();

                var user = _userService.GetById(CurrentUser.UserId);
                if (user.UserType == UserType.Seller)
                    searchResultList = searchResultList.Where(a => a.ProductUserUserId != null && a.ProductUserUserId != Guid.Empty && a.ProductUserUserId == user.Id).OrderByDescending(a => a.OrderItemNo).ToList();

                return Json(new { success = true, result = searchResultList });
            }
            else
                return Json(new { success = false });
        }

        private void checkSearchPanelSiteMap()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\searchPanel.xml";

            if (!System.IO.File.Exists(filePath))
            {
                var nodes = _siteMapHelper.GetPanelSearch();
                _siteMapHelper.SetPanelSearchDocument(nodes);
            }
        }
        #endregion

        #region Language
        public IActionResult LanguageList()
        {
            var currentCulture = _entityHelper.GetCurrentCulture();
            if (!string.IsNullOrEmpty(currentCulture) && (currentCulture == "en" || currentCulture == "ku" || currentCulture == "ar" || currentCulture == "ru"))
                return View(model: currentCulture);
            else
                return View(model: "en");
        }

        [HttpPost]
        public IActionResult SetCulture(string culture)
        {
            string languageCookieValue = Request.Cookies[Encrypt("userlanguage")];
            if (!string.IsNullOrEmpty(languageCookieValue))
            {
                addCurrentCulture(culture);
                Response.Cookies.Delete(Encrypt("userlanguage"));
                addLanguageCookieValue("userlanguage", culture);
            }
            else
            {
                addCurrentCulture(culture);
                addLanguageCookieValue("userlanguage", culture);
            }

            return Json(new { success = true });
        }

        private void addLanguageCookieValue(string cookieName, string value)
        {
            var cookieOption = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(5),
                Path = "/",
                HttpOnly = false,
                IsEssential = true,
            };

            Response.Cookies.Append(Encrypt(cookieName), Encrypt(value), cookieOption);
        }

        private static void addCurrentCulture(string culture)
        {
            var languageCulture = new CultureInfo(culture);

            CultureInfo.CurrentCulture = languageCulture;

            CultureInfo.CurrentUICulture = languageCulture;

            CultureInfo.DefaultThreadCurrentCulture = languageCulture;
            CultureInfo.DefaultThreadCurrentUICulture = languageCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat = new CultureInfo("en-GB").DateTimeFormat;
            System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat = new CultureInfo("en-US").NumberFormat;
        }
        #endregion
    }
}
