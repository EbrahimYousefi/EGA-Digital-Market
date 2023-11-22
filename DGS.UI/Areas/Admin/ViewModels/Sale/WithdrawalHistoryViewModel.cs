using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class WithdrawalHistoryViewModel : BaseViewModel
    {
        [Display(Name = "Amount", ResourceType = typeof(OrderResource))]
        public float Amount { get; set; }

        [Display(Name = "WithdrawalPaymentType", ResourceType = typeof(OrderResource))]
        [Required]
        public Guid WithdrawalPaymentTypesId{ get; set; }
        public IEnumerable<SelectListItem> WithdrawalPaymentTypeList { get; set; }

        [Display(Name = "WithdrawalCurrency", ResourceType = typeof(OrderResource))]
        [Required]
        public Currency? Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        [Display(Name = "WithdrawalPaymentMethodNumber", ResourceType = typeof(OrderResource))]
        [Required]
        public string PaymentMethodNumber { get; set; }

        [Display(Name = "TotalProfit", ResourceType = typeof(OrderResource))]
        public float TotalProfit { get; set; }

        [Display(Name = "ReceiveDebt", ResourceType = typeof(OrderResource))]
        public float ReceiveDebt { get; set; }
        public int WithdrawalNo { get; set; }
        public Guid UserId { get; set; }
        public List<Guid> OrderItemIds { get; set; }
        public DateTime Date { get; set; }
        public float? WithdrawalCost { get; set; }
        public WithdrawalStatus WithdrawalStatus { get; set; }
    }

    public class WithdrawalHistoryViewModelList : BaseViewModel
    {
        [Display(Name = "WithdrawalNo", ResourceType = typeof(OrderResource))]
        public int WithdrawalNo { get; set; }

        [Display(Name = "Date", ResourceType = typeof(OrderResource))]
        public DateTime Date { get; set; }

        [Display(Name = "UserEmail", ResourceType = typeof(OrderResource))]
        public string UserEmail { get; set; }

        [Display(Name = "Amount", ResourceType = typeof(OrderResource))]
        public float TotalProfit { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }

        [Display(Name = "WithdrawalPaymentType", ResourceType = typeof(OrderResource))]
        public string WithdrawalPaymentTypesTitle { get; set; }

        [Display(Name = "WithdrawalStatus", ResourceType = typeof(OrderResource))]
        public WithdrawalStatus WithdrawalStatus { get; set; }

        [Display(Name = "WithdrawalCost", ResourceType = typeof(OrderResource))]
        public float? WithdrawalCost { get; set; }

        [Display(Name = "Detail", ResourceType = typeof(OrderResource))]
        public string Detail { get { return "<a onclick='withdrawalHistoryDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>"; } }
    }
}
