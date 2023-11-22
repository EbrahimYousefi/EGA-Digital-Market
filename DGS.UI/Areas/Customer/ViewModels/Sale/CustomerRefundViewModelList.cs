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
    public class CustomerRefundViewModelList : BaseViewModel
    {
        [Display(Name = "OrderOrderNo", ResourceType = typeof(OrderResource))]
        public int OrderItemOrderItemNo { get; set; }

        [Display(Name = "EnglishTitle", ResourceType = typeof(OrderResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "RefundStatus", ResourceType = typeof(OrderResource))]
        public RefundStatus RefundStatus { get; set; }

        [Display(Name = "Detail", ResourceType = typeof(OrderResource))]
        public string Detail { get { return "<a onclick='refundCustmerDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-eye' aria-hidden='true'></i></a>"; } }
    }
}
