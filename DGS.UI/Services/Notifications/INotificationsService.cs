using DGS.Core.DomainModels.Communication;
using DGS.UI.ViewModels.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Services.Notifications
{
    public interface INotificationsService
    {
        public void SendNotification(SendNotificationViewModel model);
    }
}