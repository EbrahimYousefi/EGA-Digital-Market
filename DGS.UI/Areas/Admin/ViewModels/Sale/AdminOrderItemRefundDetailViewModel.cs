using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class AdminOrderItemRefundDetailViewModel : BaseViewModel
    {
        public Guid OrderItemId { get; set; }
        public Guid UserId { get; set; }
        public UserType UserType { get; set; }

        [Display(Name = "OrderOrderNo", ResourceType = typeof(OrderResource))]
        public int OrderItemOrderItemNo { get; set; }

        [Display(Name = "EnglishTitle", ResourceType = typeof(OrderResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "CustomerEmail", ResourceType = typeof(OrderResource))]
        public string UserEmail { get; set; }

        [Display(Name = "RefundStatus", ResourceType = typeof(OrderResource))]
        public RefundStatus RefundStatus { get; set; }

        [Display(Name = "SellerEmail", ResourceType = typeof(OrderResource))]
        public string SellerEmail { get; set; }

        [Display(Name = "PaymentMethodNumber", ResourceType = typeof(OrderResource))]
        public string PaymentMethodNumber { get; set; }

        [Display(Name = "PaymentType", ResourceType = typeof(OrderResource))]
        public PaymentType  PaymentType { get; set; }

        [Display(Name = "Amount", ResourceType = typeof(OrderResource))]
        public float Price { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }
    }
}
