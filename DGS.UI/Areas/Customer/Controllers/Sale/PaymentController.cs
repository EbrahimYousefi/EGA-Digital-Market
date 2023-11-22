using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Customer.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EntityHelper;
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
    public class PaymentController : BaseController
    {
        private IPaymentService _paymentService;
        private IEntityHelper _entityHelper;
        public PaymentController(
            IPaymentService paymentService,
            IEntityHelper entityHelper,
            IUserService userService,
            IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _paymentService = paymentService;
            _entityHelper = entityHelper;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var paymentList = _paymentService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == CurrentUser.UserId).OrderByDescending(a => a.Date).AsQueryable();

            if (!string.IsNullOrEmpty(filterParameters))
            {
                paymentList = commentFilter(filterParameters, paymentList);
            }

            var pagesCount = await getPagesCount(paymentList);
            paymentList = paymentList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.Date);
            var result = Mapper.Map<List<CustomerPaymentViewModelList>>(paymentList);

            result = result.OrderByDescending(a => a.Date).ToList();
            result = result.Select(c => { c.Total = _entityHelper.ConvertFloatValueToTwoDigit(c.Total); return c; }).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<CustomerPaymentViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Payment> commentFilter(string filterParameters, IQueryable<Payment> paymentList)
        {
            paymentList = paymentList.Where(c => c.Currency.Equals(filterParameters)
                                                 || c.PaymentStatus.Equals(filterParameters)
                                                 || c.PaymentType.Equals(filterParameters));
            return paymentList;
        }

        private async Task<int> getPagesCount(IQueryable<Payment> paymentList)
        {
            var tagsCount = await paymentList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion
    }
}
