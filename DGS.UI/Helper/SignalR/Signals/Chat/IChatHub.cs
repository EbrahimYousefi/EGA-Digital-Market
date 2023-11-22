using DGS.UI.ViewModels.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR.Signals.Chat
{
    public interface IChatHub
    {
        Task NewMessage(string reciverId, string senderId, string senderUserName, Guid roomId, MessageDetailsViewModel message);
        Task AdministrationNewMessage(string reciverId, string senderId, string senderUserName, Guid roomId, MessageDetailsViewModel message);
        Task SellerAdministrationNewMessage(string senderId, string senderUserName, Guid roomId, MessageDetailsViewModel message);
        Task ReadMessage(string reciverId, Guid roomId, DateTime readDate);
    }
}
