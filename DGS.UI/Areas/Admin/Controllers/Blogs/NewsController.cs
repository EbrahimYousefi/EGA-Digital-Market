using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Blogs;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Blogs;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin.Blogs;
using DGS.UI.Areas.Admin.ViewModels.Blogs;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Blogs
{
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    [Area("Admin")]
    public class NewsController : BaseController
    {
        private IUserService _userService;
        private INewsService _newsService;
        private INotificationsService _notificationsService;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private IUnitOfWork _uow;
        public NewsController(
            IUserService userService,
            INewsService newsService,
            INotificationsService notificationsService,
            IEmailSender emailSender,
            IViewRenderServices viewRenderServices,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _newsService = newsService;
            _notificationsService = notificationsService;
            _emailSender = emailSender;
            _viewRenderServices = viewRenderServices;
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

            if (user.UserType == UserType.SubAdmin)
                newsList = newsList.Where(a => a.UserId == user.Id);

            if (!string.IsNullOrEmpty(filterParameters))
                newsList = newsFilter(filterParameters, newsList);

            var pagesCount = await getPagesCount(newsList);
            newsList = newsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<NewsViewModelList>>(newsList);
            var awroGridNuilder = new Agrin2GridBuilder<NewsViewModelList>(result, ElementsCountPerPage, pageNumber);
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

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new NewsViewModel();
            loadNewsUser(model);
            model.UserId = CurrentUser.UserId;
            return View(model);
        }

        [HttpPost]
        
        public IActionResult Create(NewsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = Mapper.Map<News>(model);
                obj.CreatedDate = DateTime.Now;
                _newsService.Add(obj);
                _uow.Save();
                sendNewsNotification(model);
                setNewEmail(model);
                return Json(new { success = true, message = BlogResource.NewsSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _newsService.GetById(id);
            var model = Mapper.Map<NewsViewModel>(obj);
            loadNewsUser(model);
            return View("Create", model);
        }

        [HttpPost]
        
        public IActionResult Edit(NewsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _newsService.GetById(model.Id);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = BlogResource.NewsEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void loadNewsUser(NewsViewModel model)
        {
            model.NewsUserList = ListHelper.GetEnumItems<NewsUser>(withSelecteItems: true);
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _newsService.GetById(id);
            _newsService.Delete(obj);
            _uow.Save();
            return Json(new { success = true, message = BlogResource.NewsDeletedSuccessfully });
        }
        #endregion

        #region Other Function
        private void sendNewsNotification(NewsViewModel model)
        {
            var userList = _userService.GetAll();

            if (model.NewsUser == NewsUser.Customer || model.NewsUser == NewsUser.Both)
                userList = userList.Where(a => a.UserType == UserType.Customer || a.UserType == UserType.Seller);
            else if(model.NewsUser == NewsUser.Seller)
                userList = userList.Where(a => a.UserType == UserType.Seller);

            foreach (var userItem in userList)
            {
                userItem.HasNews = true;

                var notificationModel= new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = userItem.Id,
                    Date = DateTime.UtcNow,
                    Title = model.Title,
                    Message = model.Message,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.NewsList,
                    RelatedId = model.Id,
                };

                _notificationsService.SendNotification(notificationModel);
            }
        }

        private void setNewEmail(NewsViewModel model)
        {
            var userList = _userService.GetAll();

            if (model.NewsUser == NewsUser.Customer)
                userList = userList.Where(a => a.UserType == UserType.Customer);
            else if (model.NewsUser == NewsUser.Seller)
                userList = userList.Where(a => a.UserType == UserType.Seller);
            else
                userList = userList.Where(a => a.UserType == UserType.Seller || a.UserType == UserType.Customer);

            var callBackUrl = Url.Action("Index", "News", values: new { Area = "Customer" }, protocol: Request.Scheme);

            foreach (var userItem in userList)
            {
                var emailModel = new NewsEmailViewModel
                {
                    Email = userItem.Email,
                    Name = userItem.UserName,
                    Title = model.Title,
                    Message = model.Message,
                    PageLink = callBackUrl
                };

                sendNewsEmail(emailModel);
            }
        }

        private void sendNewsEmail(NewsEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("NewsEmail", model);
            _emailSender.SendEmailAsync(model.Email, "EGADM News", viewHtml.Result, null);
        }
        #endregion
    }
}
