using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Balance;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Balance;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Customer.ViewModels.Balance;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.HttpHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Customer.Controllers.Balance
{
    [Area("Customer")]
    [SiteSetting]
    [SetLanguage]
    [Authorization(Type = AuthorizationType.CustomerUser)]
    public class WalletUserController : BaseController
    {
        private IUserService _userService;
        private IUserAddressService _userAddressService;
        private IUserBlockHistoryService _userBlockHistoryService;
        private IWalletUserAccountService _walletUserAccountService;
        private IWalletCodesService _walletCodesService;
        private IWalletAssignService _walletAssignService;
        private IWalletService _walletService;
        private IWalletCountryService _walletCountryService;
        private IClientIP _clientIP;
        private IUserHub _userHub;
        private IEntityHelper _entityHelper;
        private IUnitOfWork _uow;
        public WalletUserController(
            IUserService userService,
            IUserAddressService userAddressService,
            IUserBlockHistoryService userBlockHistoryService,
            IWalletUserAccountService walletUserAccountService,
            IWalletCodesService walletCodesService,
            IClientIP clientIP,
            IWalletAssignService walletAssignService,
            IWalletService walletService,
            IWalletCountryService walletCountryService,
            IUserHub userHub,
            IEntityHelper entityHelper,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _userAddressService = userAddressService;
            _userBlockHistoryService = userBlockHistoryService;
            _walletUserAccountService = walletUserAccountService;
            _walletCodesService = walletCodesService;
            _walletAssignService = walletAssignService;
            _walletService = walletService;
            _walletCountryService = walletCountryService;
            _clientIP = clientIP;
            _userHub = userHub;
            _entityHelper = entityHelper;
            _uow = uow;
        }

        #region Index
        public IActionResult Index(bool inIndex = false)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = new WalletUserViewModel();

                var userWalletAccount = _walletUserAccountService.GetAll().Where(a => a.UserId == user.Id).FirstOrDefault();
                if (userWalletAccount != null)
                {
                    model = Mapper.Map<WalletUserViewModel>(userWalletAccount);
                    model.CurrentAmount = _entityHelper.ConvertFloatValueToTwoDigit(model.CurrentAmount);
                }

                model.InIndex = inIndex;
                return View(model);
            }
            else
                return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        [HttpPost]
        public IActionResult TopUpUserWallet(string walletCode)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var walletCodes = _walletCodesService.GetAll().Include(a => a.Wallet).Where(a => a.WalletCode == Encrypt(walletCode)).FirstOrDefault();
                if (walletCodes != null)
                {
                    if (!walletCodes.IsRedeemed)
                    {
                        if (walletCodes.IsDisabled == true || walletCodes.WalletCodeStatus != WalletCodeStatus.Approved || walletCodes.Wallet.IsApproved == false || walletCodes.Wallet.IsDeleted == true)
                        {
                            if (walletCodes.WalletCodeStatus == WalletCodeStatus.WaitingAdminDisable)
                                return Json(new { success = false, message = DGS.Resource.Resource.Admin.BaseResource.InvalidCodeTryAgain });
                            else
                                return Json(new { success = false, message = DGS.Resource.Resource.Admin.BaseResource.InvalidCode });
                        }
                        else
                        {
                            var walletCountryList = _walletCountryService.GetAll().Where(a => a.WalletId == walletCodes.Wallet.Id);
                            if (walletCountryList.Any())
                            {
                                var userAddress = _userAddressService.GetAll().Where(a => a.UserId == user.Id && a.AddressType == AddressType.DefaultAddress && a.IsDefault == true).FirstOrDefault();
                                if (userAddress != null)
                                {
                                    var existsCountry = walletCountryList.Where(a => a.CountryId == userAddress.CountryId).FirstOrDefault();
                                    if (existsCountry == null)
                                        return Json(new { success = false, message = DGS.Resource.Resource.Admin.BaseResource.InvalidCode });
                                }
                                else
                                    return Json(new { success = false, message = DGS.Resource.Resource.Admin.BaseResource.InvalidCode });
                            }

                            walletCodes.IsRedeemed = true;
                            user.NumberOfAttempt = 0;

                            var ip = _clientIP.GetClientIPAddress(HttpContext);

                            var walletAssign = new WalletAssign
                            {
                                Id = Guid.NewGuid(),
                                CreatedDate = DateTime.UtcNow,
                                UserId = user.Id,
                                WalletCodesId = walletCodes.Id,
                                Ip = ip,
                            };

                            _walletAssignService.Add(walletAssign);

                            float currentAmount = 0;

                            var CurrentWalletUserAccount = _walletUserAccountService.GetAll().Where(a => a.UserId == user.Id).FirstOrDefault();
                            if (CurrentWalletUserAccount != null)
                            {
                                CurrentWalletUserAccount.CurrentAmount = CurrentWalletUserAccount.CurrentAmount + walletCodes.Wallet.Price;
                                currentAmount = CurrentWalletUserAccount.CurrentAmount;
                            }
                            else
                            {
                                var walletUserAccount = new WalletUserAccount
                                {
                                    Id = Guid.NewGuid(),
                                    CreatedDate = DateTime.Now,
                                    CurrentAmount = walletCodes.Wallet.Price,
                                    UserId = user.Id
                                };

                                _walletUserAccountService.Add(walletUserAccount);

                                currentAmount = walletCodes.Wallet.Price;
                            }

                            _uow.Save();
                            return Json(new { success = true, currentAmount, message = String.Format(DGS.Resource.Resource.Admin.BaseResource.WalletCharged, walletCodes.Wallet.Price) });
                        }
                    }
                    else
                        return Json(new { success = false, message = DGS.Resource.Resource.Admin.BaseResource.YourKeyHasBeenRedeemedBefore });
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
                            BockReason = "Number of attempts for wallet code exceeded",
                            CreatedDate = DateTime.Now,
                        };

                        _userBlockHistoryService.Add(userBlockHistory);

                        _userHub.SignOutUser(user.Id.ToString());
                    }
                    _uow.Save();
                    return Json(new { success = false, message = "Invalid code" });
                }
            }
            else
                return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
        }

        public IActionResult WalletLog()
        {
            return View();
        }

        public IActionResult WalletHistory()
        {
            return View();
        }

        public async Task<IActionResult> WalletHistoryList(int pageNumber = 1, string filterParameters = null)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var walletAssignList = _walletAssignService.GetAll().Include(a => a.User).Include(a => a.WalletCodes).Include(a => a.WalletCodes.Wallet).Where(a => a.UserId == user.Id).AsQueryable();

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
            walletAssignList = walletAssignList.Where(c => c.WalletCodes.WalletCode.Equals(filterParameters.ToLower()));
            return walletAssignList;
        }

        private async Task<int> getPagesCount(IQueryable<WalletAssign> walletAssignList)
        {
            var walletAssignCount = await walletAssignList.CountAsync();
            var pagesCount = walletAssignCount / ElementsCountPerPage + (walletAssignCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion
    }
}
