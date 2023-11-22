using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using System.Xml.Linq;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Balance;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.Resource.Resource.EndUser.LoginPage;
using DGS.Resource.Resource.EndUser.RegisterPage;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.HttpHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using DGS.UI.Helper.SiteMap;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Commudity;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace DGS.UI.Controllers.Setting
{
    [SetLanguage]
    public class AccountController : BaseController
    {
        private IUserService _userService;
        private IUserTokenService _userTokenService;
        private IUserBlockHistoryService _userBlockHistoryService;
        private IEmailSender _emailSender;
        private ICountryService _countryService;
        private IUserAddressService _userAddressService;
        private IUserLoginActivityService _userLoginActivityService;
        private IViewRenderServices _viewRenderServices;
        private readonly IOptions<AppSettings> _settings;
        private IEntityHelper _entityHelper;
        private IUserEmailConfirmCodeService _userEmailConfirmCodeService;
        private IClientIP _clientIP;
        private IUserHub _userHub;
        private ISiteMapHelper _siteMapHelper;
        private readonly IWebHostEnvironment _environment;
        private IHttpContextAccessor _httpContextAccessor;
        private IUnitOfWork _uow;

        public AccountController(
            IUserService userService,
            IUserTokenService userTokenService,
            IUserBlockHistoryService userBlockHistoryService,
            IEmailSender emailSender,
            ICountryService countryService,
            IUserAddressService userAddressService,
            IUserLoginActivityService userLoginActivityService,
            IOptions<AppSettings> settings,
            IHttpContextAccessor httpContextAccessor,
            IViewRenderServices viewRenderServices,
            IEntityHelper entityHelper,
            IUserEmailConfirmCodeService userEmailConfirmCodeService,
            IClientIP clientIP,
            IUserHub userHub,
            ISiteMapHelper siteMapHelper,
            IWebHostEnvironment environment,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _userTokenService = userTokenService;
            _userBlockHistoryService = userBlockHistoryService;
            _emailSender = emailSender;
            _countryService = countryService;
            _userAddressService = userAddressService;
            _userLoginActivityService = userLoginActivityService;
            _viewRenderServices = viewRenderServices;
            _settings = settings;
            _entityHelper = entityHelper;
            _userEmailConfirmCodeService = userEmailConfirmCodeService;
            _clientIP = clientIP;
            _userHub = userHub;
            _siteMapHelper = siteMapHelper;
            _environment = environment;
            _httpContextAccessor = httpContextAccessor;
            _uow = uow;
        }

        #region Login
        [SiteSetting]
        public IActionResult Login(string returnUri)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                return RedirectToAction("Index", "Home");
            else
            {
                var model = new LoginViewModel();
                string reCaptchClientKey = _settings.Value.GoogleReCaptchaKey.ClientKey;
                model.GoogleRecaptchaResponse = reCaptchClientKey;
                if (!string.IsNullOrEmpty(returnUri) && returnUri != "undefined")
                    model.ReturnUri = returnUri;

                return View(model);
            }
        }

        [HttpPost]
        [SiteSetting]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userService.GetAll().Where(a => a.Email == model.Email && (a.UserType != UserType.Admin)).FirstOrDefaultAsync();
                if (user != null)
                {
                    if (!user.IsSuspended)
                    {
                        if (user.IsConfirmed)
                        {
                            string coockieName = "towFactor_" + user.UserName;
                            string towFactorCookieValue = _entityHelper.GetCookiesValue(HttpContext, coockieName);
                            if (towFactorCookieValue == string.Empty)
                            {
                                return Json(new { success = true, isTwoFactor = true, userId = user.Id, returnUri = model.ReturnUri });
                            }
                            else
                            {
                                setUserLoginValue(user);

                                if (!string.IsNullOrEmpty(model.ReturnUri) && Url.IsLocalUrl(model.ReturnUri))
                                    return Json(new { success = true, message = LoginPageResource.WelcomeLogin, returnUri = model.ReturnUri });
                                else
                                    return Json(new { success = true, message = LoginPageResource.WelcomeLogin, returnUri = "/" });
                            }
                        }
                        else
                        {
                            ExpirCookie(HttpContext, "towFactor_" + user.UserName);
                            return Json(new { success = true, isTwoFactor = true, userId = user.Id, returnUri = model.ReturnUri });
                        }
                    }
                    else
                        return Json(new { success = false, message = LoginPageResource.SuspendedAccount });
                }
                else if (user == null)
                {
                    var adminUser = await _userService.GetAll().Where(a => a.Email == model.Email && (a.UserType == UserType.Admin)).FirstOrDefaultAsync();
                    if (adminUser == null)
                    {
                        int newUserCode = await setUserCode();

                        if (newUserCode == 0 || newUserCode == 1)
                            return Json(new { success = false, message = BaseResource.AnErrorOccurred });

                        var userName = newUserCreateUserName(model);

                        var newUser = new User
                        {
                            Id = Guid.NewGuid(),
                            Code = newUserCode,
                            Email = model.Email,
                            UserName = userName,
                            EnglishName = userName,
                            UserType = UserType.Customer,
                            CreatedDate = DateTime.Now,
                            IsConfirmed = false,
                            IsVerified = false
                        };

                        _userService.Add(newUser);
                        _uow.Save();

                        updateSearchPanel(newUser.Id, newUser.Email, newUser.Code);
                        setUserLoginValue(newUser);

                        if (!string.IsNullOrEmpty(model.ReturnUri) && Url.IsLocalUrl(model.ReturnUri))
                            return Json(new { success = true, message = LoginPageResource.WelcomeLogin, returnUri = model.ReturnUri });
                        else
                            return Json(new { success = true, message = LoginPageResource.WelcomeLogin, returnUri = "/" });
                    }
                    else
                        return Json(new { success = false, message = LoginPageResource.WrongLoginInformation });
                }
                else
                    return Json(new { success = false, message = LoginPageResource.WrongLoginInformation });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void setUserLoginValue(User user)
        {
            SetAuthoCookies(user);
            addGuestUserValueCartToLoginedUser(HttpContext, "GuestUser", user.UserName);
            addAllUsedCartCouponCookieToLoginedUser(HttpContext, "GuestUser_AllCoupon", user.UserName);
            addProductUsedCartCouponCookieToLoginedUser(HttpContext, user.UserName);
        }

        private string newUserCreateUserName(LoginViewModel model)
        {
            var splitedEmail = model.Email.Split("@");
            var userName = splitedEmail[0];
            if (string.IsNullOrEmpty(userName))
            {
                userName = generateNewUserName();
                bool existUserName = checkUserName(userName);
                while (existUserName)
                {
                    userName = generateNewUserName();
                    existUserName = checkUserName(userName);
                }
            }
            else
            {
                bool existUserName = checkUserName(userName);

                if (existUserName || userName == null)
                {
                    var additionUserName = generateAdditionUserName();

                    while (string.IsNullOrEmpty(additionUserName))
                        additionUserName = generateAdditionUserName();

                    userName = userName + "_" + additionUserName;
                }
            }

            return userName;
        }

        public IActionResult CheckUserLogined()
        {
            var model = new CheckUserLoginedViewModel();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                model.IsLogin = true;
                model.Email = user.Email;
                model.UserType = user.UserType;
            }

            var lightModeValue = loadLightModeCookie();
            if (string.IsNullOrEmpty(lightModeValue) || lightModeValue == "dark")
                model.IsLightMode = false;
            else
                model.IsLightMode = true;

            var currentCulture = _entityHelper.GetCurrentCulture();

            if (!string.IsNullOrEmpty(currentCulture) && (currentCulture == "en" || currentCulture == "ku" || currentCulture == "ar" || currentCulture == "ru"))
                model.CurrentCulture = currentCulture;
            else
                model.CurrentCulture = "en";

            return View(model);
        }

        public IActionResult CheckMobileUserLogined()
        {
            var model = new CheckUserLoginedViewModel();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                model.IsLogin = true;
                model.Email = user.Email;
                model.UserType = user.UserType;
            }

            var lightModeValue = loadLightModeCookie();
            if (string.IsNullOrEmpty(lightModeValue) || lightModeValue == "dark")
                model.IsLightMode = false;
            else
                model.IsLightMode = true;

            var currentCulture = _entityHelper.GetCurrentCulture();

            if (!string.IsNullOrEmpty(currentCulture) && (currentCulture == "en" || currentCulture == "ku" || currentCulture == "ar" || currentCulture == "ru"))
                model.CurrentCulture = currentCulture;
            else
                model.CurrentCulture = "en";

            return View(model);
        }

        public IActionResult SignOut()
        {
            updateUserLoginActivity();
            ExpirCookie(HttpContext, "uS");
            ExpirCookie(HttpContext, "uL");
            ExpirCookie(HttpContext, "uT");
            ExpirCookie(HttpContext, "GuestUser");
            ExpirCookie(HttpContext, "GuestUser_AllCoupon");

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult SignOutSuspendedUser()
        {
            ExpirCookie(HttpContext, "uS");
            ExpirCookie(HttpContext, "uL");
            ExpirCookie(HttpContext, "uT");
            ExpirCookie(HttpContext, "GuestUser");
            ExpirCookie(HttpContext, "GuestUser_AllCoupon");
            return Json(new { success = true });
        }

        public IActionResult Dashboard()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                if (user.UserType == UserType.Customer)
                {
                    return RedirectToAction("Index", "Management", routeValues: new { Area = "Customer" });
                }
                else
                {
                    return RedirectToAction("Index", "Management", routeValues: new { Area = "Admin" });
                }
            }
            return RedirectToAction("Index", "Home");
        }

        [Route("login/admin/KlDiQ9XY3ZIP8zAGCsS8ruN2uKjIaIargX")]
        public IActionResult AdminSignIn()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                return RedirectToAction("Index", "Home");
            else
                return View();
        }

        public IActionResult LoginAdmin()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                return RedirectToAction("Index", "Home");
            else
            {
                var model = new AdminLoginViewModel();
                string reCaptchClientKey = _settings.Value.GoogleReCaptchaKey.ClientKey;
                model.GoogleRecaptchaResponse = reCaptchClientKey;
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> LoginAdmin(AdminLoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userService.GetAll().Where(a => (a.Email == model.Email || a.UserName == model.Email) && (a.IsConfirmed == true) && (a.UserType == UserType.Admin || a.UserType == UserType.SubAdmin)).FirstOrDefaultAsync();
                if (user != null)
                {
                    if (!user.IsSuspended)
                    {
                        string encryptPassword = Encrypt(model.Password);
                        if (encryptPassword == user.Password)
                        {
                            string coockieName = "towFactor_" + user.UserName;
                            string towFactorCookieValue = _entityHelper.GetCookiesValue(HttpContext, coockieName);

                            if (user.TwoFactorEnabled && towFactorCookieValue == string.Empty)
                            {
                                string returnUri = string.Empty;

                                if (!string.IsNullOrEmpty(model.ReturnUri) && Url.IsLocalUrl(model.ReturnUri))
                                    returnUri = model.ReturnUri;
                                else
                                    returnUri = "/dashboard";

                                return Json(new { success = true, isTwoFactor = true, userId = user.Id, returnUri });
                            }
                            else
                            {
                                SetAuthoCookies(user);
                                if (!string.IsNullOrEmpty(model.ReturnUri) && Url.IsLocalUrl(model.ReturnUri))
                                    return Json(new { success = true, message = LoginPageResource.WelcomeLogin, returnUri = model.ReturnUri });
                                else
                                    return Json(new { success = true, message = LoginPageResource.WelcomeLogin, returnUri = "/dashboard" });
                            }
                        }
                        else
                            return Json(new { success = false, message = LoginPageResource.WrongLoginInformation });
                    }
                    else
                        return Json(new { success = false, message = LoginPageResource.SuspendedAccount });
                }
                else
                    return Json(new { success = false, message = LoginPageResource.WrongLoginInformation });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult VerifyAccount(Guid id, string returnUri)
        {
            var currentUser = _userService.GetById(CurrentUser.UserId);
            if (currentUser != null)
                return RedirectToAction("Index", "Home");
            else
            {
                var user = _userService.GetById(id);
                if (user != null)
                {
                    var model = new LoginVerifyAccountViewModel();
                    model.Id = user.Id;
                    model.ReturnUri = returnUri;
                    setVerifyAccountEmail(user.Email, user.UserName, user.Id);
                    _uow.Save();
                    return View(model);
                }
                else
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
            }
        }

        [HttpPost]
        public IActionResult VerifyAccount(LoginVerifyAccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.GetById(model.Id);
                if (user != null)
                {
                    var verificationCode = Encrypt(model.VerificationCode);
                    var emailConfirm = _userEmailConfirmCodeService.GetAll().Where(a => a.UserId == model.Id && a.Code == verificationCode).FirstOrDefault();
                    if (emailConfirm != null)
                    {
                        if (emailConfirm.ExpiryDate >= DateTime.UtcNow && emailConfirm.IsUsed == false)
                        {
                            if (model.TrustDevice)
                                setTrustDeviceCookies(user.UserName);

                            user.NumberOfAttempt = 0;
                            if (user.IsConfirmed == false)
                                user.IsConfirmed = true;

                            emailConfirm.IsUsed = true;
                            setUserLoginValue(user);
                            _uow.Save();

                            if (!string.IsNullOrEmpty(model.ReturnUri) && Url.IsLocalUrl(model.ReturnUri))
                                return Json(new { success = true, message = LoginPageResource.WelcomeLogin, returnUri = model.ReturnUri });
                            else
                                return Json(new { success = true, message = LoginPageResource.WelcomeLogin, returnUri = "/" });
                        }
                        else
                            return Json(new { success = false, message = BaseResource.EnterVerificationCodeErrorMessage });
                    }
                    else
                    {
                        user.NumberOfAttempt = user.NumberOfAttempt + 1;
                        if (user.NumberOfAttempt >= 5)
                        {
                            user.IsSuspended = true;
                            user.NumberOfAttempt = 0;

                            var userBlockHistory = new UserBlockHistory
                            {
                                Id = Guid.NewGuid(),
                                UserId = user.Id,
                                BockReason = "Number of attempts for verify account exceeded",
                                CreatedDate = DateTime.Now,
                            };

                            _userBlockHistoryService.Add(userBlockHistory);

                            _userHub.SignOutUser(user.Id.ToString());
                        }

                        _uow.Save();
                        return Json(new { success = false, message = BaseResource.EnterVerificationCodeErrorMessage });
                    }
                }
                else
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [HttpPost]
        public IActionResult ResendVerificationCode(Guid userId)
        {
            var user = _userService.GetById(userId);
            if (user != null)
            {
                setVerifyAccountEmail(user.Email, user.UserName, user.Id);
                _uow.Save();
                return Json(new { success = true, message = BalanceResource.ConfirmYourEmail });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }
        #endregion

        #region Register
        [SiteSetting]
        public IActionResult Register()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [SiteSetting]
        public IActionResult Register(RegisterViewModel model)
        {
            return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        private void updateSearchPanel(Guid id, string email, int code)
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\searchPanel.xml";

            if (!System.IO.File.Exists(filePath))
            {
                var nodes = _siteMapHelper.GetPanelSearch();
                _siteMapHelper.SetPanelSearchDocument(nodes);
            }
            else
            {
                var content = _siteMapHelper.GetSearchPanelDocument();
                if (content != null)
                {
                    XElement urlElement = new XElement(
                    "url",
                    new XElement(
                        "loc",
                        Uri.EscapeUriString("/Admin/User/Edit/" + id)),
                    new XElement(
                        "title",
                        email + " - user"),
                    new XElement(
                        "modalTitle",
                        "User Details"),
                    new XElement(
                        "modalSize",
                        "xl"),
                    new XElement(
                        "modalId",
                        "updateUserModal"),
                    new XElement(
                        "id",
                        id.ToString()),
                    new XElement(
                        "code",
                        code.ToString()));

                    content.Root.Add(urlElement);

                    if (!Directory.Exists(siteMapFolder))
                        Directory.CreateDirectory(siteMapFolder);

                    byte[] output = Encoding.UTF8.GetBytes(content.Root.ToString());

                    FileStream fileStream = System.IO.File.Create($"{siteMapFolder}\\searchPanel.xml");
                    fileStream.Write(output, 0, output.Length);
                    fileStream.Close();
                }
            }
        }

        private async Task sendRegisterConfirmEmail(RegisterViewModel register, User obj)
        {
            var token = string.Empty;
            token = generateJWTToken(obj.Id, UserTokenType.EmailConfirmation);

            var userToken = _userTokenService.GetToken(token);

            while (userToken != null)
                token = generateJWTToken(obj.Id, UserTokenType.EmailConfirmation);

            var newUserToken = new UserToken
            {
                Id = Guid.NewGuid(),
                Token = token,
                CreatedDate = DateTime.Now,
                IsUsed = false,
                UserId = obj.Id,
                UserTokenType = UserTokenType.EmailConfirmation
            };

            _userTokenService.Add(newUserToken);

            var callBackUrl = Url.Action("ConfirmEmail", "Account", values: new { token = token }, protocol: Request.Scheme);
            var model = new RegisterConfirmEmailViewModel
            {
                Name = obj.UserName,
                ConfirmPageLink = callBackUrl
            };

            var viewHtml = _viewRenderServices.RenderToStringAsync("RegisterConfirmEmail", model);
            await _emailSender.SendEmailAsync(obj.Email, RegisterPageResource.ConfirmationEmailMessage, viewHtml.Result, null);
        }

        [SiteSetting]
        public IActionResult ConfirmEmail(string token)
        {
            var loginUser = _userService.GetById(CurrentUser.UserId);
            if (loginUser != null)
                return RedirectToAction("Index", "Home");

            var model = new ConfirmEmailViewModel();

            var userToken = _userTokenService.GetToken(token);
            if (userToken != null && userToken.IsUsed == false && userToken.UserTokenType == UserTokenType.EmailConfirmation)
            {
                userToken.IsUsed = true;

                var jwtSecret = _settings.Value.JWTSecret;

                var jsona_res = JsonConvert.DeserializeObject<dynamic>(Jose.JWT.Decode(token, Encoding.ASCII.GetBytes(jwtSecret.UserSecret)));

                var userId = (Guid)jsona_res.userId;
                var user = _userService.GetById(userId);

                if (user != null && user.Id == userToken.UserId && user.IsConfirmed == false)
                {
                    user.IsConfirmed = true;
                    model.UserName = user.UserName;
                    model.Message = RegisterPageResource.EmailConfirmedSuccess;
                    model.IsValid = true;
                }
                else
                {
                    model.IsValid = false;
                    model.Message = RegisterPageResource.ExpiredLink;
                }

                _uow.Save();
            }
            else
            {
                model.IsValid = false;
                model.Message = RegisterPageResource.ExpiredLink;
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult GetMobileCode(Guid id)
        {
            var country = _countryService.GetById(id);
            if (country != null)
                return Json(new { success = true, code = country.CountryCode });
            else
                return Json(new { success = true, code = 0 });
        }

        private async Task setUserCode(RegisterViewModel model)
        {
            var existCode = _userService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _userService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var userCode = await _userService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (userCode != null)
                {
                    code += 1;
                    userCode = await _userService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 1;
        }

        private async Task<int> setUserCode()
        {
            var existCode = _userService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _userService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var userCode = await _userService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (userCode != null)
                {
                    code += 1;
                    userCode = await _userService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                return code;
            }
            else
                return 1;
        }

        public IActionResult AddUserMobile()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<AddUserMobileViewModel>(user);

                var defaultAddress = _userAddressService.GetAll().Where(a => a.IsDefault == true && a.UserId == user.Id && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
                if (defaultAddress != null)
                    model.CountryId = defaultAddress.CountryId;

                laodCountries(model);
                return View(model);
            }
            else
                return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        public IActionResult AddUserMobile(AddUserMobileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existMobile = _userService.GetAll().Where(a => a.Mobile == model.Mobile).FirstOrDefault();
                if (existMobile != null)
                    return Json(new { success = false, message = UserResource.DuplicateMobile });

                var obj = _userService.GetById(model.Id);

                Mapper.Map(model, obj);

                var country = _countryService.GetById(model.CountryId);
                if (country != null)
                    obj.MobileCode = "+" + country.CountryCode;

                addUserDefaultAddress(model.CountryId, obj.Id);
                _uow.Save();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult AddUserAddress()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<AddUserAddressViewModel>(user);

                if (!string.IsNullOrEmpty(model.Mobile))
                    model.CurrentMobile = model.Mobile;

                loadDefaultAddress(user, model);
                laodCountries(model);
                return View(model);
            }
            else
                return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        public IActionResult AddUserAddress(AddUserAddressViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existMobile = _userService.GetAll().Where(a => a.Mobile == model.Mobile).FirstOrDefault();
                if (existMobile != null && existMobile.Mobile != model.CurrentMobile)
                    return Json(new { success = false, message = UserResource.DuplicateMobile });

                var obj = _userService.GetById(model.Id);

                Mapper.Map(model, obj);

                var country = _countryService.GetById(model.CountryId);
                if (country != null)
                    obj.MobileCode = "+" + country.CountryCode;

                addUserDefaultAddress(model.CountryId, obj.Id, model.UserAddress);
                _uow.Save();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void loadDefaultAddress(User user, AddUserAddressViewModel model)
        {
            var defaultAddress = _userAddressService.GetAll().Where(a => a.IsDefault == true && a.UserId == user.Id && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (defaultAddress != null)
            {
                model.UserAddress = Mapper.Map<CartUserAddressViewModel>(defaultAddress);
                model.CountryId = defaultAddress.CountryId;
                model.UserAddress.Id = defaultAddress.Id;
            }
            else
                model.UserAddress = new CartUserAddressViewModel();
        }

        private void laodCountries(AddUserMobileViewModel model)
        {
            var countries = _countryService.GetAll().OrderBy(a => a.Title).AsEnumerable();
            model.CountryList = countries.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private void laodCountries(AddUserAddressViewModel model)
        {
            var countries = _countryService.GetAll().OrderBy(a => a.Title).AsEnumerable();
            model.CountryList = countries.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private void addUserDefaultAddress(Guid countryId, Guid userId)
        {
            var defaultAddress = _userAddressService.GetAll().Where(a => a.IsDefault == true && a.UserId == userId && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (defaultAddress != null)
                defaultAddress.CountryId = countryId;
            else
            {
                var obj = new UserAddress
                {
                    Id = Guid.NewGuid(),
                    CountryId = countryId,
                    UserId = userId,
                    AddressType = AddressType.DefaultAddress,
                    IsDefault = true,
                    CreatedDate = DateTime.Now
                };

                _userAddressService.Add(obj);
            }
        }

        private void addUserDefaultAddress(Guid countryId, Guid userId, CartUserAddressViewModel model)
        {
            var defaultAddress = _userAddressService.GetAll().Where(a => a.IsDefault == true && a.UserId == userId && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (defaultAddress != null)
            {
                Mapper.Map(model, defaultAddress);
                defaultAddress.CountryId = countryId;
                defaultAddress.IsDefault = true;
            }
            else
            {
                var obj = new UserAddress
                {
                    Id = Guid.NewGuid(),
                    CountryId = countryId,
                    ZipCode = model.ZipCode,
                    City = model.City,
                    HouseNumber = model.HouseNumber,
                    Street = model.Street,
                    State = model.State,
                    UserId = userId,
                    AddressType = AddressType.DefaultAddress,
                    IsDefault = true,
                    CreatedDate = DateTime.Now
                };

                _userAddressService.Add(obj);
            }
        }
        #endregion

        #region Reset Password
        [SiteSetting]
        public IActionResult ForgotPassword()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [SiteSetting]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        [SiteSetting]
        public IActionResult Reset(string token)
        {
            return RedirectToAction("Index", "Home");
        }

        public IActionResult ResetPassword(string token)
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        private void sendResetPaswsordEmail(User user)
        {
            var token = string.Empty;
            token = generateJWTToken(user.Id, UserTokenType.ResetPassword);

            var userToken = _userTokenService.GetToken(token);

            while (userToken != null)
                token = generateJWTToken(user.Id, UserTokenType.EmailConfirmation);

            var newUserToken = new UserToken
            {
                Id = Guid.NewGuid(),
                Token = token,
                CreatedDate = DateTime.Now,
                ExpiryDate = DateTime.Now.ToLocalTime().AddMinutes(5),
                IsUsed = false,
                UserId = user.Id,
                UserTokenType = UserTokenType.ResetPassword
            };

            _userTokenService.Add(newUserToken);

            var callBackUrl = Url.Action("Reset", "Account", values: new { token = token }, protocol: Request.Scheme);
            var model = new ResetPasswordEmailViewModel
            {
                Name = user.UserName,
                ResetPasswordPageLink = callBackUrl
            };

            var viewHtml = _viewRenderServices.RenderToStringAsync("ResetPasswordEmail", model);
            _emailSender.SendEmailAsync(user.Email, RegisterPageResource.PasswordResetEmailMessage, viewHtml.Result, null);
        }
        #endregion

        #region Other Function
        public bool checkUserName(string username)
        {
            bool existUserName = false;

            var userNameExist = _userService.GetAll().Where(a => a.UserName == username).SingleOrDefault();
            if (userNameExist != null)
                existUserName = true;

            return existUserName;
        }

        public bool checkEmail(string email)
        {
            bool existEmail = false;

            var emailExist = _userService.GetAll().Where(a => a.Email == email).SingleOrDefault();
            if (emailExist != null)
                existEmail = true;

            return existEmail;
        }

        private void SetAuthoCookies(User user)
        {
            addUserLoginActivity(user);
            SetCookie("uS", "DGS_UserIsLogined", true, true);
            SetCookie("uL", user.UserName, true, true);
            SetCookie("uT", user.UserType.ToString(), true, true);
        }

        private void setTrustDeviceCookies(string userName)
        {
            string coockieName = "towFactor_" + userName;
            SetCookie(coockieName, "TrustDevice", true, true);
        }

        private void addGuestUserValueCartToLoginedUser(HttpContext context, string cookieName, string userName)
        {
            cookieName = Encrypt(cookieName);
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                string cartValue = context.Request.Cookies[cookieName].ToString();
                if (!string.IsNullOrEmpty(cartValue))
                {
                    cartValue = Decrypt(cartValue, false);
                    AddCartCookies(HttpContext, userName, cartValue);
                }
            }
        }

        private void addAllUsedCartCouponCookieToLoginedUser(HttpContext context, string cookieName, string userName)
        {
            cookieName = Encrypt(cookieName);
            if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
            {
                string cartValue = context.Request.Cookies[cookieName].ToString();
                if (!string.IsNullOrEmpty(cartValue))
                {
                    cartValue = Decrypt(cartValue, false);

                    var newCookieName = userName + "_AllCoupon";
                    SetCookie(newCookieName, cartValue);
                    ExpirCookie(HttpContext, "GuestUser_AllCoupon");
                }
            }
        }

        private void addProductUsedCartCouponCookieToLoginedUser(HttpContext context, string userName)
        {
            var model = new List<string>();

            var allCookie = context.Request.Cookies.Keys.ToList();
            if (allCookie.Any())
            {
                foreach (var cookieItem in allCookie)
                {
                    try
                    {
                        var decryptCookie = WebUtility.UrlDecode(cookieItem);
                        model.Add(Decrypt(decryptCookie, false));
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                }
            }

            var key = "GuestUser_Coupon_";

            model = model.Where(a => a != null && a.ToLower().Contains(key.ToLower())).ToList();

            if (model.Count() > 0)
            {
                foreach (var item in model)
                {
                    var cookieName = Encrypt(item);
                    if (context.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(context.Request.Cookies[cookieName].ToString()))
                    {
                        string cartValue = context.Request.Cookies[cookieName].ToString();
                        if (!string.IsNullOrEmpty(cartValue))
                        {
                            cartValue = Decrypt(cartValue, false);

                            var newCookieName = item.Replace("GuestUser_Coupon_", userName + "_Coupon_");
                            SetCookie(newCookieName, cartValue);
                        }
                    }
                }
            }
        }

        private void setVerifyAccountEmail(string email, string userName, Guid userId)
        {
            var code = generateEmailConfirmCode(userId);

            var emailModel = new LoginVerifyAccountEmailViewModel
            {
                Code = code,
                Email = email,
                UserName = userName
            };

            sendVerifyAccountEmail(emailModel, email);
        }

        private void sendVerifyAccountEmail(LoginVerifyAccountEmailViewModel model, string email)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("LoginVerifyAccountEmail", model);
            _emailSender.SendEmailAsync(email, "Verify Account", viewHtml.Result, null);
        }

        private string generateEmailConfirmCode(Guid userId)
        {
            string code = string.Empty;
            Random random = new Random();

            string chars = Guid.NewGuid().ToString().ToUpper().Replace("-", "");
            code = new string(Enumerable.Repeat(chars, 8).Select(s => s[random.Next(s.Length)]).ToArray());

            var emailConfirm = new UserEmailConfirmCode
            {
                Id = Guid.NewGuid(),
                CreatedDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.AddMinutes(2),
                Code = Encrypt(code),
                UserId = userId,
            };

            _userEmailConfirmCodeService.Add(emailConfirm);

            return code;
        }

        private string generateAdditionUserName()
        {
            Random random = new Random();
            string chars = Guid.NewGuid().ToString().ToUpper().Replace("-", "");
            var additionUserName = new string(Enumerable.Repeat(chars, 4).Select(s => s[random.Next(s.Length)]).ToArray());
            return additionUserName;
        }

        private string generateNewUserName()
        {
            Random random = new Random();
            string chars = Guid.NewGuid().ToString().ToUpper().Replace("-", "");
            var userName = new string(Enumerable.Repeat(chars, 10).Select(s => s[random.Next(s.Length)]).ToArray());
            return userName;
        }

        private void addUserLoginActivity(User user)
        {
            string ip = _clientIP.GetClientIPAddress(HttpContext);

            var loginActivity = _userLoginActivityService.GetAll().Where(a => a.UserId == user.Id);

            if (!loginActivity.Any() || loginActivity.Count() < 5)
            {
                var userLoginActivity = new UserLoginActivity
                {
                    Id = Guid.NewGuid(),
                    CreatedDate = DateTime.Now,
                    EnterDate = DateTime.UtcNow,
                    Ip = ip,
                    UserId = user.Id
                };

                _userLoginActivityService.Add(userLoginActivity);
            }
            else if (loginActivity.Count() >= 5)
            {
                var firstLoginActivity = loginActivity.OrderBy(a => a.EnterDate).FirstOrDefault();
                if (firstLoginActivity != null)
                    _userLoginActivityService.Delete(firstLoginActivity);

                var userLoginActivity = new UserLoginActivity
                {
                    Id = Guid.NewGuid(),
                    CreatedDate = DateTime.Now,
                    EnterDate = DateTime.UtcNow,
                    Ip = ip,
                    UserId = user.Id
                };

                _userLoginActivityService.Add(userLoginActivity);
            }

            _uow.Save();
        }

        private void updateUserLoginActivity()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var lastLoginActivity = _userLoginActivityService.GetAll().Where(a => a.UserId == user.Id).OrderByDescending(a => a.EnterDate).FirstOrDefault();
                if (lastLoginActivity != null)
                {
                    lastLoginActivity.ExitDate = DateTime.UtcNow;
                    _uow.Save();
                }
            }
        }

        private string generateJWTToken(Guid userId, UserTokenType userTokenType)
        {
            var currentDate = DateTime.Now.ToLocalTime();
            var expDate = currentDate.AddMinutes(5);

            IDictionary<string, object> dataarray = new Dictionary<string, object>();
            dataarray.Add("userId", userId);
            dataarray.Add("date", currentDate);
            dataarray.Add("exp", expDate);
            dataarray.Add("type", userTokenType);

            var jwtSecret = _settings.Value.JWTSecret;

            string token = Jose.JWT.Encode(dataarray, Encoding.ASCII.GetBytes(jwtSecret.UserSecret), Jose.JwsAlgorithm.HS256);

            return token;
        }
        #endregion
    }
}