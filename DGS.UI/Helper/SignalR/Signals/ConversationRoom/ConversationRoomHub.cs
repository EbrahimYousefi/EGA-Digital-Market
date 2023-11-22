using DGS.UI.Helper.SignalR.Hubs;
using DGS.UI.ViewModels.Chat;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR.Signals.ConversationRoom
{
    public class ConversationRoomHub : IConversationRoomHub
    {
        private readonly IHubContext<BaseHub> _hubContext;

        public ConversationRoomHub(IHubContext<BaseHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task CreateConversationRoom(Guid id, Guid reciverId, Guid senderId, Guid roomId, string buyer, string productContent, string title, DateTime date, bool isNew, bool isSeller)
        {
            if (reciverId != null && reciverId != Guid.Empty)
            {
                var newDate = date.ToShortDateString();
                ConnectionMapping<Guid>.AddConversationRoom(id, reciverId, roomId, buyer, productContent, title, date, isNew);
                var connections = ConnectionMapping<string>.GetConnections(reciverId.ToString()).ToList();
                foreach (var connectionId in connections)
                {
                    await _hubContext.Clients.Client(connectionId).SendAsync("AddConversationRoom", arg1: id, arg2: roomId, arg3: buyer, arg4: productContent, arg5: title, arg6: newDate, arg7: isNew);
                }
            }
        }
    }
}
