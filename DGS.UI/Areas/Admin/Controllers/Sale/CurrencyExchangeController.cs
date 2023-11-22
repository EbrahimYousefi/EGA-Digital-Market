using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;
using DGS.Resource.Resource.Admin.Sale.CurrencyExchange;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Sale
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class CurrencyExchangeController : BaseController
    {
        private ICurrencyExchangeService _currencyExchangeService;
        private IUnitOfWork _uow;
        public CurrencyExchangeController(
            ICurrencyExchangeService currencyExchangeService,
            IUnitOfWork uow)
        {
            _currencyExchangeService = currencyExchangeService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var currencyExchangesList = _currencyExchangeService.GetAll();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                currencyExchangesList = currencyExchangeFilter(filterParameters, currencyExchangesList);
            }
            var pagesCount = await getPagesCount(currencyExchangesList);
            currencyExchangesList = currencyExchangesList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<CurrencyExchangeViewModelList>>(currencyExchangesList);
            var awroGridNuilder = new Agrin2GridBuilder<CurrencyExchangeViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<CurrencyExchange> currencyExchangeFilter(string filterParameters, IQueryable<CurrencyExchange> currencyExchangesList)
        {
            currencyExchangesList = currencyExchangesList.Where(c => c.Rate.Equals(filterParameters) 
                                                            || c.FromCurrency.ToString().ToLower() == filterParameters.ToLower() 
                                                            || c.ToCurrency.ToString().ToLower() == filterParameters.ToLower());
            return currencyExchangesList;
        }

        private async Task<int> getPagesCount(IQueryable<CurrencyExchange> currencyExchangesList)
        {
            var tagsCount = await currencyExchangesList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new CurrencyExchangeViewModel();
            loadCurrencyType(model);
            model.IsEdit = false;
            model.AmountFrom = 100;
            model.AmountTo = 1;
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(CurrencyExchangeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = Mapper.Map<CurrencyExchange>(model);
                obj.CreatedDate = DateTime.UtcNow;
                _currencyExchangeService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = CurrencyExchangeResource.CurrencyExchangeSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _currencyExchangeService.GetById(id);
            var model = Mapper.Map<CurrencyExchangeViewModel>(obj);
            loadCurrencyType(model);
            model.IsEdit = true;
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(CurrencyExchangeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _currencyExchangeService.GetById(model.Id);
                Mapper.Map(model, obj);
                obj.CreatedDate = DateTime.UtcNow;
                _uow.Save();
                return Json(new { success = true, message = CurrencyExchangeResource.CurrencyExchangeEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _currencyExchangeService.GetById(id);
            _currencyExchangeService.Delete(obj);
            _uow.Save();
            return Json(new { success = true, message = CurrencyExchangeResource.CurrencyExchangeDeletedSuccessfully });
        }
        #endregion

        #region Other Function
        private static void loadCurrencyType(CurrencyExchangeViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }
        #endregion
    }
}
