using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Chat
{
    public class ConversationRoomViewModel
    {
        public Guid Id { get; set; }
        public string Buyer { get; set; }
        public string ProductContent { get; set; }
        public DateTime Date { get; set; }
        public string Title { get; set; }
        public Guid UserId { get; set; }
        public bool IsNew { get; set; }
    }
}
