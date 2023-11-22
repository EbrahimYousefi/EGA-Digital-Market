using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Http;
using DGS.Core.DomainModels.Sale;
using Microsoft.AspNetCore.Mvc.Rendering;
using DGS.Core.Services.Setting;
using AutoMapper;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.Core.DomainModels.Setting;
using DGS.UI.ViewModels.Setting;
using DGS.UI.Helper.EntityHelper;
using DGS.Resource.Resource;
using DGS.UI.Helper.CategoryHelper;
using DGS.UI.ViewModels.Commudity;
using System.Collections.Generic;
using DGS.Core.Services.Commudity;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.Services.Sale;
using DGS.UI.ViewModels.Blogs;
using DGS.Core.Services.Blogs;
using DGS.UI.Helper.SiteMap;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Attributes;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using DGS.Resource.Resource.EndUser.MainPage;
using System.Xml.Linq;
using Microsoft.Extensions.Caching.Memory;
using System.Text;

namespace DGS.UI.Controllers
{
    [SetLanguage]
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private IUserService _userService;
        private IProductService _productService;
        private ICompanyService _companyService;
        private IDocumentService _documentService;
        private ICategoryHelper _categoryHelper;
        private IProductUserService _productUserService;
        private IOrderItemService _orderItemService;
        private IBlogService _blogService;
        private ISliderService _sliderService;
        private IEntityHelper _entityHelper;
        private ISiteMapHelper _sitemapHelper;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;

        public HomeController(
            ILogger<HomeController> logger,
            IUserService userService,
            IProductService productService,
            ICompanyService companyService,
            IDocumentService documentService,
            IEntityHelper entityHelper,
            ICategoryHelper categoryHelper,
            IProductUserService productUserService,
            IOrderItemService orderItemService,
            IBlogService blogService,
            ISliderService sliderService,
            ISiteMapHelper sitemapHelper,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment,
            IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _logger = logger;
            _userService = userService;
            _productService = productService;
            _companyService = companyService;
            _documentService = documentService;
            _categoryHelper = categoryHelper;
            _productUserService = productUserService;
            _orderItemService = orderItemService;
            _blogService = blogService;
            _sliderService = sliderService;
            _entityHelper = entityHelper;
            _sitemapHelper = sitemapHelper;
            _settings = settings;
            _environment = environment;
        }

        #region Index
        [SiteSetting]
        public IActionResult Index()
        {
            try
            {
                firstTimeSetCurrencyCookie();
                firstTimeSetLightModeCookie();
                checkSearchSiteMap();
                checkSectionSiteMap();
                checkCategorySiteMap();
                checkOldUserLanguageCookieValue();

                return View();
            }
            catch
            {
                return View();
            }
        }

        private void checkSearchSiteMap()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\siteMap.xml";

            if (!System.IO.File.Exists(filePath))
            {
                var nodes = _sitemapHelper.GetSitemapNodes(HttpContext);
                _sitemapHelper.SetSitemapDocument(nodes);
            }
        }

        private void checkSectionSiteMap()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\section.xml";

            if (!System.IO.File.Exists(filePath))
            {
                var nodes = _sitemapHelper.GetSectionSiteMap();
                _sitemapHelper.SetSectionSiteMap(nodes);
            }
        }

        private void checkCategorySiteMap()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\categories.xml";

            if (!System.IO.File.Exists(filePath))
            {
                var nodes = _categoryHelper.GetAllCategories(null, null);
                _categoryHelper.SetCategorySiteMap(nodes);
            }
        }

        [HttpPost]
        public IActionResult GetSearchList()
        {
            try
            {
                var content = _sitemapHelper.GetSitemapDocument();
                if (content != null)
                {
                    var searchResultList = loadSearchDocumentList(content);

                    return Json(new { success = true, result = searchResultList });
                }
                else
                    return Json(new { success = false });
            }
            catch
            {
                checkSearchSiteMap();

                var content = _sitemapHelper.GetSitemapDocument();
                if (content != null)
                {
                    var searchResultList = loadSearchDocumentList(content);

                    return Json(new { success = true, result = searchResultList });
                }
                else
                    return Json(new { success = false });

            }
        }

        private static List<SearchViewModel> loadSearchDocumentList(XDocument content)
        {
            return content.Root.Elements("url").Where(a => a.Element("isDeleted").Value.ToString() == "false").Select(a => new SearchViewModel()
            {
                Title = a.Element("title").Value.ToString(),
                Url = a.Element("loc").Value.ToString()
            }).ToList();
        }

        [HttpPost]
        public IActionResult GetSectionList()
        {
            var content = _sitemapHelper.GetSectionDocument();
            if (content != null)
            {
                var sectionList = content.Root.Elements("section").Where(a => a.Element("isDeleted").Value.ToString() == "false").Select(a => new HomeSectionListViewModel()
                {
                    Title = a.Element("title").Value.ToString(),
                    KurdishTitle = a.Element("kurdishtitle").Value.ToString(),
                    ArabicTitle = a.Element("arabictitle").Value.ToString(),
                    RussianTitle = a.Element("russiantitle").Value.ToString(),
                    ViewOrder = (int)a.Element("viewOrder"),
                    Design = a.Element("sectionDesign").Value,
                    ProductList = a.Elements("product").Select(b => new ProductShowViewModel()
                    {
                        Id = (Guid)b.Element("id"),
                        EnglishTitle = b.Element("title").Value.ToString(),
                        KurdishTitle = b.Element("kurdishtitle").Value.ToString(),
                        ArabicTitle = b.Element("arabictitle").Value.ToString(),
                        RussianTitle = b.Element("russiantitle").Value.ToString(),
                        Code = (int)b.Element("code"),
                        PlatformIconCode = (int)b.Element("platformIconCode"),
                        PlatformIconName = b.Element("iconName").Value.ToString(),
                        CoverName = b.Element("coverName").Value.ToString()
                    }).ToList()
                }).ToList();

                return Json(new { success = true, result = sectionList });
            }
            else
                return Json(new { success = false });
        }

        public IActionResult GetCompanySocialLink()
        {
            var model = new SiteInformationViewModel();
            var company = _companyService.GetAll().FirstOrDefault();
            if (company != null)
                model = Mapper.Map<SiteInformationViewModel>(company);

            return View(model);
        }

        public IActionResult GetSiteLogo()
        {
            var company = _companyService.GetAll().FirstOrDefault();
            if (company != null)
            {
                var siteLogo = _documentService.GetAll().Where(a => a.RelatedId == company.Id && a.DocumentType == DocumentType.Logo).FirstOrDefault();
                if (siteLogo != null)
                {
                    var model = Mapper.Map<DocumentViewModel>(siteLogo);
                    return View(model);
                }
            }

            return View();
        }

        public IActionResult ShowSlider()
        {
            var models = new List<SliderListViewModel>();

            var sliderList = _sliderService.GetAll().Where(a => a.IsDeleted == false);
            if (sliderList.Any())
            {
                models = Mapper.Map<List<SliderListViewModel>>(sliderList);
                foreach (var sliderItem in models)
                {
                    getSliderImage(sliderItem);
                    if (sliderItem.ProductId != null && sliderItem.ProductId != Guid.Empty)
                        loadSliderProduct(sliderItem);
                }
            }

            return View(models);
        }

        public async Task<IActionResult> ShowSections()
        {
            var models = new List<HomeSectionListViewModel>();

            try
            {
                var content = _sitemapHelper.GetSectionDocument();
                if (content != null)
                {
                    var sectionList = content.Root.Elements("section").Where(a => a.Element("isDeleted").Value.ToString() == "false").Select(a => new HomeSectionListViewModel()
                    {
                        Title = a.Element("title").Value.ToString(),
                        KurdishTitle = a.Element("kurdishtitle").Value.ToString(),
                        ArabicTitle = a.Element("arabictitle").Value.ToString(),
                        RussianTitle = a.Element("russiantitle").Value.ToString(),
                        ViewOrder = (int)a.Element("viewOrder"),
                        Design = a.Element("sectionDesign").Value,
                        ProductList = a.Elements("product").Select(b => new ProductShowViewModel()
                        {
                            Id = (Guid)b.Element("id"),
                            EnglishTitle = b.Element("title").Value.ToString(),
                            KurdishTitle = b.Element("kurdishtitle").Value.ToString(),
                            ArabicTitle = b.Element("arabictitle").Value.ToString(),
                            RussianTitle = b.Element("russiantitle").Value.ToString(),
                            Code = (int)b.Element("code"),
                            PlatformIconCode = (int)b.Element("platformIconCode"),
                            PlatformIconName = b.Element("iconName").Value.ToString(),
                            CoverName = b.Element("coverName").Value.ToString()
                        }).ToList()
                    }).ToList();

                    models = sectionList;
                }

                if (models.Any())
                {
                    string favoriteCookieValue = string.Empty;
                    string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
                    var user = _userService.GetById(CurrentUser.UserId);
                    if (user != null)
                        favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

                    foreach (var sectionItem in models)
                    {
                        foreach (var productItem in sectionItem.ProductList)
                        {
                            var currentProduct = Mapper.Map<ProductShowViewModel>(productItem);
                            _entityHelper.GetBestOffer(currentProduct, currencyCookieValue);
                            checkIsFavorite(favoriteCookieValue, currentProduct);
                            if (currentProduct.ProductOffers != null)
                            {
                                currentProduct.ProductOffers.Price = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.Price);
                                currentProduct.ProductOffers.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.FinalPrice);
                                currentProduct.ProductOffers.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.DiscountPrice);
                            }
                        }
                    }
                }

                var preOrderSection = new HomeSectionListViewModel
                {
                    Title = MainPageResource.Preorders,
                    ArabicTitle = MainPageResource.Preorders,
                    KurdishTitle = MainPageResource.Preorders,
                    RussianTitle = MainPageResource.Preorders,
                    IsDeleted = false,
                    IsPreOrder = true,
                };

                var company = await _companyService.GetAll().FirstOrDefaultAsync();
                if (company != null)
                {
                    preOrderSection.ViewOrder = company.PreOrderViewOrder - 1;

                    if (company.SectionDesign == SectionDesign.DesignOne)
                        preOrderSection.Design = "DesignOne";
                    else if (company.SectionDesign == SectionDesign.DesignTwo)
                        preOrderSection.Design = "DesignTwo";
                    else if (company.SectionDesign == SectionDesign.DesignThree)
                        preOrderSection.Design = "DesignThree";
                    else if (company.SectionDesign == SectionDesign.DesignFour)
                        preOrderSection.Design = "DesignFour";
                }
                else
                {
                    preOrderSection.Design = "DesignFour";
                    preOrderSection.ViewOrder = 0;
                }

                loadPreOrderProducts(preOrderSection);

                if (preOrderSection.ProductList.Any())
                {
                    models.Add(preOrderSection);

                    models = models.OrderBy(a => a.ViewOrder).ToList();
                }

                return View(models);
            }
            catch
            {
                return View(models);
            }
        }

        private void loadPreOrderProducts(HomeSectionListViewModel model)
        {
            var models = new List<ProductShowViewModel>();
            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var products = _productService.GetAll().Where(p => (p.ReleaseDate >= DateTime.Now && p.IsPreorder == true) && p.Status == Status.Accepted && p.IsDeleted == false).OrderByDescending(a => a.ReleaseDate).Take(9);
            if (products.Any())
            {
                foreach (var productItem in products)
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

            model.ProductList.AddRange(models);
        }

        public IActionResult ShowPreOrder()
        {
            var models = new List<ProductShowViewModel>();
            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var products = _productService.GetAll().Where(p => (p.ReleaseDate >= DateTime.Now && p.IsPreorder == true) && p.Status == Status.Accepted && p.IsDeleted == false).OrderByDescending(a => a.ReleaseDate).Take(9);
            if (products.Any())
            {
                foreach (var productItem in products)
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

            return View(models);
        }

        public IActionResult ShowTopSellers()
        {
            var models = new List<ProductShowViewModel>();
            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var orderItem = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson && a.OrderStatus == OrderStatus.Paid).GroupBy(a => a.ProductUserId).Select(x => new { x.Key, Count = x.Count() }).OrderByDescending(a => a.Count);
            if (orderItem.Any())
            {
                var productUser = _productUserService.GetAll();
                productUser = productUser.Join(orderItem, a => a.Id, b => b.Key, (first, second) => first);
                var productIdList = productUser.GroupBy(a => a.ProductId).Select(x => new { x.Key, Count = x.Count() }).OrderByDescending(a => a.Count);
                var products = _productService.GetAll().Where(a => a.Status == Status.Accepted && a.IsDeleted == false);
                products = products.Join(productIdList, a => a.Id, b => b.Key, (first, second) => first).Take(8);
                if (products.Any())
                {
                    foreach (var productItem in products)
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
            }
            return View(models);
        }

        public IActionResult ShowBlogs()
        {
            var models = new List<BlogListViewModel>();

            var blogList = _blogService.GetAll().Where(a => a.IsDeleted == false).OrderByDescending(a => a.CreatedDate).Take(3).AsQueryable();
            if (blogList.Any())
            {
                models = Mapper.Map<List<BlogListViewModel>>(blogList);
                foreach (var item in models)
                    getBlogCoverImage(item);
            }

            return View(models);
        }

        public IActionResult GetMenu()
        {
            var models = getCategoryList();

            return View(models);
        }

        public IActionResult GetMobileMenu()
        {
            var models = getCategoryList();

            return View(models);
        }

        public IActionResult AccessDenied(string returnUri)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                return LocalRedirect(returnUri);
            else
                return View(model: returnUri);
        }

        [Route("service-unavailable")]
        public IActionResult ServiceUnavailable()
        {
            var siteStatus = _entityHelper.GetSiteStatus();

            if (siteStatus.Result == true)
                return View();
            else
                return RedirectToAction("Index", "Home", new { Area = "" });
        }

        [Route("WMTE57F2547.HTML")]
        public IActionResult WebmoneyVerification()
        {
            return View();
        }
        #endregion

        #region Error
        [Route("/error/404")]
        public IActionResult PageNotFound()
        {
            string originalPath = "unknown";
            if (HttpContext.Items.ContainsKey("originalPath"))
            {
                originalPath = HttpContext.Items["originalPath"] as string;
            }
            return View();
        }
        #endregion

        #region Modal
        [HttpPost]
        public IActionResult ModalPattern(ModalViewModel model)
        {
            return View(model);
        }

        [HttpPost]
        public IActionResult LoginModalPattern(ModalViewModel model)
        {
            return View(model);
        }

        [HttpPost]
        public IActionResult YoutubeModalPattern(ModalViewModel model)
        {
            return View(model);
        }

        [HttpPost]
        public IActionResult ActivationModalPattern(ModalViewModel model)
        {
            return View(model);
        }
        #endregion

        #region Currency
        public IActionResult GetCurrencyList()
        {
            var model = new CurrencyViewModel();
            loadListOfModel(model);
            return View(model);
        }

        private void loadListOfModel(CurrencyViewModel model)
        {
            string currencyCookieValue = Request.Cookies[Encrypt("currency")];
            currencyCookieValue = Decrypt(currencyCookieValue, false);
            foreach (Currency item in Enum.GetValues(typeof(Currency)))
                model.CurrencyList.Add(new SelectListItem { Text = Enum.GetName(typeof(Currency), item), Value = item.ToString() });

            model.CurrentCurrency = currencyCookieValue;

            setCurrencyText(model);
        }

        private void setCurrencyText(CurrencyViewModel model)
        {
            foreach (var item in model.CurrencyList)
            {
                if (item.Value == "USD")
                {
                    item.Text = "US Dollar (USD $)";
                }
                else if (item.Value == "EUR")
                {
                    item.Text = "Euro (EUR €)";
                }
                else if (item.Value == "GBP")
                {
                    item.Text = "Pound (GBP £)";
                }
                else if (item.Value == "IQD")
                {
                    item.Text = "Iraqi Dinar (IQD ع.د)";
                }
                else if (item.Value == "RUB")
                {
                    item.Text = "Russia Ruble (RUB ₽)";
                }
                else if (item.Value == "INR")
                {
                    item.Text = "India Rupee (INR ₹)";
                }
                else if (item.Value == "TL")
                {
                    item.Text = "Turkish Lira (TL ₺)";
                }
                else if (item.Value == "AED")
                {
                    item.Text = "Emirates Dirham (AED د.إ)";
                }
                else if (item.Value == "SAR")
                {
                    item.Text = "Saudi Riyal (SAR ﷼)";
                }
                else if (item.Value == "KWD")
                {
                    item.Text = "Kuwaiti dinar (KWD د.ك)";
                }
            }
        }

        private void firstTimeSetCurrencyCookie()
        {
            string currencyCookieValue = Request.Cookies[Encrypt("currency")];
            if (string.IsNullOrEmpty(currencyCookieValue))
            {
                var cookieOption = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(5),
                    Path = "/",
                    HttpOnly = false,
                    IsEssential = true,
                };

                Response.Cookies.Append(Encrypt("currency"), Encrypt("USD"), cookieOption);
            }
        }

        [HttpPost]
        public IActionResult UpdateCurrencyCookieValue(string currencyValue)
        {
            string currencyCookieValue = Request.Cookies[Encrypt("currency")];
            if (!string.IsNullOrEmpty(currencyCookieValue))
            {
                currencyCookieValue = Decrypt(currencyCookieValue, false);
                Currency fromCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                Currency toCurrency = _entityHelper.GetCurrencyByString(currencyValue);

                var currencyExchange = _entityHelper.CurrencyExchange(fromCurrency, toCurrency);
                if (currencyExchange != null)
                {
                    if (currencyCookieValue != currencyValue)
                    {
                        Response.Cookies.Delete(Encrypt("currency"));
                        setSiteSettingCookie(currencyValue, "currency");
                        return Json(new { success = true });
                    }
                    else
                        return Json(new { success = false, message = BaseResource.CurrencyNotFound });
                }
                else
                    return Json(new { success = false, message = BaseResource.CurrencyNotFound });
            }
            else
            {
                setSiteSettingCookie(currencyValue, "currency");
                return Json(new { success = true });
            }
        }
        #endregion

        #region Language
        private void checkOldUserLanguageCookieValue()
        {
            string languageCookieValue = Request.Cookies[Encrypt("userlanguage")];
            string updateLanguageCookieValue = Request.Cookies[Encrypt("userlanguageupdatenewversion")];

            if (!string.IsNullOrEmpty(languageCookieValue) && string.IsNullOrEmpty(updateLanguageCookieValue))
            {
                addCurrentCulture("en");
                Response.Cookies.Delete(Encrypt("userlanguage"));
                addLanguageCookieValue("userlanguage", "en");
                addLanguageCookieValue("userlanguageupdatenewversion", "coockieLanguageHasUpdated", true);
            }
            else if (string.IsNullOrEmpty(languageCookieValue))
                addLanguageCookieValue("userlanguageupdatenewversion", "coockieLanguageHasUpdated", true);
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

        private void addLanguageCookieValue(string cookieName, string value, bool isRemember = false)
        {
            var cookieOption = new CookieOptions
            {
                Expires = isRemember == true ? DateTime.Now.AddMonths(1) : DateTime.Now.AddDays(5),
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

        #region Light Mode
        private void firstTimeSetLightModeCookie()
        {
            string lightModeCookieValue = Request.Cookies[Encrypt("lightMode")];
            if (string.IsNullOrEmpty(lightModeCookieValue))
            {
                var cookieOption = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(5),
                    Path = "/",
                    HttpOnly = false,
                    IsEssential = true,
                };

                Response.Cookies.Append(Encrypt("lightMode"), Encrypt("dark"), cookieOption);
            }
        }

        [HttpPost]
        public IActionResult UpdateModeCookieValue(string value)
        {
            string modeCookieValue = Request.Cookies[Encrypt("lightMode")];
            if (!string.IsNullOrEmpty(modeCookieValue))
            {
                Response.Cookies.Delete(Encrypt("lightMode"));
                setSiteSettingCookie(value, "lightMode");
                return Json(new { success = true });
            }
            else
            {
                setSiteSettingCookie(value, "lightMode");
                return Json(new { success = true });
            }
        }
        #endregion

        #region Other Function
        private void checkIsFavorite(string favoriteCookieValue, ProductShowViewModel currentProduct)
        {
            bool isFavorite = _entityHelper.IsFavorite(favoriteCookieValue, currentProduct.Code.ToString());
            if (isFavorite)
                currentProduct.IsFavorite = true;
        }

        private void getProductCoverImage(ProductShowViewModel currentProduct)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentProduct.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
            {
                currentProduct.Document = Mapper.Map<DocumentViewModel>(defaultDocument);
                currentProduct.CoverName = defaultDocument.FileName;
            }
        }

        private void getBlogCoverImage(BlogListViewModel currentBlog)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentBlog.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentBlog.Document = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private void getSliderImage(SliderListViewModel currentSlider)
        {
            var webDocument = _entityHelper.GetProductDocument(currentSlider.Id, DocumentType.SliderWebViewImage);
            if (webDocument != null)
                currentSlider.WebViewImage = Mapper.Map<DocumentViewModel>(webDocument);

            var mobileDocument = _entityHelper.GetProductDocument(currentSlider.Id, DocumentType.SliderMobileViewImage);
            if (mobileDocument != null)
                currentSlider.MobileViewImage = Mapper.Map<DocumentViewModel>(mobileDocument);
        }

        private void loadSliderProduct(SliderListViewModel currentSlider)
        {
            var product = _productService.GetById((Guid)currentSlider.ProductId);
            if (product != null)
            {
                currentSlider.ProductEnglishTitle = product.EnglishTitle;
                currentSlider.ProductCode = product.Code;
            }
        }

        private void setSiteSettingCookie(string value, string cookieName, bool encryptValue = true)
        {
            value = encryptValue ? Encrypt(value) : value;
            var cookieOption = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(5),
                Path = "/",
                HttpOnly = false,
                IsEssential = true,
            };

            Response.Cookies.Append(Encrypt(cookieName), value, cookieOption);
        }

        private List<CategoryJsTreeViewModel> getCategoryList()
        {
            var models = new List<CategoryJsTreeViewModel>();

            var content = _categoryHelper.GetCategoryDocument();
            if (content != null)
            {
                var sectionList = content.Root.Elements("menu").Select(a => new CategoryJsTreeViewModel()
                {
                    id = (Guid)a.Element("id"),
                    text = System.Web.HttpUtility.HtmlDecode(a.Element("text").Value.ToString()),
                    code = (int)a.Element("code"),
                    type = a.Element("type").Value,
                    children = a.Elements("submenu").Select(b => new CategoryJsTreeViewModel()
                    {
                        id = (Guid)b.Element("id"),
                        text = System.Web.HttpUtility.HtmlDecode(b.Element("text").Value.ToString()),
                        code = (int)b.Element("code"),
                        type = b.Element("type").Value,
                        children = b.Elements("subcategory").Select(c => new CategoryJsTreeViewModel()
                        {
                            id = (Guid)c.Element("id"),
                            text = System.Web.HttpUtility.HtmlDecode(c.Element("text").Value.ToString()),
                            code = (int)c.Element("code"),
                            type = c.Element("type").Value,
                        }).ToList()
                    }).ToList()
                }).ToList();

                models = sectionList;
            }

            return models;
        }
        #endregion
    }
}