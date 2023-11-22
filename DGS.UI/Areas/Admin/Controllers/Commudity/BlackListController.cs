using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Commudity
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [Authorization(Type = AuthorizationType.SellerUser)]
    public class BlackListController : BaseController
    {
        private IUserService _userService;
        private IProductUserService _productUserService;
        private IProductUserBlackListService _productUserBlackListService;
        private IUnitOfWork _uow;

        public BlackListController(
            IUserService userService,
            IProductUserService productUserService,
            IProductUserBlackListService productUserBlackListService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _productUserService = productUserService;
            _productUserBlackListService = productUserBlackListService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var blackList = _productUserBlackListService.GetAll().Include(a => a.User).Where(a => a.SellerId == CurrentUser.UserId).AsQueryable();

            var pagesCount = await getPagesCount(blackList);
            blackList = blackList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<ProductUserBlackListViewModelList>>(blackList);
            var awroGridNuilder = new Agrin2GridBuilder<ProductUserBlackListViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private async Task<int> getPagesCount(IQueryable<ProductUserBlackList> blackList)
        {
            var blackListCount = await blackList.CountAsync();
            var pagesCount = blackListCount / ElementsCountPerPage + (blackListCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _productUserBlackListService.GetById(id);

            if (obj != null)
            {
                try
                {
                    _productUserBlackListService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = BaseResource.RemoveUserToBlackList });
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
