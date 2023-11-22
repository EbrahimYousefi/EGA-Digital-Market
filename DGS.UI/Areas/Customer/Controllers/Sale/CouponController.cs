using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Areas.Customer.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Services.Notifications;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Customer.Controllers.Sale
{
    [Area("Customer")]
    [SiteSetting]
    [SetLanguage]
    [Authorization(Type = AuthorizationType.CustomerUser)]
    public class CouponController : BaseController
    {
        private ICouponService _couponService;
        private ICouponItemService _couponItemService;
        private ICouponOrderItemService _couponOrderItemService;
        private IProductUserService _productUserService;

        public CouponController(
            ICouponService couponService,
            ICouponItemService couponItemService,
            IProductUserService productUserService,
            IUserService userService,
            ICouponOrderItemService couponOrderItemService,
            IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _couponService = couponService;
            _couponItemService = couponItemService;
            _productUserService = productUserService;
            _couponOrderItemService = couponOrderItemService;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var couponItemList = _couponItemService.GetAll().Include(a => a.Coupon).Where(a => a.UserId == CurrentUser.UserId && a.Coupon.UserId != CurrentUser.UserId).AsEnumerable();
            var couponItemListGroup = couponItemList.GroupBy(g => g.CouponId).Select(g => g.First()).Select(a => a.Coupon);
            IQueryable<Coupon> couponsList = couponItemListGroup.AsQueryable();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                couponsList = couponFilter(filterParameters, couponsList);
            }
            var pagesCount = getPagesCount(couponsList);
            couponsList = couponsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<CustomerCouponViewModelList>>(couponsList);
            checkCouponIsExpired(result);
            var awroGridNuilder = new Agrin2GridBuilder<CustomerCouponViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private void checkCouponIsExpired(List<CustomerCouponViewModelList> result)
        {
            foreach (var item in result)
            {
                if (item.ToDate < DateTime.Now || item.AmountOfUses <= 0)
                    item.CouponStatus = CouponStatus.Expired;
                else
                {
                    var couponItems = _couponItemService.GetAll().Where(a => a.CouponId == item.Id);
                    if (couponItems.Any())
                    {
                        var couponOrderItems = _couponOrderItemService.GetAll().Where(a => a.UserId == CurrentUser.UserId);
                        couponOrderItems = couponOrderItems.Join(couponItems, a => a.CouponItemsId, b => b.Id, (first, second) => first);
                        if (couponOrderItems.Any())
                            if (item.AmountOfUses <= couponOrderItems.Sum(a => a.Quantity))
                                item.CouponStatus = CouponStatus.Expired;
                    }
                }
                if (item.AmountOfUses < 0)
                    item.AmountOfUses = 0;
            }
        }

        private static IQueryable<Coupon> couponFilter(string filterParameters, IQueryable<Coupon> couponsList)
        {
            couponsList = couponsList.Where(c => c.Rate.Equals(filterParameters.ToLower())
                                          || c.CouponName.ToLower().Contains(filterParameters.ToLower())
                                          || c.CouponCode.ToLower().Contains(filterParameters.ToLower())
                                          || c.AmountOfUses.ToString().Equals(filterParameters.ToLower()));
            return couponsList;
        }

        private int getPagesCount(IQueryable<Coupon> couponsList)
        {
            var tagsCount = couponsList.Count();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Detail
        public IActionResult Detail(Guid id)
        {
            var coupon = _couponService.GetById(id);
            var model = Mapper.Map<CustomerCouponDetailViewModel>(coupon);
            var couponItems = _couponItemService.GetAll().Where(a => a.CouponId == id);
            if (couponItems.Any())
            {
                foreach (var couponItem in couponItems)
                {
                    if (couponItem.ProductUserId != null || couponItem.ProductUserId != Guid.Empty)
                    {
                        var productUser = _productUserService.GetAll().Include(p => p.Product).Include(u => u.User).Where(a => a.Id == couponItem.ProductUserId).FirstOrDefault();
                        if (productUser != null)
                        {
                            var couponItemModel = new CustomerCouponItemViewModel()
                            {
                                ProductTitle = productUser.Product.EnglishTitle,
                                UserEmail = productUser.User.Email
                            };
                            model.ItemList.Add(couponItemModel);
                        }
                    }
                }
            }
            return View(model);
        }
        #endregion
    }
}
