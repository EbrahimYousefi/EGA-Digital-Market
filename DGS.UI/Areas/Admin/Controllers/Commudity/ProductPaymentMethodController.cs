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
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Commudity
{
    [Area("Admin")]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    [SetLanguage]
    public class ProductPaymentMethodController : BaseController
    {
        private IUserService _userService;
        private IProductService _productService;
        private IProductPaymentMethodService _productPaymentMethodService;
        private IPaymentMethodService _paymentMethodService;
        private IUnitOfWork _uow;
        public ProductPaymentMethodController(
            IUserService userService,
            IProductService productService,
            IProductPaymentMethodService productPaymentMethodService,
            IPaymentMethodService paymentMethodService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _productService = productService;
            _productPaymentMethodService = productPaymentMethodService;
            _paymentMethodService = paymentMethodService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var productPaymentMethodList = _productPaymentMethodService.GetAll().Include(a => a.Product).Include(a => a.PaymentMethod).OrderByDescending(a => a.CreatedDate).AsQueryable();

            if (!string.IsNullOrEmpty(filterParameters))
                productPaymentMethodList = productPaymentMethod(filterParameters, productPaymentMethodList);

            var newProductPaymentMethodList = productPaymentMethodList.AsEnumerable();
            var productListDistinct = newProductPaymentMethodList.GroupBy(g => g.ProductId).AsEnumerable();

            var productList = productListDistinct.Select(a => new
            {
                Id = a.Select(a => a.Id).First(),
                ProductId = a.Key,
                ProductEnglishTitle = a.Select(a => a.Product.EnglishTitle).First(),
                PaymentMethodTitle = a.Select(i => i.PaymentMethod.Title).Aggregate((i, j) => i + " - " + j),
                CreatedDate = a.Select(a => a.CreatedDate).First()
            }).AsEnumerable();

            var pagesCount = await getPagesCount(productPaymentMethodList);

            productList = productList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);

            var result = Mapper.Map<List<ProductPaymentMethodViewModelList>>(productList);

            pagesCount = pagesCount - result.Count();

            var awroGridNuilder = new Agrin2GridBuilder<ProductPaymentMethodViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private IQueryable<ProductPaymentMethod> productPaymentMethod(string filterParameters, IQueryable<ProductPaymentMethod> result)
        {
            result = result.Where(c => c.Product.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                        || c.PaymentMethod.Title.ToLower().Contains(filterParameters.ToLower()));
            return result;
        }

        private async Task<int> getPagesCount(IQueryable<ProductPaymentMethod> productPaymentMethodList)
        {
            var count = await productPaymentMethodList.CountAsync();
            var pagesCount = count / ElementsCountPerPage + (count % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new ProductPaymentMethodViewModel();
            loadProductList(model, false);
            loadPaymentMethodList(model, false);
            return View(model);
        }

        [HttpPost]
        
        public IActionResult Create(ProductPaymentMethodViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existsProduct = _productPaymentMethodService.GetAll().Where(a => a.ProductId == model.ProductId).FirstOrDefault();
                if (existsProduct == null)
                {
                    if (model.PaymentMethodIds.Count() > 0)
                    {
                        addProductPaymentMethod(model.PaymentMethodIds, model.ProductId);
                        _uow.Save();
                        return Json(new { success = true, message = BaseResource.ItemSavedSuccessfully });
                    }
                    else
                        return Json(new { success = false, message = BaseResource.NoPaymentMethodSelected });
                }
                else
                    return Json(new { success = false, message = BaseResource.PaymentMethodAlreadyExists });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _productPaymentMethodService.GetById(id);
            var model = Mapper.Map<ProductPaymentMethodViewModel>(obj);
            model.IsEdit = true;
            model.CurrentProductId = obj.ProductId;
            loadProductList(model, true);
            loadPaymentMethodList(model, true);
            return View("Create", model);
        }

        [HttpPost]
        
        public IActionResult Edit(ProductPaymentMethodViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existsProduct = _productPaymentMethodService.GetAll().Where(a => a.ProductId == model.ProductId && a.ProductId != model.CurrentProductId).FirstOrDefault();
                if (existsProduct == null)
                {
                    if (model.PaymentMethodIds.Count() > 0)
                    {
                        updatePaymentMethods(model.PaymentMethodIds, model.ProductId);
                        _uow.Save();
                        return Json(new { success = true, message = BaseResource.ItemEditedSuccessfully });
                    }
                    else
                        return Json(new { success = false, message = BaseResource.NoPaymentMethodSelected });
                }
                else
                    return Json(new { success = false, message = BaseResource.PaymentMethodAlreadyExists });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _productPaymentMethodService.GetById(id);
            if (obj != null)
            {
                try
                {
                    var existsPaymentMethodList = _productPaymentMethodService.GetAll().Where(a => a.ProductId == obj.ProductId);
                    if (existsPaymentMethodList.Any())
                        foreach (var item in existsPaymentMethodList)
                            _productPaymentMethodService.Delete(item);

                    _uow.Save();

                    return Json(new { success = true, message = BaseResource.ItemDeletedSuccessfully });
                }
                catch
                {
                    return Json(new { success = false, message = CategoryResource.YouCanNotDeleteThisitem });
                }
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }
        #endregion

        #region Other Function
        private void loadProductList(ProductPaymentMethodViewModel model, bool isEdit)
        {
            var productList = _productService.GetAll().Where(a => a.IsDeleted == false && a.IsPrivate == true).AsEnumerable();
            model.ProductList = productList.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
        }

        private void loadPaymentMethodList(ProductPaymentMethodViewModel model, bool isEdit)
        {
            var paymentMethodList = _paymentMethodService.GetAll().Where(a => a.IsDeleted == false).AsEnumerable();
            model.PaymentMethodList = paymentMethodList.Select(c => new { c.Id, Title = c.Title }).ConvertForDropdown();

            if (isEdit)
            {
                var existsPaymentMethodList = _productPaymentMethodService.GetAll().Include(a => a.PaymentMethod).Where(a => a.ProductId == model.ProductId);
                if (existsPaymentMethodList.Any())
                    model.PaymentMethodIds.AddRange(existsPaymentMethodList.Select(a => a.PaymentMethod.Id));
            }
        }

        private void addProductPaymentMethod(List<Guid> paymentMethodIds, Guid productId)
        {
            if (paymentMethodIds.Any())
            {
                foreach (var item in paymentMethodIds)
                {
                    var obj = new ProductPaymentMethod
                    {
                        Id = Guid.NewGuid(),
                        ProductId = productId,
                        PaymentMethodId = item,
                        CreatedDate = DateTime.Now,
                    };

                    _productPaymentMethodService.Add(obj);
                }
            }

        }

        private void updatePaymentMethods(List<Guid> paymentMethodIds, Guid productId)
        {
            var recentPaymentMethodList = _productPaymentMethodService.GetAll().Where(p => p.ProductId == productId).Select(c => c.PaymentMethodId).ToList();
            if (paymentMethodIds != null)
            {
                var mustBeAddPaymentMethods = paymentMethodIds.Except(recentPaymentMethodList).ToList();
                addProductPaymentMethod(mustBeAddPaymentMethods, productId);
                var mustBeRemovePaymentMethods = recentPaymentMethodList.Except(paymentMethodIds).ToList();
                deleteProductPaymentMethod(mustBeRemovePaymentMethods, productId);
            }
            else
                deleteProductPaymentMethod(recentPaymentMethodList, productId);
        }

        private void deleteProductPaymentMethod(List<Guid> paymentMethodIds, Guid productId)
        {
            if (paymentMethodIds.Count() > 0)
            {
                foreach (var item in paymentMethodIds)
                {
                    var productPaymentMethod = _productPaymentMethodService.GetAll().Where(p => p.ProductId == productId && p.PaymentMethodId == item).FirstOrDefault();
                    _productPaymentMethodService.Delete(productPaymentMethod);
                }
            }
        }
        #endregion
    }
}
