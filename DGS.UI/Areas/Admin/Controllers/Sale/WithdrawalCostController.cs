using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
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
    public class WithdrawalCostController : BaseController
    {
        private IUserService _userService;
        private IWithdrawalCostService _withdrawalCostService;
        private IWithdrawalPaymentTypesService _withdrawalPaymentTypesService;
        private IUnitOfWork _uow;

        public WithdrawalCostController(
            IUserService userService,
            IWithdrawalCostService withdrawalCostService,
            IWithdrawalPaymentTypesService withdrawalPaymentTypesService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _withdrawalCostService = withdrawalCostService;
            _withdrawalPaymentTypesService = withdrawalPaymentTypesService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<ActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var withdrawalCostList = _withdrawalCostService.GetAll().Include(a => a.WithdrawalPaymentTypes).AsQueryable();

            if (!string.IsNullOrEmpty(filterParameters))
            {
                withdrawalCostList = withdrawalCostFilter(filterParameters, withdrawalCostList);
            }
            var pagesCount = await getPagesCount(withdrawalCostList);
            withdrawalCostList = withdrawalCostList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<WithdrawalCostViewModelList>>(withdrawalCostList);
            var awroGridNuilder = new Agrin2GridBuilder<WithdrawalCostViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<WithdrawalCost> withdrawalCostFilter(string filterParameters, IQueryable<WithdrawalCost> withdrawalCostList)
        {
            withdrawalCostList = withdrawalCostList.Where(c => c.Amount.Equals(filterParameters.ToLower())
                                          || c.ExchangeRate.Equals(filterParameters.ToLower()));
            return withdrawalCostList;
        }

        private async Task<int> getPagesCount(IQueryable<WithdrawalCost> withdrawalCostList)
        {
            var tagsCount = await withdrawalCostList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new WithdrawalCostViewModel();
            loadWithdrawalPaymentTypes(model);
            loadCurrency(model);
            return View(model);
        }

        [HttpPost]    
        public IActionResult Create(WithdrawalCostViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = Mapper.Map<WithdrawalCost>(model);
                obj.CreatedDate = DateTime.Now;
                _withdrawalCostService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = OrderResource.WithdrawalCostSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _withdrawalCostService.GetById(id);
            var model = Mapper.Map<WithdrawalCostViewModel>(obj);
            loadWithdrawalPaymentTypes(model);
            loadCurrency(model);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(WithdrawalCostViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _withdrawalCostService.GetById(model.Id);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = OrderResource.WithdrawalCostEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _withdrawalCostService.GetById(id);
            if (obj != null)
            {
                try
                {
                    _withdrawalCostService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = OrderResource.WithdrawalCostDeletedSuccessfully });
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
        private void loadWithdrawalPaymentTypes(WithdrawalCostViewModel model)
        {
            var product = _withdrawalPaymentTypesService.GetAll();
            model.WithdrawalPaymentTypesList = product.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private void loadCurrency(WithdrawalCostViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }
        #endregion
    }
}
