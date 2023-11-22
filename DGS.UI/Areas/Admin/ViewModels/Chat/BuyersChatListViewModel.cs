using DGS.Core.DomainModels.Sale;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels.Chat;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Chat
{
    public class BuyersChatListViewModel
    {
        public BuyersChatListViewModel()
        {
            MessageDetailsList = new List<MessageDetailsViewModel>();
        }

        public Guid Id { get; set; }
        public Guid OrderItemId { get; set; }
        public Guid ProductUserId { get; set; }
        public Guid CurrentUserId { get; set; }
        public Guid CustomerId { get; set; }
        public string Title { get; set; }
        public string CurrentUserUserName { get; set; }
        public string Buyer { get; set; }
        public string Seller { get; set; }
        public string ProductContent { get; set; }
        public int MessageTotal { get; set; }
        public int MessageNew { get; set; }
        public DateTime Date { get; set; }
        public bool IsCannotRefund { get; set; }
        public bool IsRefund { get; set; }
        public RefundStatus RefundStatus { get; set; }
        public int Code { get; set; }
        public List<MessageDetailsViewModel> MessageDetailsList { get; set; }

        [UIHint("ChatFileUpload")]
        public FileUploadViewModel Attachment { get; set; }
    }
}
