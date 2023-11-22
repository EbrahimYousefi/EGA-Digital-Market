using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Balance;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Balance;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Balance;
using DGS.UI.Areas.Admin.ViewModels.Balance;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Customer.ViewModels.Balance;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.Language.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Balance
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class WalletController : BaseController
    {
        private IUserService _userService;
        private IWalletService _walletService;
        private ICountryService _countryService;
        private IWalletCountryService _walletCountryService;
        private IWalletCodesService _walletCodesService;
        private IWalletAssignService _walletAssignService;
        private IWalletUserAccountService _walletUserAccountService;
        private IUserEmailConfirmCodeService _userEmailConfirmCodeService;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private IDocumentHelper _documentHelper;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        private IUnitOfWork _uow;
        public WalletController(
            IUserService userService,
            IWalletService walletService,
            ICountryService countryService,
            IWalletCountryService walletCountryService,
            IWalletCodesService walletCodesService,
            IWalletAssignService walletAssignService,
            IWalletUserAccountService walletUserAccountService,
            IUserEmailConfirmCodeService userEmailConfirmCodeService,
            IEmailSender emailSender,
            IViewRenderServices viewRenderServices,
            IDocumentHelper documentHelper,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _walletService = walletService;
            _countryService = countryService;
            _walletCountryService = walletCountryService;
            _walletCodesService = walletCodesService;
            _walletAssignService = walletAssignService;
            _walletUserAccountService = walletUserAccountService;
            _userEmailConfirmCodeService = userEmailConfirmCodeService;
            _viewRenderServices = viewRenderServices;
            _emailSender = emailSender;
            _documentHelper = documentHelper;
            _settings = settings;
            _environment = environment;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var walletList = _walletService.GetAll().Include(a => a.User).Where(a => a.IsDeleted == false).OrderByDescending(a => a.CreatedDate).AsQueryable();

            if (user.UserType == UserType.SubAdmin)
                walletList = walletList.Where(a => a.CreatorId == user.Id);

            if (!string.IsNullOrEmpty(filterParameters))
            {
                walletList = walletFilter(filterParameters, walletList);
            }
            var pagesCount = await getPagesCount(walletList);
            walletList = walletList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<WalletViewModelList>>(walletList);
            result = result.Select(c => { c.CurrentUserType = user.UserType; return c; }).OrderByDescending(a => a.CreatedDate).ToList();
            var awroGridNuilder = new Agrin2GridBuilder<WalletViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Wallet> walletFilter(string filterParameters, IQueryable<Wallet> walletList)
        {
            walletList = walletList.Where(c => c.Code.Equals(filterParameters.ToLower()));
            return walletList;
        }

        private async Task<int> getPagesCount(IQueryable<Wallet> walletList)
        {
            var walletCount = await walletList.CountAsync();
            var pagesCount = walletCount / ElementsCountPerPage + (walletCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        public IActionResult WalletHistory(Guid userId)
        {
            return View(model: userId);
        }

        public async Task<IActionResult> WalletHistoryList(Guid userId,int pageNumber = 1, string filterParameters = null)
        {
            var walletAssignList = _walletAssignService.GetAll().Include(a => a.User).Include(a => a.WalletCodes).Include(a => a.WalletCodes.Wallet).AsQueryable();

            if (userId != null && userId != Guid.Empty)
                walletAssignList = walletAssignList.Where(a => a.UserId == userId);

            if (!string.IsNullOrEmpty(filterParameters))
                walletAssignList = walletAssignFilter(filterParameters, walletAssignList);

            var pagesCount = await getPagesCount(walletAssignList);
            walletAssignList = walletAssignList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<WalletHistoryViewModelList>>(walletAssignList);
            result = result.Select(c => { c.WalletCodesWalletCode = Decrypt(c.WalletCodesWalletCode, false); return c; }).ToList();
            result = result.Select(c => { c.Currency = Currency.USD; return c; }).ToList();
            var awroGridNuilder = new Agrin2GridBuilder<WalletHistoryViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<WalletAssign> walletAssignFilter(string filterParameters, IQueryable<WalletAssign> walletAssignList)
        {
            walletAssignList = walletAssignList.Where(c => c.WalletCodes.WalletCode.Equals(filterParameters.ToLower())
                                                         ||c.User.Email.ToLower().Contains(filterParameters.ToLower()));
            return walletAssignList;
        }

        private async Task<int> getPagesCount(IQueryable<WalletAssign> walletAssignList)
        {
            var walletAssignCount = await walletAssignList.CountAsync();
            var pagesCount = walletAssignCount / ElementsCountPerPage + (walletAssignCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public async Task<IActionResult> Create()
        {
            var model = new WalletViewModel();
            model.CreatorId = CurrentUser.UserId;
            loadPriceList(model);
            laodCountries(model);
            await setWalletCode(model);
            return View(model);
        }

        [HttpPost]   
        public async Task<IActionResult> Create(WalletViewModel model)
        {
            if (ModelState.IsValid)
            {
                await setWalletCode(model);

                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                var user = _userService.GetById(model.CreatorId);

                bool isAdmin = user.UserType == UserType.Admin ? true : false;

                createWalletCodes(model, isAdmin);

                if (model.CountryIdList != null)
                    addWalletCountry(model);

                var obj = Mapper.Map<Wallet>(model);
                obj.CreatedDate = DateTime.Now;

                if (user.UserType == UserType.SubAdmin)
                {
                    obj.IsApproved = false;
                    obj.IsDeleted = false;
                    setAdminApproveWalletEmail(model.Code, user.Email, user.UserName, null, false);
                }
                else
                {
                    obj.IsApproved = true;
                    obj.IsDeleted = true;
                    setAdminConfirmWalletEmail(model.NumbersOfGenerate, model.Price, model.Code, user.Email, user.UserName, user.Id);
                }

                _walletService.Add(obj);
                _uow.Save();
                if (user.UserType == UserType.SubAdmin)
                    return Json(new { success = true, isAdmin = false, message = BalanceResource.WaletSavedSuccessfully });
                else
                {
                    var confrimModel = new WalletConfirmViewModel
                    {
                        WalletId = model.Id,
                        UserId = user.Id,
                        ExpiryDate = DateTime.Now.AddMinutes(2).ToShortTimeString(),
                        NumbersOfGenerate = model.NumbersOfGenerate,
                        Price = model.Price,
                        Code = model.Code
                    };

                    var result = JsonConvert.SerializeObject(confrimModel);

                    return Json(new { success = true, isAdmin = true, result, message = BalanceResource.ConfirmYourEmail });
                }
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult EmailVerification(string result)
        {
            var model = JsonConvert.DeserializeObject<WalletConfirmViewModel>(result);
            return View(model);
        }

        [HttpPost]
        public IActionResult EmailVerification(WalletConfirmViewModel model)
        {
            if (ModelState.IsValid)
            {
                var verificationCode = Encrypt(model.VerificationCode);
                var emailConfirm = _userEmailConfirmCodeService.GetAll().Where(a => a.UserId == model.UserId && a.Code == verificationCode).FirstOrDefault();
                if (emailConfirm != null)
                {
                    if (emailConfirm.ExpiryDate >= DateTime.UtcNow && emailConfirm.IsUsed == false)
                    {
                        var wallet = _walletService.GetById(model.WalletId);
                        if (wallet != null)
                        {
                            wallet.IsDeleted = false;
                            emailConfirm.IsUsed = true;
                            _uow.Save();
                            return Json(new { success = true, message = BalanceResource.WaletSavedSuccessfully });
                        }
                        else
                            return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
                    }
                    else
                        return Json(new { success = false, message = BalanceResource.EnterVerificationCodeErrorMessage });
                }
                else
                    return Json(new { success = false, message = BalanceResource.EnterVerificationCodeErrorMessage });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [HttpPost]
        public IActionResult ResendVerificationCode(Guid userId, int numbersOfGenerate, float price, int code)
        {
            var user = _userService.GetById(userId);
            if (user != null)
            {
                setAdminConfirmWalletEmail(numbersOfGenerate, price, code, user.Email, user.UserName, user.Id);
                _uow.Save();
                return Json(new { success = true, message = BalanceResource.ConfirmYourEmail });
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
        }

        public IActionResult LoadWalletCodes(Guid id)
        {
            var wallet = _walletService.GetById(id);
            if (wallet != null)
            {
                var user = _userService.GetById(wallet.CreatorId);
                var currentUser = _userService.GetById(CurrentUser.UserId);

                var model = new WalletCodesDetailsViewModel
                {
                    WalletId = wallet.Id,
                    IsApproved = wallet.IsApproved,
                    Price = wallet.Price,
                    WalletNo = wallet.Code,
                    UserName = user.Id == currentUser.Id ? BaseResource.You : user.UserName,
                    IsAdmin = currentUser.UserType == UserType.Admin ? true : false,
                };

                loadWalletCountriesList(model);

                var walletCodesList = _walletCodesService.GetAll().Where(a => a.WalletId == wallet.Id).ToList();
                if (walletCodesList.Any())
                {
                    walletCodesList = walletCodesList.Select(c => { c.WalletCode = Decrypt(c.WalletCode, false); return c; }).ToList();
                    model.WalletCodes = Mapper.Map<List<WalletCodesViewModel>>(walletCodesList);
                }

                return View(model);
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });

        }

        public IActionResult EnableWallet(Guid walletId)
        {
            var wallet = _walletService.GetById(walletId);
            if (wallet != null)
            {
                wallet.IsApproved = true;

                var walletCodesList = _walletCodesService.GetAll().Where(a => a.WalletId == wallet.Id).ToList();

                if (walletCodesList.Any())
                {
                    walletCodesList = walletCodesList.Select(c => { c.IsDisabled = false; return c; }).ToList();
                    walletCodesList = walletCodesList.Select(c => { c.WalletCodeStatus = WalletCodeStatus.Approved; return c; }).ToList();
                }

                _uow.Save();
                return Json(new { success = true, message = BalanceResource.WaletSavedSuccessfully });
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
        }

        public IActionResult DisableAllWalletCodes(Guid walletId)
        {
            var wallet = _walletService.GetById(walletId);
            if (wallet != null)
            {
                var walletCodesList = _walletCodesService.GetAll().Where(a => a.WalletId == wallet.Id && a.IsRedeemed == false && a.IsDisabled == false).ToList();

                if (walletCodesList.Any())
                {
                    var user = _userService.GetById(CurrentUser.UserId);
                    if (user.UserType == UserType.Admin)
                    {
                        walletCodesList = walletCodesList.Select(c => { c.IsDisabled = true; return c; }).ToList();
                        walletCodesList = walletCodesList.Select(c => { c.WalletCodeStatus = WalletCodeStatus.Disabled; return c; }).ToList();
                        _uow.Save();
                        return Json(new { success = true, message = BalanceResource.WaletSavedSuccessfully });
                    }
                    else
                    {
                        walletCodesList = walletCodesList.Select(c => { c.WalletCodeStatus = WalletCodeStatus.WaitingAdminDisable; return c; }).ToList();
                        var codeList = walletCodesList.Select(a => a.WalletCode).ToList();
                        setAdminApproveWalletEmail(wallet.Code, user.Email, user.UserName, codeList, true);
                        _uow.Save();
                        return Json(new { success = true, message = BalanceResource.DisableCodesRequest });
                    }
                }
                else
                    return Json(new { success = false, message = BalanceResource.NoCodeToDisable });
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
        }

        public IActionResult DisableSingleWalletCodes(Guid walletCodeId)
        {
            var walletCode = _walletCodesService.GetById(walletCodeId);
            if (walletCode != null)
            {
                if (walletCode.IsDisabled == true || walletCode.WalletCodeStatus == WalletCodeStatus.WaitingAdminDisable)
                    return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
                else
                {
                    var user = _userService.GetById(CurrentUser.UserId);
                    if (user.UserType == UserType.Admin)
                    {
                        walletCode.IsDisabled = true;
                        walletCode.WalletCodeStatus = WalletCodeStatus.Disabled;
                        _uow.Save();
                        return Json(new { success = true, message = BalanceResource.WaletSavedSuccessfully });
                    }
                    else
                    {
                        walletCode.WalletCodeStatus = WalletCodeStatus.WaitingAdminDisable;
                        var codeList = new List<string>();
                        codeList.Add(walletCode.WalletCode);
                        setAdminApproveWalletEmail(0, user.Email, user.UserName, codeList, true);
                        _uow.Save();
                        return Json(new { success = true, message = BalanceResource.DisableCodesRequest });
                    }
                }
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
        }

        public IActionResult DisableChosenWalletCodes(List<Guid> model)
        {
            if (model.Count() > 0)
            {
                var walletCodesList = _walletCodesService.GetAll().Where(a => a.IsDisabled == false && a.IsRedeemed == false).AsEnumerable();
                if (walletCodesList.Any())
                {
                    var newWalletCodesList = walletCodesList.Join(model, a => a.Id, b => b, (first, second) => first).AsEnumerable();
                    if (walletCodesList.Any())
                    {
                        var user = _userService.GetById(CurrentUser.UserId);
                        if (user.UserType == UserType.Admin)
                        {
                            newWalletCodesList = newWalletCodesList.Select(c => { c.IsDisabled = true; return c; }).ToList();
                            newWalletCodesList = newWalletCodesList.Select(c => { c.WalletCodeStatus = WalletCodeStatus.Disabled; return c; }).ToList();
                            _uow.Save();
                            return Json(new { success = true, message = BalanceResource.WaletSavedSuccessfully });
                        }
                        else
                        {
                            newWalletCodesList = newWalletCodesList.Select(c => { c.WalletCodeStatus = WalletCodeStatus.WaitingAdminDisable; return c; }).ToList();
                            var codeList = newWalletCodesList.Select(a => a.WalletCode).ToList();
                            setAdminApproveWalletEmail(0, user.Email, user.UserName, codeList, true);
                            _uow.Save();
                            return Json(new { success = true, message = BalanceResource.DisableCodesRequest });
                        }
                    }
                    else
                        return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
                }
                else
                    return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
        }

        public IActionResult ApproveDisableSingleWalletCodes(Guid walletCodeId)
        {
            var walletCode = _walletCodesService.GetById(walletCodeId);
            if (walletCode != null)
            {
                walletCode.IsDisabled = true;
                walletCode.WalletCodeStatus = WalletCodeStatus.Disabled;
                _uow.Save();
                return Json(new { success = true, message = BalanceResource.WaletSavedSuccessfully });
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
        }

        public IActionResult RejectDisableSingleWalletCodes(Guid walletCodeId)
        {
            var walletCode = _walletCodesService.GetById(walletCodeId);
            if (walletCode != null)
            {
                walletCode.IsDisabled = false;
                walletCode.WalletCodeStatus = WalletCodeStatus.Approved;
                _uow.Save();
                return Json(new { success = true, message = BalanceResource.WaletSavedSuccessfully });
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
        }

        public IActionResult RejectDisableAllWalletCodes(Guid walletId)
        {
            var wallet = _walletService.GetById(walletId);
            if (wallet != null)
            {
                wallet.IsApproved = true;

                var walletCodesList = _walletCodesService.GetAll().Where(a => a.WalletId == wallet.Id && a.WalletCodeStatus == WalletCodeStatus.WaitingAdminDisable).ToList();

                if (walletCodesList.Any())
                {
                    walletCodesList = walletCodesList.Select(c => { c.IsDisabled = false; return c; }).ToList();
                    walletCodesList = walletCodesList.Select(c => { c.WalletCodeStatus = WalletCodeStatus.Approved; return c; }).ToList();
                    _uow.Save();
                    return Json(new { success = true, message = BalanceResource.WaletSavedSuccessfully });
                }
                else
                    return Json(new { success = false, message = BalanceResource.NoRequestToBlock });
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
        }

        public IActionResult LoadWalletCodeLog(Guid id)
        {
            var walletAssign = _walletAssignService.GetAll().Where(a => a.WalletCodesId == id).FirstOrDefault();
            if (walletAssign != null)
            {
                var walletCode = _walletCodesService.GetAll().Include(a => a.Wallet).Where(a => a.Id == walletAssign.WalletCodesId).FirstOrDefault();

                var walletUserAccount = _walletUserAccountService.GetAll().Include(a => a.User).Where(a => a.UserId == walletAssign.UserId).FirstOrDefault();

                var beforUserWalletAssign = _walletAssignService.GetAll().Include(a => a.WalletCodes.Wallet).Where(a => a.UserId == walletAssign.UserId && a.CreatedDate < walletAssign.CreatedDate);
                float beforeBalance = 0, afterBalance = 0;
                if (beforUserWalletAssign.Any())
                {
                    beforeBalance = beforUserWalletAssign.Sum(a => a.WalletCodes.Wallet.Price);
                    afterBalance = beforeBalance + walletCode.Wallet.Price;
                }
                else
                {
                    beforeBalance = 0;
                    afterBalance = walletCode.Wallet.Price;
                }

                var currentUser = _userService.GetById(CurrentUser.UserId);

                var model = new WalletCodeLogViewModel
                {
                    Email = walletUserAccount.User.Email,
                    UserName = walletUserAccount.User.UserName,
                    UserId = walletUserAccount.User.Id,
                    WalletCode = Decrypt(walletCode.WalletCode, false),
                    WalletCodesId = walletCode.Id,
                    RedeemingDate = walletAssign.CreatedDate,
                    Price = walletCode.Wallet.Price,
                    BeforeBalance = beforeBalance,
                    AfterBalance = afterBalance,
                    CurrentBalance = walletUserAccount.CurrentAmount,
                    Ip = walletAssign.Ip,
                    UserType = currentUser.UserType,
                };

                return View(model);
            }
            else
                return Json(new { success = false, message = BalanceResource.ResendCodeErrorMessage });
        }
        #endregion

        #region Filter
        public IActionResult Filter()
        {
            var model = new WalletCodeFilterViewModel();
            loadWalletCodeStatus(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Filter(WalletCodeFilterViewModel model)
        {
            var result = JsonConvert.SerializeObject(model);
            return Json(new { result });
        }

        public IActionResult SearchResult(string result)
        {
            result = setResult(result);

            var user = _userService.GetById(CurrentUser.UserId);

            var model = new WalletCodeFilterResultViewModel();
            model.Result = result;
            model.IsAdmin = user.UserType == UserType.Admin ? true : false;

            var walletCodesList = _walletCodesService.GetAll().Include(a => a.Wallet).Include(a => a.Wallet.User).Where(a => a.Wallet.IsDeleted == false).ToList();

            if (user.UserType != UserType.Admin)
                walletCodesList = walletCodesList.Where(a => a.Wallet.CreatorId == user.Id).ToList();

            var filterModel = JsonConvert.DeserializeObject<WalletCodeFilterViewModel>(result);
            if (filterModel != null)
            {
                if (!string.IsNullOrEmpty(filterModel.WalletCode))
                    walletCodesList = walletCodesList.Where(a => a.WalletCode == Encrypt(filterModel.WalletCode)).ToList();
                if (!string.IsNullOrEmpty(filterModel.UserName))
                    walletCodesList = walletCodesList.Where(a => a.Wallet.User.UserName.ToLower().Contains(filterModel.UserName.ToLower())).ToList();
                if (!string.IsNullOrEmpty(filterModel.WalletNo.ToString()))
                    walletCodesList = walletCodesList.Where(a => a.Wallet.Code.ToString().Contains(filterModel.WalletNo.ToString())).ToList();
                if (filterModel.CreateDate != null)
                {
                    DateTime date = (DateTime)filterModel.CreateDate;
                    walletCodesList = walletCodesList.Where(a => a.CreatedDate.ToShortDateString() == date.ToShortDateString()).ToList();
                }
                if (!filterModel.WalletCodeStatus.Equals(null))
                {
                    if (filterModel.WalletCodeStatus == WalletCodeStatus.Redeemed)
                        walletCodesList = walletCodesList.Where(a => a.IsRedeemed == true).ToList();
                    else
                        walletCodesList = walletCodesList.Where(a => a.WalletCodeStatus == filterModel.WalletCodeStatus).ToList();
                }
                if (filterModel.Price != null)
                    walletCodesList = walletCodesList.Where(a => a.Wallet.Price == filterModel.Price).ToList();
            }

            walletCodesList = walletCodesList.Select(c => { c.WalletCode = Decrypt(c.WalletCode, false); return c; }).ToList();

            model.WalletCodes = Mapper.Map<List<WalletCodesViewModel>>(walletCodesList);

            return View(model);
        }

        private static string setResult(string result)
        {
            if (result == "{")
                result = string.Empty;
            if (result == null)
                result = string.Empty;
            return result;
        }
        #endregion

        #region Export Codes
        [HttpPost]
        public IActionResult ExportAllCodes(Guid? walletId)
        {
            string keyUploadsRootFolder = setKeyFileUploadPath();

            var user = _userService.GetById(CurrentUser.UserId);

            var name = Guid.NewGuid();
            var fileName = name.ToString() + ".txt";
            FileStream fileStream = System.IO.File.Create($"{keyUploadsRootFolder}\\{fileName}");

            Byte[] newLine = new UTF8Encoding(true).GetBytes("\n");

            fileStream.Write(newLine, 0, newLine.Length);
            fileStream.Write(newLine, 0, newLine.Length);

            Byte[] unSold = new UTF8Encoding(true).GetBytes("UNSOLD CODES:");
            fileStream.Write(unSold, 0, unSold.Length);
            fileStream.Write(newLine, 0, newLine.Length);
            fileStream.Write(newLine, 0, newLine.Length);

            var unSoldCodes = _walletCodesService.GetAll().Include(a => a.Wallet).Where(a => a.IsRedeemed == false);
            if (user.UserType != UserType.Admin)
                unSoldCodes = unSoldCodes.Where(a => a.Wallet.CreatorId == user.Id);

            if (walletId != null && walletId != Guid.Empty)
                unSoldCodes = unSoldCodes.Where(a => a.Wallet.Id == walletId);

            if (unSoldCodes.Any())
            {
                foreach (var item in unSoldCodes)
                {
                    var code = Decrypt(item.WalletCode, false);
                    Byte[] title = new UTF8Encoding(true).GetBytes(code);
                    fileStream.Write(title, 0, title.Length);
                    fileStream.Write(newLine, 0, newLine.Length);
                }
            }

            fileStream.Write(newLine, 0, newLine.Length);
            fileStream.Write(newLine, 0, newLine.Length);

            Byte[] sold = new UTF8Encoding(true).GetBytes("REDEEMED CODES:");
            fileStream.Write(sold, 0, unSold.Length);
            fileStream.Write(newLine, 0, newLine.Length);
            fileStream.Write(newLine, 0, newLine.Length);

            var walletAssignService = _walletAssignService.GetAll().Include(a => a.User).AsEnumerable();
            if (walletAssignService.Any())
            {
                var soldCodes = _walletCodesService.GetAll().Include(a => a.Wallet).Where(a => a.IsRedeemed == true).AsEnumerable();
                if (soldCodes.Any())
                {
                    if (user.UserType != UserType.Admin)
                        soldCodes = soldCodes.Where(a => a.Wallet.CreatorId == user.Id).AsEnumerable();

                    if (walletId != null && walletId != Guid.Empty)
                        soldCodes = soldCodes.Where(a => a.Wallet.Id == walletId);

                    var newSoldCodes = soldCodes.Join(walletAssignService, a => a.Id, b => b.WalletCodesId, (first, second) => new
                    {
                        Code = Decrypt(first.WalletCode, false),
                        RedeemDate = second.CreatedDate.ToShortDateString(),
                        UserName = second.User.UserName,
                        Email = second.User.Email,
                    });

                    foreach (var item in newSoldCodes)
                    {
                        Byte[] title = new UTF8Encoding(true).GetBytes("Code" + item.Code + " redeemed by " + item.UserName + " with email " + item.Email + " on " + item.RedeemDate);
                        fileStream.Write(title, 0, title.Length);
                        fileStream.Write(newLine, 0, newLine.Length);
                    }
                }
            }

            fileStream.Close();
            return Json(new { success = true, fileName = fileName });
        }

        [HttpPost]
        public IActionResult DeleteCodesFile(string fileName)
        {
            string keyUploadsRootFolder = setKeyFileUploadPath();
            var filePath = $"{keyUploadsRootFolder}\\{fileName}";
            _documentHelper.DeleteFile(filePath);
            return Json(new { success = true, message = BaseResource.AllWalletCodesSuccessfullyExported });
        }

        private string setKeyFileUploadPath()
        {
            var emailPhysicalRootPath = _settings.Value.Document.KeyPhysicalRootPath;
            var emailUploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{emailPhysicalRootPath}");
            if (!Directory.Exists(emailUploadsRootFolder))
                Directory.CreateDirectory(emailUploadsRootFolder);

            return emailUploadsRootFolder;
        }
        #endregion

        #region Other Function
        public IActionResult AllWallLog(Guid id)
        {
            return View(model: id);
        }

        private async Task setWalletCode(WalletViewModel model)
        {
            var existCode = _walletService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _walletService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _walletService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _walletService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 100001;
        }

        private void laodCountries(WalletViewModel model)
        {
            var countries = _countryService.GetAll().OrderBy(a => a.Title).AsQueryable();
            model.CountryList = countries.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private void loadPriceList(WalletViewModel model)
        {
            var priceList = new List<SelectListItem>
            {
                new SelectListItem("5$", "5"),
                new SelectListItem("10$", "10"),
                new SelectListItem("20$", "20"),
                new SelectListItem("25$", "25"),
                new SelectListItem("50$", "50"),
                new SelectListItem("100$", "100"),
                new SelectListItem("300$", "300"),
                new SelectListItem("500$", "500"),
                new SelectListItem("1000$", "1000"),
            };

            model.PriceList = priceList;
        }

        private void addWalletCountry(WalletViewModel model)
        {
            if (model.CountryIdList.Count() > 0)
            {
                foreach (var item in model.CountryIdList)
                {
                    var walletCountry = new WalletCountry
                    {
                        Id = Guid.NewGuid(),
                        CountryId = item,
                        WalletId = model.Id,
                        CreatedDate = DateTime.Now
                    };

                    _walletCountryService.Add(walletCountry);
                }
            }
        }

        private void setAdminApproveWalletEmail(int walletCode, string email, string userName, List<string> walletCodesList, bool isDisable)
        {
            var callBackUrl = Url.Action("Index", "Wallet", values: new { Area = "Admin" }, protocol: Request.Scheme);

            var adminUserList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            if (adminUserList.Any())
            {
                foreach (var adminUser in adminUserList)
                {
                    var emailModel = new ApproveWalletEmailViewModel
                    {
                        PageLink = callBackUrl,
                        WalletNo = walletCode.ToString(),
                        CreatorUserName = userName,
                        AdminUserName = adminUser.UserName
                    };

                    if (!isDisable)
                        sendAdminApproveWalletEmail(emailModel, adminUser.Email);
                    else
                    {
                        walletCodesList = walletCodesList.Select(c => { c = Decrypt(c, false); return c; }).ToList();
                        emailModel.WalletCodesList = Mapper.Map<List<string>>(walletCodesList);
                        sendAdminDisableWalletEmail(emailModel, adminUser.Email);
                    }
                }
            }
        }

        private void setAdminConfirmWalletEmail(int numbersOfGenerate, float price, int walletCode, string email, string userName, Guid userId)
        {
            var code = generateEmailConfirmCode(userId);

            var emailModel = new AdminConfirmWalletEmailViewModel
            {
                ExpiryDate = DateTime.Now.AddMinutes(2),
                ConfirmCode = code,
                NumbersOfGenerate = numbersOfGenerate,
                Price = price,
                UserName = userName,
                WalletNo = walletCode.ToString()
            };

            sendAdminConfirmWalletEmail(emailModel, email);
        }

        private void sendAdminApproveWalletEmail(ApproveWalletEmailViewModel model, string email)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("ApproveWalletEmail", model);
            _emailSender.SendEmailAsync(email, "New wallet was created", viewHtml.Result, null);
        }

        private void sendAdminDisableWalletEmail(ApproveWalletEmailViewModel model, string email)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("DisableWalletEmail", model);
            _emailSender.SendEmailAsync(email, "Request to disable wallet code", viewHtml.Result, null);
        }

        private void sendAdminConfirmWalletEmail(AdminConfirmWalletEmailViewModel model, string email)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("ConfirmWalletEmail", model);
            _emailSender.SendEmailAsync(email, "Your verification code to create a wallet", viewHtml.Result, null);
        }

        private void createWalletCodes(WalletViewModel model, bool isAdmin)
        {
            var codeList = new List<string>();
            var existsCodeList = _walletCodesService.GetAll();

            int numbersOfGenerate = 0;
            while (numbersOfGenerate < model.NumbersOfGenerate)
            {
                var code = generateWalletCode();
                if (codeList.Contains(code))
                    continue;
                else
                {
                    code = Encrypt(code);
                    var existsCode = existsCodeList.Where(a => a.WalletCode == code).FirstOrDefault();
                    if (existsCode != null)
                        continue;
                    else
                    {
                        var walletCode = new WalletCodes
                        {
                            Id = Guid.NewGuid(),
                            CreatedDate = DateTime.Now,
                            WalletCode = code,
                            WalletId = model.Id,
                            WalletCodeStatus = isAdmin == true ? WalletCodeStatus.Approved : WalletCodeStatus.WaitingAdminApproval,
                            IsDisabled = isAdmin == true ? false : true,
                        };

                        _walletCodesService.Add(walletCode);
                        codeList.Add(code);
                        numbersOfGenerate++;
                    }
                }
            }
        }

        private string generateWalletCode()
        {
            string code = string.Empty;

            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            for (int i = 0; i < 4; i++)
            {
                var sliceCode = new string(Enumerable.Repeat(chars, 5).Select(s => s[random.Next(s.Length)]).ToArray());

                if (i != 3)
                    code += sliceCode.ToUpper() + "-";
                else
                    code += sliceCode.ToUpper();
            }
            return code;
        }

        private string generateEmailConfirmCode(Guid userId)
        {
            string code = string.Empty;
            Random random = new Random();

            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            code = new string(Enumerable.Repeat(chars, 8).Select(s => s[random.Next(s.Length)]).ToArray());

            var emailConfirm = new UserEmailConfirmCode
            {
                Id = Guid.NewGuid(),
                CreatedDate = DateTime.Now,
                ExpiryDate = DateTime.UtcNow.AddMinutes(2),
                Code = Encrypt(code),
                UserId = userId,
            };

            _userEmailConfirmCodeService.Add(emailConfirm);

            return code;
        }

        private void loadWalletCountriesList(WalletCodesDetailsViewModel model)
        {
            var countriesList = _walletCountryService.GetAll().Include(a => a.Country).Where(a => a.WalletId == model.WalletId).Select(a => a.Country.Title);
            if (countriesList.Any())
            {
                int counter = 1;
                foreach (var item in countriesList)
                {
                    if (counter < countriesList.Count())
                        model.Countries += item.ToUpper() + "-";
                    else
                        model.Countries += item.ToUpper();

                    counter++;
                }
            }
        }

        private void loadWalletCodeStatus(WalletCodeFilterViewModel model)
        {
            model.WalletCodeStatusList = ListHelper.GetEnumItems<WalletCodeStatus>(withSelecteItems: true);
        }
        #endregion
    }
}