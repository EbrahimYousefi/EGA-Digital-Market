using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Review;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Balance;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Review;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Customer.Controllers.Management
{
    [Area("Customer")]
    [SiteSetting]
    [SetLanguage]
    [Authorization(Type = AuthorizationType.CustomerUser)]
    public class ManagementController : BaseController
    {
        private IUserService _userService;
        private ICountryService _countryService;
        private IUserAddressService _userAddressService;
        private INotificationsService _notificationsService;
        private IWalletUserAccountService _walletUserAccountService;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private IProductUserService _productUserService;
        private IOrderItemService _orderItemService;
        private IPaymentService _paymentService;
        private ICommentService _commentService;
        private IEntityHelper _entityHelper;
        private IUnitOfWork _uow;

        public ManagementController(
             IUserService userService,
             ICountryService countryService,
             IUserAddressService userAddressService,
             INotificationsService notificationsService,
             IWalletUserAccountService walletUserAccountService,
             IDocumentHelper documentHelper,
             IDocumentService documentService,
             IProductUserService productUserService,
             IOrderItemService orderItemService,
             IPaymentService paymentService,
             ICommentService commentService,
             IEntityHelper entityHelper,
             IHttpContextAccessor httpContextAccessor,
             IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _countryService = countryService;
            _notificationsService = notificationsService;
            _walletUserAccountService = walletUserAccountService;
            _userAddressService = userAddressService;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _productUserService = productUserService;
            _orderItemService = orderItemService;
            _paymentService = paymentService;
            _commentService = commentService;
            _entityHelper = entityHelper;
            _uow = uow;
        }

        #region Index
        [Route("customer/dashboard")]
        public IActionResult Index()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<UserInformationViewModel>(user);
                if (!model.IsVerified)
                    needToverificationAccount(model);

                if (model.UserType == UserType.Customer)
                {
                    laodCustomerOrder(model);
                }

                return View(model);
            }

            return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        public IActionResult Search()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                return View(model: user.UserType);

            return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        public IActionResult WalletSummary()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                float balance = 0;
                var walletBalance = _walletUserAccountService.GetAll().Where(a => a.UserId == user.Id).FirstOrDefault();
                if (walletBalance != null)
                    balance = _entityHelper.ConvertFloatValueToTwoDigit(walletBalance.CurrentAmount);

                return View(model: balance);
            }

            return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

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

        public IActionResult SellerStatistics()
        {
            var model = new SellerStatisticsViewModel();
            model.AvailableProducts = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted && a.UserId == CurrentUser.UserId).Count();
            model.NumberOfSales = _orderItemService.GetAll().Include(a => a.ProductUser).Where(a => a.ProductUser.UserId == CurrentUser.UserId && (a .OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid)).Count();
            model.HappyCustomers = _commentService.GetAll().Include(a => a.ProductUser).Where(a => a.CommentTypes == CommentType.Like && a.ProductUser.UserId == CurrentUser.UserId).Count();
            model.NumberOfComplaint = _commentService.GetAll().Include(a => a.ProductUser).Where(a => a.CommentTypes == CommentType.Dislike && a.ProductUser.UserId == CurrentUser.UserId).Count();

            loadSellerSalesIncomeHistory(model);
            weeklySellerSale(model);

            return View(model);
        }

        [HttpPost]
        public IActionResult SetCulture()
        {
            var languageCulture = new CultureInfo("en");

            CultureInfo.CurrentCulture = languageCulture;
            CultureInfo.CurrentUICulture = languageCulture;

            CultureInfo.DefaultThreadCurrentCulture = languageCulture;
            CultureInfo.DefaultThreadCurrentUICulture = languageCulture;

            return Json(new { success = true });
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

        private void laodCustomerOrder(UserInformationViewModel model)
        {
            var orderItemList = _orderItemService.GetAll().Include(a => a.Order).Where(a => (a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid) && a.Order.UserId == model.Id).AsEnumerable();
            if (orderItemList.Any())
            {
                model.TotalPurchases = orderItemList.Count();

                var paymentList = _paymentService.GetAll().Where(a => a.PaymentStatus == PaymentStatus.Paid || a.PaymentStatus == PaymentStatus.InPerson).AsEnumerable();
                var successPaymentList = paymentList.Join(orderItemList, a => a.OrderId, b => b.OrderId, (first, second) => first).ToList();
                successPaymentList = successPaymentList.GroupBy(a => a.OrderId).Select(a => a.First()).ToList();

                if (successPaymentList.Any())
                {
                    float totalPay = 0;
                    foreach (var item in successPaymentList)
                    {
                        float payAmount = item.Total;

                        if (item.Currency != Currency.USD)
                        {
                            var currencyExchange = _entityHelper.CurrencyExchange(item.Currency, Currency.USD);
                            if (currencyExchange != null)
                                payAmount = payAmount * currencyExchange.Rate;
                        }

                        totalPay += payAmount;
                    }

                    model.TotalPaid = _entityHelper.ConvertFloatValueToTwoDigit(totalPay);
                }
            }
        }
        #endregion

        #region Start Selling
        public IActionResult StartSelling()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                if (user.UserType != UserType.Customer || user.RequestBecomeSeller == true)
                    return RedirectToAction("Index", "Management", new { Area = "Customer" });
                return View();
            }
            return Json(new { success = false, message = BaseResource.UserNotFound });
        }

        public IActionResult IndividualSellerVerification()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                if (user.UserType != UserType.Customer || user.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Accepted || user.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Requested)
                    return RedirectToAction("Index", "Management", new { Area = "Customer" });

                var model = Mapper.Map<IndividualSellerVerificationViewModel>(user);
                laodCountries(model);
                loadUserAddress(model);
                loadIndividualUserDocument(model);
                model.BirthDate = user.BirthDate;
                return View(model);
            }
            return Json(new { success = false, message = BaseResource.UserNotFound });
        }

        [HttpPost]
        public IActionResult IndividualSellerVerification(IndividualSellerVerificationViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.PersonalAttachments.ItemsList.Count() > 0)
                {
                    updateUserInformation(model);
                    addUserRegisteredAddress(model);
                    if (model.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Waiting)
                        uploadUserDocument(model);
                    if (model.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Rejected)
                    {
                        updateIndividualUserDocument(model.PersonalAttachments, model.Id, model.Code, DocumentType.UserPersonalFile);
                        updateIndividualUserDocument(model.AddressAttachments, model.Id, model.Code, DocumentType.UserAddressFile);
                    }
                    sendRequestToBecomeSellerNotification();
                    _uow.Save();
                    return Json(new { success = true, message = BaseResource.SubmitVerificationSuccessfullyMessage });
                }
                else
                    return Json(new { success = false, message = UserResource.PersonalAttachmentsRequired });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult BusinessSellerVerification()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                if (user.UserType != UserType.Customer || user.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Accepted || user.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Requested)
                    return RedirectToAction("Index", "Management", new { Area = "Customer" });

                var model = Mapper.Map<BusinessSellerVerificationViewModel>(user);
                laodBusinessCountries(model);
                loadUserBusinessAddress(model);
                loadRoleCompany(model);
                loadBusinessEntityType(model);
                loadMonthlyTurnover(model);
                loadBusinessUserDocument(model);
                model.BirthDate = user.BirthDate;
                return View(model);
            }
            return Json(new { success = false, message = BaseResource.UserNotFound });
        }

        [HttpPost]
        public IActionResult BusinessSellerVerification(BusinessSellerVerificationViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.AcceptTerms == false)
                    return Json(new { success = false, message = BaseResource.CheckAcceptTerms });

                if (model.BusinessPersonalAttachments.ItemsList.Count() == 0)
                    return Json(new { success = false, message = UserResource.BusinessPersonalAttachmentsRequired });

                if (model.BusinessAttachments.ItemsList.Count() == 0)
                    return Json(new { success = false, message = UserResource.BusinessAttachmentsRequired });

                updateBusinessUserInformation(model);
                addBusinessUserAddresses(model);
                if (model.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Waiting)
                    uploadBusinessUserDocument(model);
                if (model.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Rejected)
                {
                    updateIndividualUserDocument(model.BusinessPersonalAttachments, model.Id, model.Code, DocumentType.UserPersonalFile);
                    updateIndividualUserDocument(model.BusinessAttachments, model.Id, model.Code, DocumentType.UserBusinessFile);
                    updateIndividualUserDocument(model.CertificateAttachments, model.Id, model.Code, DocumentType.UserCertificateBusinessFile);
                }
                sendRequestToBecomeSellerNotification();
                _uow.Save();

                return Json(new { success = true, message = BaseResource.SubmitVerificationSuccessfullyMessage });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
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

        #region Other Function
        private void loadUserAddress(IndividualSellerVerificationViewModel model)
        {
            var existRegisteredAddress = _userAddressService.GetAll().Where(a => a.UserId == CurrentUser.UserId && a.IsDefault == false && a.AddressType == AddressType.RegisteredAddress).FirstOrDefault();
            if (existRegisteredAddress != null)
                model.Address = Mapper.Map<AddressViewModel>(existRegisteredAddress);
            else
            {
                var userAddress = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == CurrentUser.UserId && a.IsDefault == true && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
                if (userAddress != null)
                {
                    model.Address = Mapper.Map<AddressViewModel>(userAddress);
                    model.Address.Id = Guid.NewGuid();
                }
                else
                    model.Address = new AddressViewModel();
            }
        }

        private void loadUserBusinessAddress(BusinessSellerVerificationViewModel model)
        {
            var registredUserAddress = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == CurrentUser.UserId && a.AddressType == AddressType.RegisteredAddress).FirstOrDefault();
            if (registredUserAddress != null)
                model.RegisteredAddress = Mapper.Map<AddressViewModel>(registredUserAddress);
            else
            {
                var defaultUserAddress = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == CurrentUser.UserId && a.IsDefault == true && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
                if (defaultUserAddress != null)
                {
                    model.RegisteredAddress = Mapper.Map<AddressViewModel>(defaultUserAddress);
                    model.RegisteredAddress.Id = Guid.NewGuid();
                }
                else
                    model.RegisteredAddress = new AddressViewModel();
            }

            var businessUserAddress = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == CurrentUser.UserId && a.AddressType == AddressType.BusinessAddress).FirstOrDefault();
            if (businessUserAddress != null)
                model.BusinessAddress = Mapper.Map<AddressViewModel>(businessUserAddress);
            else
                model.BusinessAddress = new AddressViewModel();

            var residentialUserAddress = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == CurrentUser.UserId && a.AddressType == AddressType.ResidentialAddress).FirstOrDefault();
            if (residentialUserAddress != null)
                model.ResidentialAddress = Mapper.Map<AddressViewModel>(residentialUserAddress);
            else
                model.ResidentialAddress = new AddressViewModel();
        }

        private void laodCountries(IndividualSellerVerificationViewModel model)
        {
            var countries = _countryService.GetAll().OrderBy(a => a.Title).AsQueryable();
            model.CountryList = countries.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private void laodBusinessCountries(BusinessSellerVerificationViewModel model)
        {
            var countries = _countryService.GetAll();
            model.CountryList = countries.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private void updateUserInformation(IndividualSellerVerificationViewModel model)
        {
            var user = _userService.GetById(model.Id);
            Mapper.Map(model, user);
            user.Nationality = _countryService.GetById(model.NationalityId).Title;
            user.RequestBecomeSeller = true;
            user.RequestBecomeSellerType = SellerType.Individual;
            user.RequestBecomeSellerStatus = RequestBecomeSellerStatus.Requested;
        }

        private void loadRoleCompany(BusinessSellerVerificationViewModel model)
        {
            model.CompanyRoleList = ListHelper.GetEnumIntItems<CompanyRole>(withSelectedItems: true);
        }

        private void loadBusinessEntityType(BusinessSellerVerificationViewModel model)
        {
            model.BusinessEntityTypeList = ListHelper.GetEnumIntItems<BusinessEntityType>(withSelectedItems: true);
        }

        private void loadMonthlyTurnover(BusinessSellerVerificationViewModel model)
        {
            model.MonthlyTurnoverList = ListHelper.GetEnumIntItems<MonthlyTurnover>(withSelectedItems: true);
        }

        private void updateBusinessUserInformation(BusinessSellerVerificationViewModel model)
        {
            var user = _userService.GetById(model.Id);
            Mapper.Map(model, user);
            user.Nationality = _countryService.GetById(model.NationalityId).Title;
            user.RequestBecomeSeller = true;
            user.RequestBecomeSellerStatus = RequestBecomeSellerStatus.Requested;
            user.RequestBecomeSellerType = SellerType.Business;
            user.PayoutDestination = _countryService.GetById(Guid.Parse(model.PayoutDestination)).Title;
        }

        private void uploadUserDocument(IndividualSellerVerificationViewModel model)
        {
            if (model.PersonalAttachments != null && model.PersonalAttachments.ItemsList != null)
            {
                foreach (var item in model.PersonalAttachments.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.UserPersonalFile;
                    document = _documentHelper.UploadFile(document, item, model.Code, "User", document.DocumentType);
                    setDocumentValue(model.Id, document);
                    addProductDocument(document);
                }
            }

            if (model.AddressAttachments != null && model.AddressAttachments.ItemsList != null)
            {
                foreach (var item in model.AddressAttachments.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.UserAddressFile;
                    document = _documentHelper.UploadFile(document, item, model.Code, "User", document.DocumentType);
                    setDocumentValue(model.Id, document);
                    addProductDocument(document);
                }
            }
        }

        private void updateIndividualUserDocument(MultiFileUploadViewModel model, Guid userId, int userCode, DocumentType documentType)
        {
            var oldProductDocuments = _documentService.GetAll().Where(c => c.RelatedId == userId && c.DocumentType == documentType).AsEnumerable();
            if (model != null && model.ItemsList != null)
            {
                var existItems = model.ItemsList.Join(oldProductDocuments, c => c.Id, c => c.Id, (first, second) => second);
                var notExistItems = oldProductDocuments.Except(existItems);
                if (notExistItems.Count() > 0)
                {
                    foreach (var deletedItem in notExistItems)
                    {
                        var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == documentType).FirstOrDefault();
                        _documentHelper.DeleteFile("User", userCode, deleteChosenFile.FileName, "Orginal");
                        deleteProductDocument(deletedItem);
                    }
                }
                var sharedList = model.ItemsList.Join(oldProductDocuments, c => c.Id, c => c.Id, (first, second) => first);
                var mustBeAddedList = model.ItemsList.Except(sharedList);
                if (mustBeAddedList.Count() > 0)
                {
                    foreach (var addedItem in mustBeAddedList)
                    {
                        var document = new DocumentViewModel();
                        document.DocumentType = documentType;
                        document = _documentHelper.UploadFile(document, addedItem, userCode, "User", document.DocumentType);
                        setDocumentValue(userId, document);
                        addProductDocument(document);
                    }
                }
            }
            else
            {
                foreach (var deletedItem in oldProductDocuments)
                {
                    var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == documentType).FirstOrDefault();
                    _documentHelper.DeleteFile("User", userCode, deleteChosenFile.FileName, "Orginal");
                    deleteProductDocument(deletedItem);
                }
            }
        }

        private void uploadBusinessUserDocument(BusinessSellerVerificationViewModel model)
        {
            if (model.BusinessAttachments != null && model.BusinessAttachments.ItemsList != null)
            {
                foreach (var item in model.BusinessAttachments.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.UserBusinessFile;
                    document = _documentHelper.UploadFile(document, item, model.Code, "User", document.DocumentType);
                    setDocumentValue(model.Id, document);
                    addProductDocument(document);
                }
            }

            if (model.BusinessPersonalAttachments != null && model.BusinessPersonalAttachments.ItemsList != null)
            {
                foreach (var item in model.BusinessPersonalAttachments.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.UserPersonalFile;
                    document = _documentHelper.UploadFile(document, item, model.Code, "User", document.DocumentType);
                    setDocumentValue(model.Id, document);
                    addProductDocument(document);
                }
            }

            if (model.CertificateAttachments != null && model.CertificateAttachments.ItemsList != null)
            {
                foreach (var item in model.CertificateAttachments.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.UserCertificateBusinessFile;
                    document = _documentHelper.UploadFile(document, item, model.Code, "User", document.DocumentType);
                    setDocumentValue(model.Id, document);
                    addProductDocument(document);
                }
            }
        }

        private void deleteProductDocument(Document deletedItem)
        {
            var document = _documentService.GetById(deletedItem.Id);
            if (document != null)
                _documentService.Delete(document);
        }

        private void setDocumentValue(Guid modelId, DocumentViewModel document)
        {
            document.EntityName = "User";
            document.RelatedId = modelId;
        }

        private void addProductDocument(DocumentViewModel document)
        {
            var obj = Mapper.Map<Document>(document);
            _documentService.Add(obj);
        }

        private void addUserRegisteredAddress(IndividualSellerVerificationViewModel model)
        {
            var existRegisteredAddress = _userAddressService.GetAll().Where(a => a.UserId == CurrentUser.UserId && a.Id == model.Address.Id && a.AddressType == AddressType.RegisteredAddress && a.IsDefault == false).FirstOrDefault();
            if (existRegisteredAddress != null)
            {
                Mapper.Map(model.Address, existRegisteredAddress);
                existRegisteredAddress.AddressType = AddressType.RegisteredAddress;
                existRegisteredAddress.IsDefault = false;
                existRegisteredAddress.CreatedDate = DateTime.Now;
                existRegisteredAddress.UserId = CurrentUser.UserId;
            }
            else
            {
                var obj = Mapper.Map<UserAddress>(model.Address);
                obj.AddressType = AddressType.RegisteredAddress;
                obj.IsDefault = false;
                obj.CreatedDate = DateTime.Now;
                obj.UserId = CurrentUser.UserId;
                _userAddressService.Add(obj);
            }
        }

        private void addBusinessUserAddresses(BusinessSellerVerificationViewModel model)
        {
            addUseBusinessRegisteredAddress(model);
            addUserBusinessAddress(model);
            addUserResidentialAddress(model);
        }

        private void addUserResidentialAddress(BusinessSellerVerificationViewModel model)
        {
            var existResidentialAddress = _userAddressService.GetAll().Where(a => a.UserId == CurrentUser.UserId && a.Id == model.ResidentialAddress.Id && a.AddressType == AddressType.ResidentialAddress && a.IsDefault == false).FirstOrDefault();
            if (existResidentialAddress != null)
            {
                Mapper.Map(model.ResidentialAddress, existResidentialAddress);
                existResidentialAddress.AddressType = AddressType.ResidentialAddress;
                existResidentialAddress.IsDefault = false;
                existResidentialAddress.CreatedDate = DateTime.Now;
                existResidentialAddress.UserId = CurrentUser.UserId;
            }
            else
            {
                var obj = Mapper.Map<UserAddress>(model.ResidentialAddress);
                obj.AddressType = AddressType.ResidentialAddress;
                obj.IsDefault = false;
                obj.CreatedDate = DateTime.Now;
                obj.UserId = CurrentUser.UserId;
                _userAddressService.Add(obj);
            }
        }

        private void addUserBusinessAddress(BusinessSellerVerificationViewModel model)
        {
            var existBusinessAddress = _userAddressService.GetAll().Where(a => a.UserId == CurrentUser.UserId && a.Id == model.BusinessAddress.Id && a.AddressType == AddressType.BusinessAddress && a.IsDefault == false).FirstOrDefault();
            if (existBusinessAddress != null)
            {
                Mapper.Map(model.BusinessAddress, existBusinessAddress);
                existBusinessAddress.AddressType = AddressType.BusinessAddress;
                existBusinessAddress.IsDefault = false;
                existBusinessAddress.CreatedDate = DateTime.Now;
                existBusinessAddress.UserId = CurrentUser.UserId;
            }
            else
            {
                var obj = Mapper.Map<UserAddress>(model.BusinessAddress);
                obj.AddressType = AddressType.BusinessAddress;
                obj.IsDefault = false;
                obj.CreatedDate = DateTime.Now;
                obj.UserId = CurrentUser.UserId;
                _userAddressService.Add(obj);
            }
        }

        private void addUseBusinessRegisteredAddress(BusinessSellerVerificationViewModel model)
        {
            var existRegisteredAddress = _userAddressService.GetAll().Where(a => a.UserId == CurrentUser.UserId && a.Id == model.RegisteredAddress.Id && a.AddressType == AddressType.RegisteredAddress && a.IsDefault == false).FirstOrDefault();
            if (existRegisteredAddress != null)
            {
                Mapper.Map(model.RegisteredAddress, existRegisteredAddress);
                existRegisteredAddress.AddressType = AddressType.RegisteredAddress;
                existRegisteredAddress.IsDefault = false;
                existRegisteredAddress.CreatedDate = DateTime.Now;
                existRegisteredAddress.UserId = CurrentUser.UserId;
            }
            else
            {
                var obj = Mapper.Map<UserAddress>(model.RegisteredAddress);
                obj.AddressType = AddressType.RegisteredAddress;
                obj.IsDefault = false;
                obj.CreatedDate = DateTime.Now;
                obj.UserId = CurrentUser.UserId;
                _userAddressService.Add(obj);
            }
        }

        private void sendRequestToBecomeSellerNotification()
        {
            var userList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            foreach (var adminUser in userList)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = adminUser.Id,
                    Date = DateTime.UtcNow,
                    Title = NotificationMessageResource.RequestBecomeSellerTitle,
                    Message = NotificationMessageResource.BecomSellerMesseage,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.AdminRequestToSellerList,
                    RelatedId = CurrentUser.UserId,
                };
                _notificationsService.SendNotification(model);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Request to Seller Section");
            if (subAdminUser != null)
            {
                if (subAdminUser.Count() > 0)
                {
                    foreach (var subAdminUserItem in subAdminUser)
                    {
                        var model = new SendNotificationViewModel
                        {
                            Id = Guid.NewGuid(),
                            From = CurrentUser.UserId,
                            To = subAdminUserItem,
                            Date = DateTime.UtcNow,
                            Title = NotificationMessageResource.RequestBecomeSellerTitle,
                            Message = NotificationMessageResource.BecomSellerMesseage,
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.AdminRequestToSellerList,
                            RelatedId = CurrentUser.UserId,
                        };
                        _notificationsService.SendNotification(model);
                    }
                }
            }
        }

        private void loadIndividualUserDocument(IndividualSellerVerificationViewModel model)
        {
            if (model.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Rejected)
            {
                var userPersonalDocumentList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.UserPersonalFile);
                if (userPersonalDocumentList.Any())
                {
                    model.PersonalAttachments = new MultiFileUploadViewModel(userPersonalDocumentList.AsEnumerable());
                    foreach (var item in model.PersonalAttachments.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.PersonalAttachments = new MultiFileUploadViewModel();

                var userAddressDocumentList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.UserAddressFile).AsEnumerable();
                if (userAddressDocumentList.Any())
                {
                    model.AddressAttachments = new MultiFileUploadViewModel(userAddressDocumentList.AsEnumerable());
                    foreach (var item in model.AddressAttachments.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.AddressAttachments = new MultiFileUploadViewModel();
            }
            else
            {
                model.AddressAttachments = new MultiFileUploadViewModel();
                model.PersonalAttachments = new MultiFileUploadViewModel();
            }
        }

        private void loadBusinessUserDocument(BusinessSellerVerificationViewModel model)
        {
            if (model.RequestBecomeSellerStatus == RequestBecomeSellerStatus.Rejected)
            {
                var userPersonalDocumentList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.UserPersonalFile);
                if (userPersonalDocumentList.Any())
                {
                    model.BusinessPersonalAttachments = new MultiFileUploadViewModel(userPersonalDocumentList.AsEnumerable());
                    foreach (var item in model.BusinessPersonalAttachments.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.BusinessPersonalAttachments = new MultiFileUploadViewModel();

                var userBusinessDocumentList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.UserBusinessFile).AsEnumerable();
                if (userBusinessDocumentList.Any())
                {
                    model.BusinessAttachments = new MultiFileUploadViewModel(userBusinessDocumentList.AsEnumerable());
                    foreach (var item in model.BusinessAttachments.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.BusinessAttachments = new MultiFileUploadViewModel();

                var userCertificateDocumentList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.UserCertificateBusinessFile).AsEnumerable();
                if (userCertificateDocumentList.Any())
                {
                    model.CertificateAttachments = new MultiFileUploadViewModel(userCertificateDocumentList.AsEnumerable());
                    foreach (var item in model.CertificateAttachments.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.CertificateAttachments = new MultiFileUploadViewModel();
            }
            else
            {
                model.BusinessAttachments = new MultiFileUploadViewModel();
                model.BusinessPersonalAttachments = new MultiFileUploadViewModel();
                model.CertificateAttachments = new MultiFileUploadViewModel();
            }
        }

        private void needToverificationAccount(UserInformationViewModel model)
        {
            var orderList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == model.Id && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson) && a.Order.NeedToVerification == true);
            if (orderList.Any())
                model.NeedToVerification = true;
        }
        #endregion
    }
}