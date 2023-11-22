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
    public class WithdrawalCostViewModel : BaseViewModel
    {
        [Display(Name = "WithdrawalPaymentTypesId", ResourceType = typeof(OrderResource))]
        [Required]
        public Guid WithdrawalPaymentTypesId { get; set; }
        public IEnumerable<SelectListItem> WithdrawalPaymentTypesList { get; set; }

        [Display(Name = "ExchangeRate", ResourceType = typeof(OrderResource))]
        [Required]
        public float ExchangeRate { get; set; }

        [Display(Name = "Amount", ResourceType = typeof(OrderResource))]
        [Required]
        public float Amount { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        [Required]
        public Currency? Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }
    }

    public class WithdrawalCostViewModelList : BaseViewModel
    {
        [Display(Name = "WithdrawalPaymentTypesTitle", ResourceType = typeof(OrderResource))]
        public string WithdrawalPaymentTypesTitle { get; set; }

        [Display(Name = "Amount", ResourceType = typeof(OrderResource))]
        public float Amount { get; set; }

        [Display(Name = "ExchangeRate", ResourceType = typeof(OrderResource))]
        public float ExchangeRate { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }
        public string EditCommand { get { return "loadEditWithdrawalCostDialog(\"" + Id + "\")"; } }
    }
}
