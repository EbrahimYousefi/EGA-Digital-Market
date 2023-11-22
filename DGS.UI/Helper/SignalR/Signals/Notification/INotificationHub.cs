using DGS.Core.DomainModels.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR.Signals.Notification
{
    public interface INotificationHub
    {
        Task UpdateNotifications(HashSet<string> UserIds, NotificationType notificationType, EntityType entityType);
    }
}
