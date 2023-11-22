using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using DGS.UI.Helper.ViewHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Setting
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class AccountController : BaseController
    {
        private IUserService _userService;
        private IUserAddressService _userAddressService;
        private IUserBlockHistoryService _userBlockHistoryService;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private IUserHub _userHub;
        private IUnitOfWork _uow;
        public AccountController(
             IUserService userService,
             IUserAddressService userAddressService,
             IUserBlockHistoryService userBlockHistoryService,
             IHttpContextAccessor httpContextAccessor,
             IEmailSender emailSender,
             IViewRenderServices viewRenderServices,
             IUserHub userHub,
             IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _userAddressService = userAddressService;
            _userBlockHistoryService = userBlockHistoryService;
            _viewRenderServices = viewRenderServices;
            _emailSender = emailSender;
            _userHub = userHub;
            _uow = uow;
        }

        [Route("profile")]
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
                return Json(new { success = true, message = Resource.Resource.Admin.BaseResource.TwoFactorAuthenticationDisabled });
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
                                return Json(new { success = true, message = Resource.Resource.Admin.BaseResource.TwoFactorAuthenticationEnabled });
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

        private void loadUserDefaultAddress(UserViewModel model)
        {
            var address = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == model.Id && a.IsDefault == true && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (address != null)
                model.UserAddress = Mapper.Map<AddressViewModel>(address);
        }
    }
}