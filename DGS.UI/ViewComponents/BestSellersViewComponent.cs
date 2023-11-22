using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Helper.AuthenticationHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SecurityHelper;
using DGS.UI.ViewModels.Commudity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewComponents
{
    public class BestSellersViewComponent : ViewComponent
    {
        private IUserService _userService;
        private IProductService _productService;
        private IProductUserService _productUserService;
        private IOrderItemService _orderItemService;
        private IWorkContextHelper _workContextHelper;
        private IEntityHelper _entityHelper;
        public Guid UserId { get; set; }

        public BestSellersViewComponent(
            IUserService userService,
            IProductService productService,
            IProductUserService productUserService,
            IOrderItemService orderItemService,
            IWorkContextHelper workContextHelper,
            IEntityHelper entityHelper)
        {
            _userService = userService;
            _productService = productService;
            _productUserService = productUserService;
            _orderItemService = orderItemService;
            _workContextHelper = workContextHelper;
            _entityHelper = entityHelper;
            GetCurrentUser();
        }

        public IViewComponentResult Invoke()
        {
            var models = new List<ProductShowViewModel>();
            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var orderItem = _orderItemService.GetAll().GroupBy(a => a.ProductUserId).Select(x => new { x.Key, Count = x.Count() }).OrderByDescending(a => a.Count);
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

        private void checkIsFavorite(string favoriteCookieValue, ProductShowViewModel currentProduct)
        {
            bool isFavorite = _entityHelper.IsFavorite(favoriteCookieValue, currentProduct.Code.ToString());
            if (isFavorite)
                currentProduct.IsFavorite = true;
        }

        private void GetCurrentUser()
        {
            UserId = _workContextHelper.GetCurrentUser();
        }

        private void getProductCoverImage(ProductShowViewModel currentProduct)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentProduct.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentProduct.Document = Mapper.Map<DocumentViewModel>(defaultDocument);
        }
    }
}
