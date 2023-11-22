using DGS.Core.DomainModels.Communication;
using DGS.UI.Helper.SignalR.Hubs;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR.Signals.Notification
{
    public class NotificationHub : INotificationHub
    {
        private readonly IHubContext<BaseHub> _hubContext;
        public NotificationHub(IHubContext<BaseHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task UpdateNotifications(HashSet<string> UserIds, NotificationType notificationType, EntityType entityType)
        {
            if (UserIds != null)
            {
                foreach (var userId in UserIds)
                {
                    var connections = ConnectionMapping<string>.GetConnections(userId).ToList();
                    foreach (var connectionId in connections)
                    {
                        await _hubContext.Clients.Client(connectionId).SendAsync("UpdateNotifications", arg1: notificationType, arg2: entityType);
                    }
                }
            }
        }
    }
}
