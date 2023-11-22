using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Chat
{
    public class ConversationViewModel : BaseViewModel
    {
        public ConversationViewModel()
        {
            MessageDetailsList = new List<MessageDetailsViewModel>();
        }
        public Guid OrderItemId { get; set; }
        public bool IsRefund { get; set; }
        public RefundStatus RefundStatus { get; set; }
        public string Title { get; set; }
        public Guid CurrentUserId { get; set; }
        public string CurrentUserUserName { get; set; }
        public bool IsCannotRefund { get; set; }
        public List<MessageDetailsViewModel> MessageDetailsList { get; set; }
    }
}
