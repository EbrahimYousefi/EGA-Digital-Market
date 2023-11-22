using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Communication;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Communication
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
    public class NotificationController : BaseController
    {
        const int SECOND = 1;
        const int MINUTE = 60 * SECOND;
        const int HOUR = 60 * MINUTE;
        const int DAY = 24 * HOUR;
        const int MONTH = 30 * DAY;
        private IUserService _userService;
        private INotificationService _notificationService;
        private IUnitOfWork _uow;
        public NotificationController(
            IUserService userService,
            INotificationService notificationService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _notificationService = notificationService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var notificationList = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId).OrderByDescending(a => a.Date).AsQueryable();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                notificationList = notificationFilter(filterParameters, notificationList);
            }
            var pagesCount = await getPagesCount(notificationList);
            notificationList = notificationList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.Date);
            var result = Mapper.Map<List<NotificationViewModelList>>(notificationList);
            result = result.OrderByDescending(a => a.Date).ToList();
            var awroGridNuilder = new Agrin2GridBuilder<NotificationViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Notification> notificationFilter(string filterParameters, IQueryable<Notification> notificationList)
        {
            notificationList = notificationList.Where(c => c.Message.ToLower().Contains(filterParameters.ToLower())
                                          || c.Title.ToLower().Contains(filterParameters.ToLower())
                                          || c.Message.ToLower().Contains(filterParameters.ToLower())
                                          || c.User.Email.ToLower().Contains(filterParameters.ToLower()));
            return notificationList;
        }

        private async Task<int> getPagesCount(IQueryable<Notification> notificationList)
        {
            var tagsCount = await notificationList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Notification Topbar Count
        public IActionResult GetNotificationCount()
        {
            var notification = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId);
            if (notification.Any())
            {
                var count = notification.Count();
                return Json(new { success = true, notificationCount = count });
            }
            else
                return Json(new { success = false });
        }

        public IActionResult GetMessageNotificationCount()
        {
            var notification = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId && a.NotificationType == Core.DomainModels.Communication.NotificationType.AdminMessage);
            if (notification.Any())
            {
                var count = notification.Count();
                return Json(new { success = true, notificationCount = count });
            }
            else
                return Json(new { success = false });
        }

        public IActionResult GetComplaintNotificationCount()
        {
            var notification = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId && a.NotificationType == Core.DomainModels.Communication.NotificationType.Complaint);
            if (notification.Any())
            {
                var count = notification.Count();
                return Json(new { success = true, notificationCount = count });
            }
            else
                return Json(new { success = false });
        }

        public IActionResult GetUnreadNotificationCount()
        {
            var notification = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId);
            if (notification.Any())
            {
                var unreadCount = notification.Where(a => a.ReadDate == null).Count();
                return Json(new { success = true, notificationUnreadCount = unreadCount });
            }
            else
                return Json(new { success = false });
        }

        public IActionResult GetUnreadMessageNotificationCount()
        {
            var notification = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId && a.NotificationType == Core.DomainModels.Communication.NotificationType.AdminMessage);
            if (notification.Any())
            {
                var unreadCount = notification.Where(a => a.ReadDate == null).Count();
                return Json(new { success = true, notificationUnreadCount = unreadCount });
            }
            else
                return Json(new { success = false });
        }

        public IActionResult GetUnreadComplaintNotificationCount()
        {
            var notification = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId && a.NotificationType == Core.DomainModels.Communication.NotificationType.Complaint);
            if (notification.Any())
            {
                var unreadCount = notification.Where(a => a.ReadDate == null).Count();
                return Json(new { success = true, notificationUnreadCount = unreadCount });
            }
            else
                return Json(new { success = false });
        }
        #endregion

        #region Get Notification
        public IActionResult GetAllNotification()
        {
            var notification = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId && a.ReadDate == null).OrderByDescending(a => a.Date);
            var models = Mapper.Map<List<NotificationViewModel>>(notification);
            getModelValue(models);
            return View(models);
        }

        public IActionResult GetMessageNotification()
        {
            var notification = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId && a.ReadDate == null && a.NotificationType == Core.DomainModels.Communication.NotificationType.AdminMessage).OrderByDescending(a => a.Date);
            var models = Mapper.Map<List<NotificationViewModel>>(notification);
            getModelValue(models);
            return View(models);
        }

        public IActionResult GetComplaintNotification()
        {
            var notification = _notificationService.GetAll().Where(a => a.To == CurrentUser.UserId && a.ReadDate == null && a.NotificationType == Core.DomainModels.Communication.NotificationType.Complaint).OrderByDescending(a => a.Date);
            var models = Mapper.Map<List<NotificationViewModel>>(notification);
            getModelValue(models);
            return View(models);
        }
        #endregion

        #region Detail
        public IActionResult Detail(Guid id)
        {
            var notification = _notificationService.GetById(id);
            var model = Mapper.Map<NotificationViewModel>(notification);
            if (model.EntityType == EntityType.AccountVerificationRefundList)
            {
                var user = _userService.GetById(model.RelatedId);
                if (user != null)
                {
                    model.VerificationStatus = user.VerificationStatus;
                    model.IsVerified = user.IsVerified;
                }
            }
            getModelUserDetail(model);
            getModelSendTime(model);
            if (notification.ReadDate == null)
                notification.ReadDate = DateTime.UtcNow;
            _uow.Save();
            return View(model);
        }

        public IActionResult ReadNotification(Guid id)
        {
            var notification = _notificationService.GetById(id);
            if (notification.ReadDate == null)
                notification.ReadDate = DateTime.UtcNow;
            _uow.Save();
            return Json(new { success = true });
        }

        private void getModelUserDetail(NotificationViewModel model)
        {
            var user = _userService.GetById(model.From);
            if (user.UserType != UserType.Admin)
                model.SenderEmail = user.Email;
            else
                model.SenderEmail = user.EnglishName;
        }
        #endregion

        #region Other Function
        private void getModelValue(List<NotificationViewModel> models)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            foreach (var item in models)
            {
                var fromUser = _userService.GetById(item.From);
                if (fromUser != null)
                {
                    item.UserType = user.UserType;
                    if (fromUser.UserType != UserType.Admin)
                        item.SenderEmail = fromUser.Email;
                    else
                        item.SenderEmail = fromUser.EnglishName;
                }
                else
                    item.SenderEmail = "GUEST USER";

                getModelSendTime(item);
            }
        }

        private static void getModelSendTime(NotificationViewModel item)
        {
            var timeSpan = new TimeSpan(DateTime.UtcNow.Ticks - item.Date.Ticks);
            double delta = Math.Abs(timeSpan.TotalSeconds);
            if (delta < 1 * MINUTE)
                item.SendTime = timeSpan.Seconds == 1 ? BaseResource.Onesecondago : timeSpan.Seconds + " " + BaseResource.Secondsago;

            else if (delta < 2 * MINUTE)
                item.SendTime = BaseResource.Aminuteago;

            else if (delta < 45 * MINUTE)
                item.SendTime = timeSpan.Minutes + " " + BaseResource.Minutesago;

            else if (delta < 90 * MINUTE)
                item.SendTime = BaseResource.Anhourago;

            else if (delta < 24 * HOUR)
                item.SendTime = timeSpan.Hours + " " + BaseResource.Hoursago;

            else if (delta < 48 * HOUR)
                item.SendTime = BaseResource.Yesterday;

            else if (delta < 30 * DAY)
                item.SendTime = timeSpan.Days + " " + BaseResource.Daysago;

            else if (delta < 12 * MONTH)
            {
                int months = Convert.ToInt32(Math.Floor((double)timeSpan.Days / 30));
                item.SendTime = months <= 1 ? BaseResource.Onemonthago : months + " " + BaseResource.Monthsago;
            }
            else
            {
                int years = Convert.ToInt32(Math.Floor((double)timeSpan.Days / 365));
                item.SendTime = years <= 1 ? BaseResource.Oneyearago : years + " " + BaseResource.Yearsago;
            }
        }
        #endregion
    }
}
