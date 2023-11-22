using DGS.Core.DomainModels.Chat;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Chat
{
    public class MessageDetailsViewModel : BaseViewModel
    {
        public Guid UserId { get; set; }
        public string UserUserName { get; set; }
        public Guid ConversationId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public int Code { get; set; }
        public bool IsRead { get; set; }
        public DateTime ReadDate { get; set; }
        public MessageType MessageType { get; set; }
        public DocumentViewModel Attachment { get; set; }
    }
}
