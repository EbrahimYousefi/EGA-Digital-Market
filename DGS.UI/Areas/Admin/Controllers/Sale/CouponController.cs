using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin.Sale.Coupon;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Sale
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
    public class CouponController : BaseController
    {
        private ICouponService _couponService;
        private ICouponItemService _couponItemService;
        private ICouponOrderItemService _couponOrderItemService;
        private IProductUserService _productUserService;
        private IUserService _userService;
        private INotificationsService _notificationsService;
        private IUnitOfWork _uow;

        public CouponController(
            ICouponService couponService,
            ICouponItemService couponItemService,
            ICouponOrderItemService couponOrderItemService,
            IProductUserService productUserService,
            IUserService userService,
            INotificationsService notificationsService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _couponService = couponService;
            _couponItemService = couponItemService;
            _couponOrderItemService = couponOrderItemService;
            _productUserService = productUserService;
            _userService = userService;
            _notificationsService = notificationsService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var couponsList = _couponService.GetAll().Where(a => a.UserId == CurrentUser.UserId);
            if (!string.IsNullOrEmpty(filterParameters))
            {
                couponsList = couponFilter(filterParameters, couponsList);
            }

            var pagesCount = await getPagesCount(couponsList);
            couponsList = couponsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<CouponViewModelList>>(couponsList);
            checkCouponIsExpired(result);
            var awroGridNuilder = new Agrin2GridBuilder<CouponViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static void checkCouponIsExpired(List<CouponViewModelList> result)
        {
            foreach (var item in result)
            {
                if (item.ToDate < DateTime.Now || item.AmountOfUses <= 0)
                    item.CouponStatus = CouponStatus.Expired;
                else
                    item.CouponStatus = CouponStatus.Active;
                if (item.AmountOfUses < 0)
                    item.AmountOfUses = 0;
            }
        }

        private static IQueryable<Coupon> couponFilter(string filterParameters, IQueryable<Coupon> couponsList)
        {
            couponsList = couponsList.Where(c => c.Rate.ToString().Equals(filterParameters.ToLower())
                                          || c.CouponName.ToLower().Contains(filterParameters.ToLower())
                                          || c.CouponCode.ToLower().Contains(filterParameters.ToLower()));
            return couponsList;
        }

        private async Task<int> getPagesCount(IQueryable<Coupon> couponsList)
        {
            var tagsCount = await couponsList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new CouponViewModel();
            loadProductUser(model);
            loadApplyTo(model);
            loadCurrency(model);
            loadCouponType(model);
            loadUserType(model);
            if (model.UserType == UserType.Seller)
                model.CouponType = CouponType.Discount;

            return View(model);
        }

        [HttpPost]  
        public IActionResult Create(CouponViewModel model)
        {

            if (ModelState.IsValid)
            {
                if (model.IsPercentage && (model.Rate <= 0 || model.Rate >= 100))
                    return Json(new { success = false, message = Resource.Resource.BaseResource.InvalidDiscountPercentage });

                if (model.UserType == UserType.Seller && model.CouponType == CouponType.InPersonPayment)
                    return Json(new { success = false, message = Resource.Resource.BaseResource.CouponInvalid });

                if (model.CouponType == CouponType.InPersonPayment && model.ProductUserIdList.Count() == 0)
                    return Json(new { success = false, message = CouponResource.ChoosePhysicalProduct });

                if (model.CouponType == CouponType.InPersonPayment && model.ProductUserIdList.Count() != 0)
                {
                    foreach (var productUserItem in model.ProductUserIdList)
                    {
                        var productUser = _productUserService.GetAll().Include(p => p.Product).Where(a => a.Id == productUserItem).FirstOrDefault();
                        if (productUser.Product.ProductType != ProductType.Physical)
                            return Json(new { success = false, message = CouponResource.InPersonPaymentErrorSelectProduct });
                    }
                }

                if (!string.IsNullOrEmpty(model.SpecificUser))
                {
                    var user = _userService.GetAll().Where(a => a.Email == model.SpecificUser).FirstOrDefault();
                    if (user == null)
                        return Json(new { success = false, message = Resource.Resource.BaseResource.UserNotFound });
                }
                if (model.ToDateStr != null)
                    model.ToDate = Convert.ToDateTime(model.ToDateStr);
                model.FromDate = Convert.ToDateTime(model.FromDateStr);
                if (model.ToDate <= model.FromDate)
                    return Json(new { success = false, message = CouponResource.ExpireDateError });
                var obj = Mapper.Map<Coupon>(model);
                obj.CreatedDate = DateTime.Now;
                obj.UserId = CurrentUser.UserId;
                if (model.ProductUserIdList.Count() > 0)
                    addCouponProductUserItem(model.ProductUserIdList, obj.Id, model.SpecificUser);
                else
                    addCouponIdItem(obj.Id, model.SpecificUser);
                _couponService.Add(obj);
                if (model.CouponType == CouponType.Discount)
                    sendUserCouponNotification(model.SpecificUser, obj.CouponCode, obj.AmountOfUses, obj.ToDate, obj.Id);
                _uow.Save();
                return Json(new { success = true, message = CouponResource.CouponSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _couponService.GetById(id);
            var model = Mapper.Map<CouponViewModel>(obj);
            loadApplyTo(model);
            loadCurrency(model);
            loadCouponType(model);
            loadUserType(model);
            if (model.AmountOfUses < 0)
                model.AmountOfUses = 0;
            loadProductUserId(model);
            loadProductUser(model);
            if (model.ProductUserIdList.Count() > 0)
                model.ApplyTo = ApplyToCoupon.SpecificProduct;
            else
                model.ApplyTo = ApplyToCoupon.AllProducts;

            model.FromDateStr = Convert.ToDateTime(model.FromDate).ToShortDateString();
            if (model.ToDate != null)
                model.ToDateStr = Convert.ToDateTime(model.ToDate).ToShortDateString();

            model.HasSale = checkCouponHasSale(model.Id);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(CouponViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.IsPercentage && (model.Rate <= 0 || model.Rate >= 100))
                    return Json(new { success = false, message = Resource.Resource.BaseResource.InvalidDiscountPercentage });

                if (model.UserType == UserType.Seller && model.CouponType == CouponType.InPersonPayment)
                    return Json(new { success = false, message = Resource.Resource.BaseResource.CouponInvalid });

                if (model.CouponType == CouponType.InPersonPayment && model.ProductUserIdList.Count() == 0)
                    return Json(new { success = false, message = CouponResource.ChoosePhysicalProduct });

                if (model.CouponType == CouponType.InPersonPayment && model.ProductUserIdList.Count() != 0)
                {
                    foreach (var productUserItem in model.ProductUserIdList)
                    {
                        var productUser = _productUserService.GetAll().Include(p => p.Product).Where(a => a.Id == productUserItem).FirstOrDefault();
                        if (productUser.Product.ProductType != ProductType.Physical)
                            return Json(new { success = false, message = CouponResource.InPersonPaymentErrorSelectProduct });
                    }
                }

                if (model.ToDateStr != null)
                    model.ToDate = Convert.ToDateTime(model.ToDateStr);
                model.FromDate = Convert.ToDateTime(model.FromDateStr);
                if (model.ToDate <= model.FromDate)
                    return Json(new { success = false, message = CouponResource.ExpireDateError });
                var obj = _couponService.GetById(model.Id);
                updateProductUser(model, obj.Id);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = CouponResource.CouponEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _couponService.GetById(id);

            var couponItemList = _couponItemService.GetAll().Where(a => a.CouponId == obj.Id).AsEnumerable();
            if (couponItemList.Any())
            {
                var couponOrderItemList = _couponOrderItemService.GetAll().AsEnumerable();
                var usedCouponItemList = couponOrderItemList.Join(couponItemList, a => a.CouponItemsId, b => b.Id, (first, second) => first).AsEnumerable();
                if (usedCouponItemList.Any())
                {
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.CouponCannotBeDeleted });
                }
                else
                {
                    foreach (var item in couponItemList)
                    {
                        _couponItemService.Delete(item);
                    }

                    _couponService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = CouponResource.CouponDeletedSuccessfully });
                }
            }
            else
            {
                _couponService.Delete(obj);
                _uow.Save();
                return Json(new { success = true, message = CouponResource.CouponDeletedSuccessfully });
            }
        }
        #endregion

        #region Other Function
        public JsonResult GenerateCouponCode()
        {
            Random random = new Random();
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var code = new string(Enumerable.Repeat(chars, 10).Select(s => s[random.Next(s.Length)]).ToArray());
            return Json(new { couponCode = code });
        }

        private void loadProductUser(CouponViewModel model)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user.UserType == UserType.Admin)
            {
                var productUserList = _productUserService.GetAll().Include(p => p.Product).Include(u => u.User).Where(p => p.CurrentStatus == Status.Accepted && p.IsCanCouponGenerate == true);
                model.ProductUserList = productUserList.Select(a => new { a.Id, Title = a.Product.EnglishTitle + " from seller " + a.User.UserName }).ConvertForDropdown();
            }
            else if (user.UserType == UserType.Seller)
            {
                var productUserList = _productUserService.GetAll().Include(p => p.Product).Where(u => u.UserId == CurrentUser.UserId && u.CurrentStatus == Status.Accepted);
                model.ProductUserList = productUserList.Select(a => new { a.Id, Title = a.Product.EnglishTitle }).ConvertForDropdown();
            }
        }

        public void addCouponProductUserItem(List<Guid?> productUserIds, Guid couponId, string userEmail)
        {
            if (productUserIds.Count() > 0)
            {
                foreach (var productUserIdItem in productUserIds)
                {
                    var couponItem = new CouponItems
                    {
                        Id = Guid.NewGuid(),
                        ProductUserId = productUserIdItem,
                        CouponId = couponId,
                        CreatedDate = DateTime.Now

                    };
                    getUserId(userEmail, couponItem);
                    _couponItemService.Add(couponItem);
                }
            }
            if (string.IsNullOrEmpty(userEmail))
            {
                var recentCouponItem = _couponItemService.GetAll().Where(a => a.CouponId == couponId && (a.ProductUserId != null && a.ProductUserId != Guid.Empty)).AsEnumerable();
                if (recentCouponItem.Any())
                {
                    foreach (var item in recentCouponItem)
                    {
                        item.UserId = null;
                        _couponItemService.Edit(item);
                    }
                }
            }
            else
            {
                var recentCouponItem = _couponItemService.GetAll().Where(a => a.CouponId == couponId && (a.ProductUserId != null && a.ProductUserId != Guid.Empty)).AsEnumerable();
                if (recentCouponItem.Any())
                {
                    foreach (var item in recentCouponItem)
                    {
                        var user = _userService.GetAll().Where(u => u.Email == userEmail).FirstOrDefault();
                        if (user != null)
                            item.UserId = user.Id;
                        _couponItemService.Edit(item);
                    }
                }
            }
        }

        public void addCouponIdItem(Guid couponId, string userEmail)
        {
            var couponItem = new CouponItems
            {
                Id = Guid.NewGuid(),
                CouponId = couponId,
                CreatedDate = DateTime.Now
            };
            getUserId(userEmail, couponItem);
            _couponItemService.Add(couponItem);
        }

        private void updateProductUser(CouponViewModel model, Guid couponId)
        {
            var recentProductUser = _couponItemService.GetAll().Where(a => a.CouponId == couponId && (a.ProductUserId != null && a.ProductUserId != Guid.Empty)).Select(c => c.ProductUserId).ToList();
            if (!recentProductUser.Any() && model.ProductUserIdList.Count() > 0)
                deleteCouponIdItem(couponId);
            else if (recentProductUser.Any() && model.ProductUserIdList.Count() == 0)
                addCouponIdItem(couponId, model.SpecificUser);

            if (model.ProductUserIdList.Count() > 0)
            {
                var mustBeAddProductUser = model.ProductUserIdList.Except(recentProductUser).ToList();
                addCouponProductUserItem(mustBeAddProductUser, couponId, model.SpecificUser);
                var mustBeRemoveProductUser = recentProductUser.Except(model.ProductUserIdList).ToList();
                deleteCouponProductUserItem(mustBeRemoveProductUser, couponId);
            }
            else
            {
                updateCouponIdItem(model.Id, model.SpecificUser);
                deleteCouponProductUserItem(recentProductUser, couponId);
            }
        }

        public void updateCouponIdItem(Guid couponId, string userEmail)
        {
            if (!string.IsNullOrEmpty(userEmail))
            {
                var recentCouponItem = _couponItemService.GetAll().Where(a => a.CouponId == couponId).AsEnumerable();
                if (recentCouponItem.Any())
                {
                    foreach (var item in recentCouponItem)
                    {
                        var user = _userService.GetAll().Where(u => u.Email == userEmail).FirstOrDefault();
                        if (user != null)
                            item.UserId = user.Id;
                        _couponItemService.Edit(item);
                    }
                }
            }
            else
            {
                var recentCouponItem = _couponItemService.GetAll().Where(a => a.CouponId == couponId).AsEnumerable();
                if (recentCouponItem.Any())
                {
                    foreach (var item in recentCouponItem)
                    {
                        item.UserId = null;
                        _couponItemService.Edit(item);
                    }
                }
            }
        }

        public void deleteCouponIdItem(Guid couponId)
        {
            var coupon = _couponItemService.GetAll().Where(a => a.CouponId == couponId && (a.ProductUserId == null || a.ProductUserId == Guid.Empty)).FirstOrDefault();
            if (coupon != null)
                _couponItemService.Delete(coupon);
        }

        public void deleteCouponProductUserItem(List<Guid?> productUserIds, Guid couponId)
        {
            if (productUserIds.Count() > 0)
            {
                foreach (var productUserItem in productUserIds)
                {
                    var productCategory = _couponItemService.GetAll().Where(p => p.ProductUserId == productUserItem && p.CouponId == couponId).FirstOrDefault();
                    _couponItemService.Delete(productCategory);
                }
            }
        }

        public void loadProductUserId(CouponViewModel model)
        {
            var productUserId = _couponItemService.GetAll().Where(a => a.CouponId == model.Id && (a.ProductUserId != null && a.ProductUserId != Guid.Empty)).Select(a => a.ProductUserId).AsEnumerable();
            if (productUserId.Any())
                model.ProductUserIdList = Mapper.Map<List<Guid?>>(productUserId);

            var userId = _couponItemService.GetAll().Where(a => a.CouponId == model.Id).Select(a => a.UserId).FirstOrDefault();
            if (userId != null && userId != Guid.Empty)
            {
                var user = _userService.GetById((Guid)userId);
                if (user != null)
                    model.SpecificUser = user.Email;
            }
        }

        private void loadCurrency(CouponViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }

        private void loadCouponType(CouponViewModel model)
        {
            model.CouponTypeList = ListHelper.GetEnumItems<CouponType>(withSelecteItems: true);
        }

        private void loadApplyTo(CouponViewModel model)
        {
            model.ApplyToList = ListHelper.GetEnumIntItems<ApplyToCoupon>(withSelectedItems: true);
        }

        private void loadUserType(CouponViewModel model)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            model.UserType = user.UserType;
        }

        private void getUserId(string userEmail, CouponItems couponItem)
        {
            if (!string.IsNullOrEmpty(userEmail))
            {
                var user = _userService.GetAll().Where(u => u.Email == userEmail).FirstOrDefault();
                if (user != null)
                    couponItem.UserId = user.Id;
            }
            else
                updateCouponIdItem(couponItem.Id, userEmail);
        }

        private void sendUserCouponNotification(string userEmail, string couponCode, int amountOfUses, DateTime? expireDate, Guid couponId)
        {
            if (!string.IsNullOrEmpty(userEmail))
            {
                var user = _userService.GetAll().Where(a => a.Email == userEmail).FirstOrDefault();
                if (user != null)
                {
                    var model = new SendNotificationViewModel
                    {
                        Id = Guid.NewGuid(),
                        From = CurrentUser.UserId,
                        To = user.Id,
                        Date = DateTime.UtcNow,
                        Title = NotificationMessageResource.UserReceivedCoupnTitle,
                        Message = String.Format(NotificationMessageResource.UserReceivedCoupnMessage, couponCode, amountOfUses, expireDate),
                        NotificationType = NotificationType.Typical,
                        EntityType = EntityType.CustomerCouponList,
                        RelatedId = couponId,
                    };

                    _notificationsService.SendNotification(model);
                }
            }
        }

        private bool checkCouponHasSale(Guid couponId)
        {
            var isUsed = false;
            var allCouponUsed = _couponOrderItemService.GetAll().Include(a => a.CouponItems);
            if (allCouponUsed.Any())
            {
                var currentCouponIsUsed = allCouponUsed.Select(a => a.CouponItems).AsEnumerable();
                if (currentCouponIsUsed.Any())
                {
                    var usedCoupon = currentCouponIsUsed.Where(a => a.CouponId == couponId).Any();
                    isUsed = usedCoupon;
                }
            }

            return isUsed;
        }
        #endregion
    }
}
