using Agrin2.Data;
using AutoMapper;
using DGS.Core.DomainModels.Communication;
using DGS.Core.Services.Communication;
using DGS.UI.Helper.SignalR.Signals.Notification;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Services.Notifications
{
    public class NotificationsService : INotificationsService
    {
        private INotificationService _notificationService;
        private INotificationHub _notificationHub;

        private IUnitOfWork _uow;
        public NotificationsService(
            INotificationService notificationService,
            INotificationHub notificationHub,
            IUnitOfWork uow)
        {
            _notificationService = notificationService;
            _notificationHub = notificationHub;
            _uow = uow;
        }

        public void SendNotification(SendNotificationViewModel model)
        {
            var notification = Mapper.Map<Notification>(model);
            _notificationService.Add(notification);
            if (model.EntityType == EntityType.NewsList)
                _uow.Save();

            _notificationHub.UpdateNotifications(new HashSet<string>() { notification.To.ToString() }, notification.NotificationType, notification.EntityType);
        }
    }
}
