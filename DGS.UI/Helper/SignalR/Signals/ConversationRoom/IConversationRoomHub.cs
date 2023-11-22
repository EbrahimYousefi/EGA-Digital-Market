using DGS.UI.ViewModels.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR.Signals.ConversationRoom
{
    public interface IConversationRoomHub
    {
        Task CreateConversationRoom(Guid id, Guid reciverId, Guid senderId, Guid roomId, string buyer, string productContent, string title, DateTime date, bool isNew, bool isSeller);
    }
}