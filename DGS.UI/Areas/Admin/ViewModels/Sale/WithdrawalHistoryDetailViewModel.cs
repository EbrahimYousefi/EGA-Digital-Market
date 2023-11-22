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
    public class WithdrawalHistoryDetailViewModel : BaseViewModel
    {
        public WithdrawalHistoryDetailViewModel()
        {
            ProductsList = new List<WithdrawalHistoryProductViewModel>();
        }

        [Display(Name = "WithdrawalNo", ResourceType = typeof(OrderResource))]
        public int WithdrawalNo { get; set; }

        [Display(Name = "Date", ResourceType = typeof(OrderResource))]
        public DateTime Date { get; set; }

        [Display(Name = "UserEmail", ResourceType = typeof(OrderResource))]
        public string UserEmail { get; set; }

        [Display(Name = "OrginalAmount", ResourceType = typeof(OrderResource))]
        public float Amount { get; set; }

        [Display(Name = "AmountToPaid", ResourceType = typeof(OrderResource))]
        public float AmountToPaid { get; set; }

        [Display(Name = "ReceiveDebt", ResourceType = typeof(OrderResource))]
        public float? ReceiveDebt { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }

        [Display(Name = "WithdrawalPaymentType", ResourceType = typeof(OrderResource))]
        public string WithdrawalPaymentTypesTitle { get; set; }

        [Display(Name = "WithdrawalStatus", ResourceType = typeof(OrderResource))]
        public WithdrawalStatus WithdrawalStatus { get; set; }

        [Display(Name = "WithdrawalCost", ResourceType = typeof(OrderResource))]
        public float? WithdrawalCost { get; set; }

        [Display(Name = "PaymentMethodNumber", ResourceType = typeof(OrderResource))]
        public string PaymentMethodNumber { get; set; }

        [Display(Name = "OrderNo", ResourceType = typeof(OrderResource))]
        public int? OrderNo { get; set; }

        [Display(Name = "Message", ResourceType = typeof(OrderResource))]
        public string Message { get; set; }

        [Display(Name = "TransactionId", ResourceType = typeof(OrderResource))]
        public string TransactionId { get; set; }

        [Display(Name = "Ip", ResourceType = typeof(OrderResource))]
        public string Ip { get; set; }

        [Display(Name = "SiteProfit", ResourceType = typeof(OrderResource))]
        public float SiteProfit { get; set; }

        public float TotalProfit { get; set; }

        public List<WithdrawalHistoryProductViewModel> ProductsList { get; set; }

        public UserType UserType { get; set; }
        public Guid SellerId { get; set; }
    }

    public class WithdrawalHistoryProductViewModel
    {
        public int Quantity { get; set; }
        public string ProductContent { get; set; }
    }
}
