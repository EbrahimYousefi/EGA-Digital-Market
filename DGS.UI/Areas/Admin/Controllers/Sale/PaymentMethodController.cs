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
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Sale.Payment;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Sale
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class PaymentMethodController : BaseController
    {
        private IPaymentMethodService _paymentMethodService;
        private IUnitOfWork _uow;
        public PaymentMethodController(
            IPaymentMethodService paymentMethodService,
            IUnitOfWork uow)
        {
            _paymentMethodService = paymentMethodService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var paymentMethodList = _paymentMethodService.GetAll();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                paymentMethodList = paymentMethodFilter(filterParameters, paymentMethodList);
            }
            var pagesCount = await getPagesCount(paymentMethodList);
            paymentMethodList = paymentMethodList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<PaymentMethodViewModelList>>(paymentMethodList);
            var awroGridNuilder = new Agrin2GridBuilder<PaymentMethodViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<PaymentMethod> paymentMethodFilter(string filterParameters, IQueryable<PaymentMethod> paymentMethodList)
        {
            paymentMethodList = paymentMethodList.Where(c => c.Title.ToLower().Contains(filterParameters.ToLower()));
            return paymentMethodList;
        }

        private async Task<int> getPagesCount(IQueryable<PaymentMethod> paymentMethodList)
        {
            var paymentMethodCount = await paymentMethodList.CountAsync();
            var pagesCount = paymentMethodCount / ElementsCountPerPage + (paymentMethodCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new PaymentMethodViewModel();
            loadPaymentType(model);
            model.VerificationAmount = 0;
            return View(model);
        }

        [HttpPost]      
        public IActionResult Create(PaymentMethodViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool isDuplicate = checkPaymentMethod(model, false);
                if (isDuplicate)
                    return Json(new { success = false, message = PaymentResource.PaymentMethodIsDuplicate });

                if (model.NeedVerificationAmount && model.VerificationAmount == null)
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.InvalidVerificationAmount });

                var obj = Mapper.Map<PaymentMethod>(model);
                obj.CreatedDate = DateTime.Now;

                if (!model.NeedVerificationAmount)
                    obj.VerificationAmount = null;

                _paymentMethodService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = PaymentResource.PaymentMethodSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _paymentMethodService.GetById(id);
            var model = Mapper.Map<PaymentMethodViewModel>(obj);
            model.CurrentPaymentType = (PaymentType)model.PaymentType;
            loadPaymentType(model);

            if (!model.NeedVerificationAmount)
                model.VerificationAmount = 0;

            return View("Create", model);
        }

        [HttpPost]       
        public IActionResult Edit(PaymentMethodViewModel model)
        {
            if (ModelState.IsValid)
            {
                bool isDuplicate = checkPaymentMethod(model, true);
                if (isDuplicate)
                    return Json(new { success = false, message = PaymentResource.PaymentMethodIsDuplicate });

                if (model.NeedVerificationAmount && model.VerificationAmount == null)
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.InvalidVerificationAmount });

                var obj = _paymentMethodService.GetById(model.Id);

                Mapper.Map(model, obj);

                if (!model.NeedVerificationAmount)
                    obj.VerificationAmount = null;

                    _uow.Save();
                return Json(new { success = true, message = PaymentResource.PaymentMethodEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _paymentMethodService.GetById(id);
            if (obj != null)
            {
                try
                {
                    _paymentMethodService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = PaymentResource.PaymentMethodDeletedSuccessfully });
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
        private void loadPaymentType(PaymentMethodViewModel model)
        {
            model.PaymentTypeList = ListHelper.GetEnumItems<PaymentType>(withSelecteItems: true);
        }

        private bool checkPaymentMethod(PaymentMethodViewModel model, bool isEdit)
        {
            bool isDuplicate = false;

            if (isEdit)
            {
                var paymentMethod = _paymentMethodService.GetAll().Where(a => a.PaymentType == model.PaymentType && a.PaymentType != model.CurrentPaymentType).FirstOrDefault();
                if (paymentMethod != null)
                    isDuplicate = true;
            }
            else
            {
                var paymentMethod = _paymentMethodService.GetAll().Where(a => a.PaymentType == model.PaymentType).FirstOrDefault();
                if (paymentMethod != null)
                    isDuplicate = true;
            }

            return isDuplicate;
        }
        #endregion
    }
}