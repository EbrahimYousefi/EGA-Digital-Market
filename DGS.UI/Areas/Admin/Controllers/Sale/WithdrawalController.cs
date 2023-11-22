using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.CategoryHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Sale
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class WithdrawalController : BaseController
    {
        private IUserService _userService;
        private IWithdrawalService _withdrawalService;
        private IProductService _productService;
        private IProductCategoryService _productCategoryService;
        private ICategoryHelper _categoryHelper;
        private IUnitOfWork _uow;

        public WithdrawalController(
            IUserService userService,
            IWithdrawalService withdrawalService,
            IProductService productService,
            IProductCategoryService productCategoryService,
            ICategoryHelper categoryHelper,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _withdrawalService = withdrawalService;
            _productService = productService;
            _productCategoryService = productCategoryService;
            _categoryHelper = categoryHelper;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var withdrawalList = _withdrawalService.GetAll().Include(a => a.Category).Include(a => a.Product).AsQueryable();

            if (!string.IsNullOrEmpty(filterParameters))
            {
                withdrawalList = withdrawalFilter(filterParameters, withdrawalList);
            }
            var pagesCount = await getPagesCount(withdrawalList);
            withdrawalList = withdrawalList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<WithdrawalViewModelList>>(withdrawalList);
            var awroGridNuilder = new Agrin2GridBuilder<WithdrawalViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Withdrawal> withdrawalFilter(string filterParameters, IQueryable<Withdrawal> withdrawalList)
        {
            withdrawalList = withdrawalList.Where(c => c.Product.EnglishTitle.ToString().Equals(filterParameters.ToLower())
                                          || c.Category.EnglishTitle.ToString().Contains(filterParameters.ToLower())
                                          || c.WithdrawalTime.Equals(filterParameters.ToLower()));
            return withdrawalList;
        }

        private async Task<int> getPagesCount(IQueryable<Withdrawal> withdrawalList)
        {
            var tagsCount = await withdrawalList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new WithdrawalViewModel();
            loadProduct(model);
            loadCategory(model);
            loadApplyTo(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(WithdrawalViewModel model)
        {
            if (ModelState.IsValid)
            {
                checkApplyTo(model);
                applyWithdrawalTime(model);
                var obj = Mapper.Map<Withdrawal>(model);
                obj.CreatedDate = DateTime.Now;
                _withdrawalService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = OrderResource.WithdrawalTimeSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _withdrawalService.GetById(id);
            var model = Mapper.Map<WithdrawalViewModel>(obj);
            if (model.ProductId != null && model.ProductId != Guid.Empty)
                model.ApplyTo = ApplyTo.SpecificProduct;
            else if (model.CategoryId != null && model.CategoryId != Guid.Empty)
                model.ApplyTo = ApplyTo.SpecificCategory;
            else
                model.ApplyTo = ApplyTo.AllProduct;
            loadProduct(model);
            loadCategory(model);
            loadApplyTo(model);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(WithdrawalViewModel model)
        {
            if (ModelState.IsValid)
            {
                checkApplyTo(model);
                var obj = _withdrawalService.GetById(model.Id);
                bool isChange = checkWithdrawalTimeChange(model, obj);
                if (isChange)
                    applyWithdrawalTime(model);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = OrderResource.WithdrawalEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _withdrawalService.GetById(id);
            if (obj != null)
            {
                try
                {
                    _withdrawalService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = OrderResource.WithdrawalDeletedSuccessfully });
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
        private void loadProduct(WithdrawalViewModel model)
        {
            var product = _productService.GetAll().Where(a => a.Status == Status.Accepted);
            model.ProductList = product.Select(a => new { a.Id, Title = a.EnglishTitle }).ConvertForDropdown();
        }

        private void loadCategory(WithdrawalViewModel model)
        {
            var lastLevelCategory = _categoryHelper.GetLastLevelCategory();
            model.CategoryList = lastLevelCategory.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
        }

        private void loadApplyTo(WithdrawalViewModel model)
        {
            model.ApplyToList = ListHelper.GetEnumItems<ApplyTo>(withSelecteItems: true);
        }

        private void checkApplyTo(WithdrawalViewModel model)
        {
            if (model.ApplyTo == ApplyTo.AllProduct)
            {
                model.CategoryId = null;
                model.ProductId = null;
            }
            else if (model.ApplyTo == ApplyTo.SpecificProduct)
                model.CategoryId = null;
            else if (model.ApplyTo == ApplyTo.SpecificCategory)
                model.ProductId = null;
        }

        private void applyWithdrawalTime(WithdrawalViewModel model)
        {
            if (model.ApplyTo == ApplyTo.AllProduct)
            {
                var productList = _productService.GetAll().Where(a => a.Status == Status.Accepted && a.WithdrawalTime == 0).ToList();
                if (productList.Count() > 0)
                    productList = productList.Select(c => { c.WithdrawalTime = model.WithdrawalTime; return c; }).ToList();
            }
            else if (model.ApplyTo == ApplyTo.SpecificCategory)
            {
                var productList = _productCategoryService.GetAll().Include(p => p.Product).Where(a => a.CategoryId == model.CategoryId && a.Product.WithdrawalTime == 0).Select(a => a.Product).ToList();
                if (productList.Count() > 0)
                    productList = productList.Select(c => { c.WithdrawalTime = model.WithdrawalTime; return c; }).ToList();
            }
            else if (model.ApplyTo == ApplyTo.SpecificProduct)
            {
                var product = _productService.GetById((Guid)model.ProductId);
                if (product != null)
                    product.WithdrawalTime = model.WithdrawalTime;
            }
        }

        private bool checkWithdrawalTimeChange(WithdrawalViewModel model, Withdrawal withdrawal)
        {
            if (model.WithdrawalTime != withdrawal.WithdrawalTime || model.ProductId != withdrawal.ProductId
                || model.CategoryId != withdrawal.CategoryId)
                return true;
            else
                return true;
        }
        #endregion
    }

}
