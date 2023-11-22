using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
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
    public class WithdrawalPaymentTypesController : BaseController
    {
        private IUserService _userService;
        private IWithdrawalPaymentTypesService _withdrawalPaymentTypesService;
        private IUnitOfWork _uow;

        public WithdrawalPaymentTypesController(
            IUserService userService,
            IWithdrawalPaymentTypesService withdrawalPaymentTypesService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _withdrawalPaymentTypesService = withdrawalPaymentTypesService;
            _uow = uow;
        }

        #region Index
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult Index()
        {
            return View();
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public async Task<ActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var withdrawalPaymentTypeList = _withdrawalPaymentTypesService.GetAll();

            if (!string.IsNullOrEmpty(filterParameters))
            {
                withdrawalPaymentTypeList = withdrawalPaymentTypeFilter(filterParameters, withdrawalPaymentTypeList);
            }
            var pagesCount = await getPagesCount(withdrawalPaymentTypeList);
            withdrawalPaymentTypeList = withdrawalPaymentTypeList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<WithdrawalPaymentTypesViewModelList>>(withdrawalPaymentTypeList);
            var awroGridNuilder = new Agrin2GridBuilder<WithdrawalPaymentTypesViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<WithdrawalPaymentTypes> withdrawalPaymentTypeFilter(string filterParameters, IQueryable<WithdrawalPaymentTypes> withdrawalPaymentTypeList)
        {
            withdrawalPaymentTypeList = withdrawalPaymentTypeList.Where(c => c.Title.ToLower().Contains(filterParameters.ToLower()));
            return withdrawalPaymentTypeList;
        }

        private async Task<int> getPagesCount(IQueryable<WithdrawalPaymentTypes> withdrawalPaymentTypeList)
        {
            var tagsCount = await withdrawalPaymentTypeList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        public IActionResult Create()
        {
            var model = new WithdrawalPaymentTypesViewModel();
            return View(model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        [HttpPost]
        
        public IActionResult Create(WithdrawalPaymentTypesViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = Mapper.Map<WithdrawalPaymentTypes>(model);
                obj.CreatedDate = DateTime.Now;
                _withdrawalPaymentTypesService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = OrderResource.WithdrawalPaymentTypeSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        public IActionResult Edit(Guid id)
        {
            var obj = _withdrawalPaymentTypesService.GetById(id);
            var model = Mapper.Map<WithdrawalPaymentTypesViewModel>(obj);
            return View("Create", model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        [HttpPost]
        
        public IActionResult Edit(WithdrawalPaymentTypesViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _withdrawalPaymentTypesService.GetById(model.Id);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = OrderResource.WithdrawalPaymentTypeEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _withdrawalPaymentTypesService.GetById(id);
            if (obj != null)
            {
                try
                {
                    _withdrawalPaymentTypesService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = OrderResource.WithdrawalPaymentTypeDeletedSuccessfully });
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
    }
}
