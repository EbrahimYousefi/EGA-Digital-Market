using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Blogs;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Blogs;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.UI.Areas.Admin.ViewModels.Blogs;
using DGS.UI.Areas.Customer.ViewModels.Blogs;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Schema;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Customer.Controllers.Blogs
{
    [Area("Customer")]
    [SiteSetting]
    [SetLanguage]
    [Authorization(Type = AuthorizationType.CustomerUser)]
    public class NewsController : BaseController
    {
        private IUserService _userService;
        private INewsService _newsService;
        private IUnitOfWork _uow;
        public NewsController(
            IUserService userService,
            INewsService newsService,
            IUnitOfWork uow,
            IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _newsService = newsService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var newsList = _newsService.GetAll().Include(a => a.User).AsQueryable();

            if (user.UserType == UserType.Customer)
                newsList = newsList.Where(a => a.NewsUser == NewsUser.Both || a.NewsUser == NewsUser.Customer);

            if (!string.IsNullOrEmpty(filterParameters))
                newsList = newsFilter(filterParameters, newsList);

            var pagesCount = await getPagesCount(newsList);
            newsList = newsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<CustomerNewsViewModelList>>(newsList);
            var awroGridNuilder = new Agrin2GridBuilder<CustomerNewsViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<News> newsFilter(string filterParameters, IQueryable<News> newsList)
        {
            newsList = newsList.Where(c => c.Title.ToLower().Contains(filterParameters.ToLower())
                                          || c.Message.ToLower().Contains(filterParameters.ToLower()));
            return newsList;
        }

        private async Task<int> getPagesCount(IQueryable<News> newsList)
        {
            var newsCount = await newsList.CountAsync();
            var pagesCount = newsCount / ElementsCountPerPage + (newsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Details
        public IActionResult Detail(Guid id)
        {
            var news = _newsService.GetById(id);
            if (news != null)
            {
                var model = Mapper.Map<ShowNewestNewsViewModel>(news);
                return View(model);
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }
        #endregion
    }
}
