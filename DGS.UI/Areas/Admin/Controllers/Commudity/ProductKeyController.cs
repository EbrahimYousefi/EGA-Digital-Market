using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Helper.UIHelper.Grid;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Resource.Resource;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Commudity
{
    [Area("Admin")]
    [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
    [SiteSetting]
    [SetLanguage]
    public class ProductKeyController : BaseController
    {
        private IProductKeyService _productKeyService;
        private IOrderItemService _orderItemService;
        private IProductUserService _productUserService;

        public ProductKeyController(
            IProductKeyService productKeyService,
            IOrderItemService orderItemService,
            IProductUserService productUserService)
        {
            _productKeyService = productKeyService;
            _orderItemService = orderItemService;
            _productUserService = productUserService;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult List(Guid productUserId, string filterParameters)
        {
            var productKey = _productKeyService.GetAll().Where(p => p.ProductUserId == productUserId && p.IsExpired == false);
            foreach (var item in productKey)
                item.Key = Decrypt(item.Key, true);
            var result = Mapper.Map<List<ProductUserKeyViewModel>>(productKey);
            return new Agrin2JGrid2Builder<ProductUserKeyViewModel>(result);
        }

        public IActionResult AdminList(Guid productUserId, string filterParameters)
        {
            var productKey = _productKeyService.GetAll().Where(p => p.ProductUserId == productUserId && p.IsExpired == false);
            foreach (var item in productKey)
                item.Key = Decrypt(item.Key, true);
            var result = Mapper.Map<List<AdminProductUserKeyViewModel>>(productKey);
            return new Agrin2JGrid2Builder<AdminProductUserKeyViewModel>(result);
        }

        public IActionResult SoldList(Guid productUserId)
        {
            var productUser = _productUserService.GetById(productUserId);

            var orderItemList = _orderItemService.GetAll().Include(a => a.Order.User).Where(a => a.ProductUserId == productUserId && a.ProductKeyId != null && a.ProductKeyId != Guid.Empty && a.OrderStatus == OrderStatus.Paid);
            var productKeyList = _productKeyService.GetAll().Where(p => p.ProductUserId == productUserId && p.IsExpired == true);

            var productKeyOrderItem = productKeyList.Join(orderItemList, a => a.Id, b => b.ProductKeyId, (first, second) => new
            {
                Key = first.ProductKeyType == ProductKeyType.TextKey ? $"<span><i class='fa fa-key mr-5' aria-hidden='true' style = 'color: #1BC5BD;'></i>{Decrypt(first.Key, true)}</span>" : "<a onclick = downloadFile(\"" + productUser.Code + "\",\"" + "ProductUser" + "\",\"" + Decrypt(first.Key, true) + "\") style = 'cursor: pointer'><i style = 'color: #1BC5BD;' class='fa fa-arrow-alt-circle-down mr-5'></i>'" + BaseResource.DownloadLink + "'</a>",
                Email = second.Order.User.Email,
                CreatedDate = second.CreatedDate,
                Id = second.Id
            });

            var models = Mapper.Map<List<SoldProductUserKeyViewModel>>(productKeyOrderItem);

            models = models.OrderByDescending(a => a.CreatedDate).ToList();

            return View(models);
        }
        #endregion

        #region Delete
        public IActionResult Delete(Guid id)
        {
            return Json(new { success = true });
        }
        #endregion
    }
}
