using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Customer.Sale.Order;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Customer.ViewModels.Review;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Sale
{
    public class OrderDetailViewModel : BaseViewModel
    {
        public OrderDetailViewModel()
        {
            FileContentList = new List<DocumentViewModel>();
            CustomerComment = new CustomerCommentViewModel();
        }

        [Display(Name = "OrderNo", ResourceType = typeof(OrderResource))]
        public int OrderItemNo { get; set; }

        [Display(Name = "Title", ResourceType = typeof(OrderResource))]
        public string Title { get; set; }

        [Display(Name = "Quantity", ResourceType = typeof(OrderResource))]
        public int Quantity { get; set; }

        [Display(Name = "CreatedDate", ResourceType = typeof(OrderResource))]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "ProductKey", ResourceType = typeof(OrderResource))]
        public string ProductKey { get; set; }

        [Display(Name = "EnglishDescription", ResourceType = typeof(OrderResource))]
        public string EnglishDescription { get; set; }

        [Display(Name = "Email", ResourceType = typeof(OrderResource))]
        public string Email { get; set; }

        [Display(Name = "WebSite", ResourceType = typeof(OrderResource))]
        public string WebSite { get; set; }

        [Display(Name = "DeliveryAddress", ResourceType = typeof(OrderResource))]
        public string DeliveryAddress { get; set; }

        [Display(Name = "PaymentStatus", ResourceType = typeof(OrderResource))]
        public OrderStatus OrderStatus { get; set; }

        public ProductType ProductType { get; set; }
        public ProductKeyType ProductKeyType { get; set; }

        public List<DocumentViewModel> FileContentList { get; set; }

        [Display(Name = "DeliveryTime", ResourceType = typeof(OrderResource))]
        public int? DeliveryTime { get; set; }

        [Display(Name = "InstructionsOfUse", ResourceType = typeof(OrderResource))]
        public string InstructionsOfUse { get; set; }
        public int ProductUserCode { get; set; }
        public Guid ProductUserId { get; set; }
        public CustomerCommentViewModel CustomerComment { get; set; }
        public bool IsRefund { get; set; }
        public bool IsNotSatisfy { get; set; }
        public ProductUserType ProductUserType { get; set; }
    }
}
