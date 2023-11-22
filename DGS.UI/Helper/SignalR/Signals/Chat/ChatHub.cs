using DGS.UI.Helper.SignalR.Hubs;
using DGS.UI.ViewModels.Chat;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR.Signals.Chat
{
    public class ChatHub : IChatHub
    {
        private readonly IHubContext<BaseHub> _hubContext;

        public ChatHub(IHubContext<BaseHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task AdministrationNewMessage(string reciverId, string senderId, string senderUserName, Guid roomId, MessageDetailsViewModel message)
        {
            var timeAt = DateTime.Now.ToShortTimeString();
            var reciverConnections = ConnectionMapping<string>.GetConnections(reciverId.ToString()).ToList();
            foreach (var connectionId in reciverConnections)
            {
                await _hubContext.Clients.Client(connectionId).SendAsync("AdministrationReciveMessage", arg1: senderUserName, arg2: roomId, arg3: message.Description, arg4: message.MessageType, arg5: message.Code, arg6: message.Attachment, arg7: timeAt, arg8: false);
            }
        }

        public async Task SellerAdministrationNewMessage(string senderId, string senderUserName, Guid roomId, MessageDetailsViewModel message)
        {
            var timeAt = DateTime.Now.ToShortTimeString();
            var senderConnections = ConnectionMapping<string>.GetConnections(senderId.ToString()).ToList();
            foreach (var connectionId in senderConnections)
            {
                await _hubContext.Clients.Client(connectionId).SendAsync("AdministrationReciveMessage", arg1: senderUserName, arg2: roomId, arg3: message.Description, arg4: message.MessageType, arg5: message.Code, arg6: message.Attachment, arg7: timeAt, arg8: true);
            }
        }

        public async Task NewMessage(string reciverId, string senderId, string senderUserName, Guid roomId, MessageDetailsViewModel message)
        {
            var timeAt = DateTime.Now.ToShortTimeString();
            var reciverConnections = ConnectionMapping<string>.GetConnections(reciverId.ToString()).ToList();
            foreach (var connectionId in reciverConnections)
            {
                await _hubContext.Clients.Client(connectionId).SendAsync("ReciveMessage", arg1: senderUserName, arg2: roomId, arg3: message.Description, arg4: message.MessageType, arg5: message.Code, arg6: message.Attachment, arg7: timeAt, arg8: false);
            }

            var senderConnections = ConnectionMapping<string>.GetConnections(senderId.ToString()).ToList();
            foreach (var connectionId in senderConnections)
            {
                await _hubContext.Clients.Client(connectionId).SendAsync("ReciveMessage", arg1: senderUserName, arg2: roomId, arg3: message.Description, arg4: message.MessageType, arg5: message.Code, arg6: message.Attachment, arg7: timeAt, arg8: true);
            }
        }

        public async Task ReadMessage(string reciverId, Guid roomId, DateTime readDate)
        {
            var reciverConnections = ConnectionMapping<string>.GetConnections(reciverId.ToString()).ToList();
            foreach (var connectionId in reciverConnections)
            {
                await _hubContext.Clients.Client(connectionId).SendAsync("ReadMessage", arg1: roomId, arg2: readDate);
            }
        }
    }
}
