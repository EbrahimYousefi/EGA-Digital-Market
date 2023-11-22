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
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewComponents
{
    public class RelatedProductViewComponent : ViewComponent
    {
        private IUserService _userService;
        private ICategoryService _categoryService;
        private IProductCategoryService _productCategoryService;
        private IWorkContextHelper _workContextHelper;
        private IEntityHelper _entityHelper;
        public Guid UserId { get; set; }

        public RelatedProductViewComponent(
            IUserService userService,
            ICategoryService categoryService,
            IProductCategoryService productCategoryService,
            IWorkContextHelper workContextHelper,
            IEntityHelper entityHelper)
        {
            _userService = userService;
            _categoryService = categoryService;
            _productCategoryService = productCategoryService;
            _workContextHelper = workContextHelper;
            _entityHelper = entityHelper;
            GetCurrentUser();
        }

        public IViewComponentResult Invoke(IEnumerable<string> categoryTitleList, Guid productId)
        {
            var models = new List<ProductShowViewModel>();
            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var categories = _categoryService.GetAll().AsEnumerable();
            categories = categories.Join(categoryTitleList, a => a.EnglishTitle.ToLower(), b => b.ToLower(), (first, second) => first).AsEnumerable();
            var products = _productCategoryService.GetAll().Include(a => a.Product).Where(a => a.Product.Id != productId && a.Product.IsDeleted == false).AsEnumerable().Join(categories, a => a.CategoryId, b => b.Id, (first, second) => first).Select(a => a.Product).AsEnumerable();
            products = products.GroupBy(a => a.Id).Select(g => g.First()).AsEnumerable();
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
