using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGeneration.Contracts.Messaging;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Customer.Controllers.Setting
{
    [Area("Customer")]
    [SiteSetting]
    [SetLanguage]
    [Authorization(Type = AuthorizationType.CustomerUser)]
    public class AccountController : BaseController
    {
        private IUserService _userService;
        private IUserAddressService _userAddressService;
        private IUserBlockHistoryService _userBlockHistoryService;
        private ICountryService _countryService;
        private IUserContactService _userContactService;
        private IDocumentService _documentService;
        private IDocumentHelper _documentHelper;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private IOrderItemService _orderItemService;
        private INotificationsService _notificationsService;
        private IEntityHelper _entityHelper;
        private IUserHub _userHub;
        private IUnitOfWork _uow;
        public AccountController(
             IUserService userService,
             IUserAddressService userAddressService,
             IUserBlockHistoryService userBlockHistoryService,
             ICountryService countryService,
             IUserContactService userContactService,
             IDocumentService documentService,
             IDocumentHelper documentHelper,
             IEmailSender emailSender,
             IViewRenderServices viewRenderServices,
             IOrderItemService orderItemService,
             INotificationsService notificationsService,
             IEntityHelper entityHelper,
             IUserHub userHub,
             IHttpContextAccessor httpContextAccessor,
             IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _userAddressService = userAddressService;
            _userBlockHistoryService = userBlockHistoryService;
            _countryService = countryService;
            _userContactService = userContactService;
            _documentService = documentService;
            _documentHelper = documentHelper;
            _viewRenderServices = viewRenderServices;
            _emailSender = emailSender;
            _orderItemService = orderItemService;
            _notificationsService = notificationsService;
            _entityHelper = entityHelper;
            _userHub = userHub;
            _uow = uow;
        }

        #region Index
        [Route("customer/profile")]
        public IActionResult Profile()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                return View(model: user.UserType);

            return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        public IActionResult EditInformation()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<UserViewModel>(user);
                model.Password = Decrypt(model.Password, false);
                model.ConfirmPassword = model.Password;
                return View(model);
            }
            return Json(new { success = false, message = BaseResource.UserNotFound });
        }

        [HttpPost]
        public IActionResult EditInformation(UserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _userService.GetById(model.Id);
                model.Password = Encrypt(model.Password);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = UserResource.UserEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult ChangePassword()
        {
            var model = new ChangePasswordViewModel();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                model.UserId = user.Id;
                return View(model);
            }
            return Json(new { success = false, message = BaseResource.UserNotFound });
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _userService.GetById(model.UserId);
                model.OldPassword = Encrypt(model.OldPassword);
                model.NewPassword = Encrypt(model.NewPassword);
                if (obj.Password == model.OldPassword)
                {
                    if (obj.Password != model.NewPassword)
                    {
                        obj.Password = model.NewPassword;
                        _uow.Save();
                        return Json(new { success = true, message = UserResource.PasswordChangedSuccessfully });
                    }
                    else
                        return Json(new { success = false, message = UserResource.EqualNewOldPassword });
                }
                else
                    return Json(new { success = false, message = UserResource.IncorrectOldPassword });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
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

        public IActionResult EditUserAddress()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = new EditUserAddressViewModel();

                model.Id = user.Id;

                if (!string.IsNullOrEmpty(user.Mobile))
                {
                    model.Mobile = user.Mobile;
                    model.MobileCode = user.MobileCode;
                    model.CurrentMobile = user.Mobile;
                }

                laodCountries(model);
                loadUserAddress(model);
                return View(model);
            }
            else
                return Json(new { success = false, message = BaseResource.UserNotFound });
        }

        [HttpPost]
        public IActionResult EditUserAddress(EditUserAddressViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existMobile = _userService.GetAll().Where(a => a.Mobile == model.Mobile).FirstOrDefault();
                if (existMobile != null && existMobile.Mobile != model.CurrentMobile)
                    return Json(new { success = false, message = UserResource.DuplicateMobile });


                var obj = _userService.GetById(model.Id);

                var country = _countryService.GetById(model.Address.CountryId);
                if (country != null)
                {
                    obj.Mobile = model.Mobile;
                    obj.MobileCode = "+" + country.CountryCode;
                    obj.Nationality = country.Title;
                }

                addUserDefaultAddress(obj.Id, model.Address);
                _uow.Save();
                return Json(new { success = true, message = UserResource.AddressChangedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult AddContactInformation()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = new UserContactViewModel();
                model.UserId = user.Id;
                var userContact = _userContactService.GetAll().Where(a => a.UserId == user.Id).FirstOrDefault();
                if (userContact != null)
                {
                    model = Mapper.Map<UserContactViewModel>(userContact);
                    loadUserProfileImage(model);
                }
                return View(model);
            }

            return Json(new { success = false, message = BaseResource.UserNotFound });
        }

        [HttpPost]
        public IActionResult AddContactInformation(UserContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.GetById(model.UserId);
                var existObj = _userContactService.GetById(model.Id);
                uploadProfileImage(model, user);
                if (existObj != null)
                    Mapper.Map(model, existObj);
                else
                {
                    var obj = Mapper.Map<UserContact>(model);
                    _userContactService.Add(obj);
                }
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.InformationSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult TwoFactorAuthentication()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null && (user.UserType == UserType.Admin || user.UserType == UserType.SubAdmin))
            {
                var model = Mapper.Map<TwoFactorAuthenticationViewModel>(user);
                stuffEmail(model);
                return View(model);
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        [HttpPost]
        public IActionResult DisableTwoFactorAuthentication(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                user.TwoFactorEnabled = false;
                user.TwoFactorCode = null;
                string coockieName = "towFactor_" + user.UserName;
                ExpirCookie(HttpContext, coockieName);
                _uow.Save();
                return Json(new { success = true, message = DGS.Resource.Resource.Admin.BaseResource.TwoFactorAuthenticationDisabled });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        [HttpPost]
        public IActionResult EnableTwoFactorAuthentication(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                string code = generateEmailConfirmCode();
                user.TwoFactorCode = Encrypt(code);
                user.TwoFactorExpiryDate = DateTime.UtcNow.AddMinutes(2);
                setEnableTwoFactorAuthenticationEmail(code, user.Email, user.UserName);
                _uow.Save();
                return Json(new { success = true, message = BaseResource.ConfirmYourEmail });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        public IActionResult VerifyTwoFactorAuthentication()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = Mapper.Map<TwoFactorAuthenticationViewModel>(user);
                model.TwoFactorCode = string.Empty;
                return View(model);
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        [HttpPost]
        public IActionResult VerifyTwoFactorAuthentication(TwoFactorAuthenticationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var verificationCode = Encrypt(model.TwoFactorCode);
                var user = _userService.GetById(model.Id);
                if (user != null)
                {
                    if (!user.TwoFactorEnabled)
                    {
                        if (user.TwoFactorCode == verificationCode)
                        {
                            if (user.TwoFactorExpiryDate >= DateTime.UtcNow)
                            {
                                user.TwoFactorEnabled = true;
                                user.NumberOfAttempt = 0;
                                _uow.Save();
                                return Json(new { success = true, message = DGS.Resource.Resource.Admin.BaseResource.TwoFactorAuthenticationEnabled });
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
                                    BockReason = "Number of attempts for verify two factor authentication exceeded",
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
                else
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [HttpPost]
        public IActionResult ResendTwoFactorVerificationCode(Guid userId)
        {
            var user = _userService.GetById(userId);
            if (user != null)
            {
                string code = generateEmailConfirmCode();
                user.TwoFactorCode = Encrypt(code);
                user.TwoFactorExpiryDate = DateTime.UtcNow.AddMinutes(2);
                setEnableTwoFactorAuthenticationEmail(code, user.Email, user.UserName);
                _uow.Save();
                return Json(new { success = true, message = BaseResource.ConfirmYourEmail });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }
        #endregion

        #region Other Function
        private string generateEmailConfirmCode()
        {
            string code = string.Empty;
            Random random = new Random();

            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            code = new string(Enumerable.Repeat(chars, 8).Select(s => s[random.Next(s.Length)]).ToArray());

            return code;
        }

        private void setEnableTwoFactorAuthenticationEmail(string code, string email, string userName)
        {
            var emailModel = new TwoFactorAuthenticationEmailViewModel
            {
                ConfirmCode = code,
                UserName = userName,
                Email = email
            };

            sendEnableTwoFactorAuthenticationEmail(emailModel, email);
        }

        private void sendEnableTwoFactorAuthenticationEmail(TwoFactorAuthenticationEmailViewModel model, string email)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("EnableTwoFactorEmail", model);
            _emailSender.SendEmailAsync(email, "Two-Factor Authentication", viewHtml.Result, null);
        }

        private void stuffEmail(TwoFactorAuthenticationViewModel model)
        {
            var len = model.Email.Length;
            model.Email = model.Email.Remove(0, len - 15).Insert(0, "*******");
        }

        private void loadUserAddress(EditUserAddressViewModel model)
        {
            var address = _userAddressService.GetAll().Where(a => a.UserId == model.Id && a.IsDefault == true && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (address != null)
                model.Address = Mapper.Map<AddressViewModel>(address);
        }

        private void laodCountries(EditUserAddressViewModel model)
        {
            var countries = _countryService.GetAll().OrderBy(a => a.Title).AsQueryable();
            model.CountryList = countries.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private void addUserDefaultAddress(Guid userId, AddressViewModel model)
        {
            var defaultAddress = _userAddressService.GetAll().Where(a => a.IsDefault == true && a.UserId == userId && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (defaultAddress != null)
            {
                Mapper.Map(model, defaultAddress);
                defaultAddress.IsDefault = true;
            }
            else
            {
                var obj = new UserAddress
                {
                    Id = Guid.NewGuid(),
                    CountryId = model.CountryId,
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

        private void loadUserProfileImage(UserContactViewModel model)
        {
            var user = _userService.GetById(model.UserId);
            var userProfileImage = _documentService.GetAll().Where(c => c.RelatedId == model.UserId && c.DocumentType == DocumentType.ProfileImage).FirstOrDefault();
            if (userProfileImage != null)
            {
                model.ProfileImage = new FileUploadViewModel(userProfileImage);
                model.ProfileImage.Base64Content = _documentHelper.ReadBase64Content(user.Code, model.ProfileImage.EntityName, model.ProfileImage.FileName, "Orginal");
            }
            else
                model.ProfileImage = new FileUploadViewModel();
        }

        private void uploadProfileImage(UserContactViewModel model, User user)
        {
            if (model.ProfileImage != null && model.ProfileImage.Base64Content != null)
            {
                var currentDocument = _documentService.GetById(model.ProfileImage.Id);
                if (currentDocument == null)
                {
                    deleteExistProfileImage(model, user.Code);
                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.ProfileImage;
                    document = _documentHelper.UploadFile(document, model.ProfileImage, user.Code, "User", document.DocumentType);
                    setDocumentValue(model, document);
                    addProfileImageDocument(document);
                }
            }
        }

        private void deleteExistProfileImage(UserContactViewModel model, int code)
        {
            var existDocument = _documentService.GetAll().Where(a => a.RelatedId == model.UserId && a.DocumentType == DocumentType.ProfileImage && a.EntityName == "User").FirstOrDefault();
            if (existDocument != null)
            {
                _documentService.Delete(existDocument);
                _documentHelper.DeleteFile("User", code, existDocument.FileName, "Orginal");
            }
        }

        private static void setDocumentValue(UserContactViewModel model, DocumentViewModel document)
        {
            document.FileName = model.ProfileImage.FileName;
            document.EntityName = "User";
            document.RelatedId = model.UserId;
        }

        private static void setDocumentValue(FileUploadViewModel model, DocumentViewModel document, Guid userId)
        {
            document.FileName = model.FileName;
            document.EntityName = "User";
            document.RelatedId = userId;
        }

        private void addProfileImageDocument(DocumentViewModel documents)
        {
            var document = Mapper.Map<Document>(documents);
            _documentService.Add(document);
        }
        #endregion

        #region Verify
        public IActionResult Verify()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                if ((user.VerificationStatus == VerificationStatus.Waiting || user.VerificationStatus == VerificationStatus.Rejected) && !user.IsVerified)
                {
                    var orderList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == user.Id && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson) && a.Order.NeedToVerification == true);
                    if (orderList.Any())
                    {
                        var model = new VerifyAccountViewModel();
                        model.UserId = user.Id;
                        model.Code = user.Code;

                        loadUserVerifyAccountRequirements(model);

                        return View(model);
                    }
                    else
                        return RedirectToAction("Index", "Management", new { Area = "Customer" });
                }
                else
                    return RedirectToAction("Index", "Management", new { Area = "Customer" });
            }
            else
                return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        [HttpPost]
        
        public IActionResult Verify(VerifyAccountViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.PassportAttachments != null && model.PassportAttachments.Base64Content != null && model.SelfiePhotoAttachments.Base64Content != null && model.SelfiePhotoAttachments != null)
                {
                    var user = _userService.GetById(CurrentUser.UserId);

                    updateRequirementsDocument(model.PassportAttachments, user.Id, user.Code, DocumentType.UserPassportImage);
                    updateRequirementsDocument(model.SelfiePhotoAttachments, user.Id, user.Code, DocumentType.UserSelfiePhoto);

                    user.VerificationStatus = VerificationStatus.Requested;

                    sendVerificationAccountNotification(user.Id, user.UserName);

                    _uow.Save();
                    return Json(new { success = true, message = BaseResource.RequirementsUploadSuccess });
                }
                else
                    return Json(new { success = false, message = UserResource.PleaseUploadAllRequirements });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void loadUserVerifyAccountRequirements(VerifyAccountViewModel model)
        {
            var passportDocument = _documentService.GetAll().Where(c => c.RelatedId == model.UserId && c.DocumentType == DocumentType.UserPassportImage).FirstOrDefault();
            if (passportDocument != null)
            {
                model.PassportAttachments = new FileUploadViewModel(passportDocument);
                model.PassportAttachments.Base64Content = _documentHelper.ReadBase64Content(model.Code, model.PassportAttachments.EntityName, model.PassportAttachments.FileName, "Orginal");
            }
            else
                model.PassportAttachments = new FileUploadViewModel();

            var selfiePhoto = _documentService.GetAll().Where(c => c.RelatedId == model.UserId && c.DocumentType == DocumentType.UserSelfiePhoto).FirstOrDefault();
            if (selfiePhoto != null)
            {
                model.SelfiePhotoAttachments = new FileUploadViewModel(selfiePhoto);
                model.SelfiePhotoAttachments.Base64Content = _documentHelper.ReadBase64Content(model.Code, model.SelfiePhotoAttachments.EntityName, model.SelfiePhotoAttachments.FileName, "Orginal");
            }
            else
                model.SelfiePhotoAttachments = new FileUploadViewModel();
        }

        private void setDocumentValue(Guid modelId, DocumentViewModel document)
        {
            document.EntityName = "User";
            document.RelatedId = modelId;
        }

        private void uploadAccountRequirementsDocument(FileUploadViewModel model, Guid userId, int userCode, DocumentType documentType)
        {
            if (model != null && model.Base64Content != null)
            {
                var document = new DocumentViewModel();
                document.DocumentType = documentType;
                document = _documentHelper.UploadFile(document, model, userCode, "User", document.DocumentType);
                setDocumentValue(model, document, userId);
                addRequirementsDocument(document);
            }
        }

        private void updateRequirementsDocument(FileUploadViewModel model, Guid userId, int userCode, DocumentType documentType)
        {
            var oldDocuments = _documentService.GetAll().Where(c => c.RelatedId == userId && c.DocumentType == documentType).FirstOrDefault();
            if (oldDocuments != null)
                deleteRequirementsDocumentDocument(model, userId, userCode, documentType);

            uploadAccountRequirementsDocument(model, userId, userCode, documentType);
        }

        private void deleteRequirementsDocumentDocument(FileUploadViewModel model, Guid userId, int userCode, DocumentType documentType)
        {
            var existDocumentInDB = _documentService.GetAll().Where(a => a.RelatedId == userId && a.DocumentType == documentType).FirstOrDefault();
            if (existDocumentInDB != null)
            {
                _documentHelper.DeleteFile("User", userCode, existDocumentInDB.FileName, "Orginal");
                _documentService.Delete(existDocumentInDB);
            }
        }

        private void deleteProductDocument(Document deletedItem)
        {
            var document = _documentService.GetById(deletedItem.Id);
            if (document != null)
                _documentService.Delete(document);
        }

        private void addRequirementsDocument(DocumentViewModel document)
        {
            var obj = Mapper.Map<Document>(document);
            _documentService.Add(obj);
        }

        private void sendVerificationAccountNotification(Guid userId, string userName)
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
                    Title = NotificationMessageResource.RequestToVerificationAccountTitle,
                    Message = String.Format(NotificationMessageResource.RequestToVerificationAccountMessage, userName),
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.AccountVerification,
                    RelatedId = userId,
                };

                _notificationsService.SendNotification(model);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Users List");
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
                            Title = NotificationMessageResource.RequestToVerificationAccountTitle,
                            Message = String.Format(NotificationMessageResource.RequestToVerificationAccountMessage, userName),
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.AccountVerification,
                            RelatedId = userId,
                        };

                        _notificationsService.SendNotification(model);
                    }
                }
            }
        }
        #endregion
    }
}