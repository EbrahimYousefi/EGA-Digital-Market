using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class RequestToRefundDetailViewModel
    {
        public RequestToRefundDetailViewModel()
        {
            ProductsList = new List<WithdrawalHistoryProductViewModel>();
            OrderItemNoList = new List<int>();
        }

        [Display(Name = "UserEmail", ResourceType = typeof(OrderResource))]
        public string Email { get; set; }

        [Display(Name = "AmountToPaid", ResourceType = typeof(OrderResource))]
        public float Amount { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }

        public Guid UserId { get; set; }

        public List<WithdrawalHistoryProductViewModel> ProductsList { get; set; }
        public List<int> OrderItemNoList { get; set; }
    }
}
