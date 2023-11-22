using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Sale
{
    public class CustomerRefundViewModel : BaseViewModel
    {
        [Display(Name = "RefundStatus", ResourceType = typeof(OrderResource))]
        public RefundStatus RefundStatus { get; set; }

        [Display(Name = "PaymentMethodNumber", ResourceType = typeof(OrderResource))]
        [Required]
        public string PaymentMethodNumber { get; set; }

        [Display(Name = "PaymentType", ResourceType = typeof(OrderResource))]
        public PaymentType PaymentType { get; set; }
        public Guid OrderItemId { get; set; }
    }
}
