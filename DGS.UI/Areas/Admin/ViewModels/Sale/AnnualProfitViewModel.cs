using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Sale.Order;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class AnnualProfitViewModel
    {
        public AnnualProfitViewModel()
        {
            AllOrderItemWithdrawalsList = new List<Guid>();
        }

        [Display(Name = "FromCreateDate", ResourceType = typeof(OrderResource))]
        [Required]
        public DateTime FromCreateDate { get; set; }

        [Display(Name = "ToCreateDate", ResourceType = typeof(OrderResource))]
        [Required]
        public DateTime ToCreateDate { get; set; }

        [Display(Name = "TotalSale", ResourceType = typeof(OrderResource))]
        public float TotalSale { get; set; }

        [Display(Name = "SellerProfit", ResourceType = typeof(OrderResource))]
        public float SellerProfit { get; set; }

        [Display(Name = "SiteProfit", ResourceType = typeof(OrderResource))]
        public float SiteProfit { get; set; }

        [Display(Name = "SellerRefundFee", ResourceType = typeof(OrderResource))]
        public float SellerRefundFee { get; set; }

        [Display(Name = "AllAvailableWithdrawals", ResourceType = typeof(OrderResource))]
        public float AllAvailableWithdrawals { get; set; }

        [Display(Name = "SellerDebt", ResourceType = typeof(OrderResource))]
        public float SellerDebt { get; set; }

        public float TotalWithdrawalsPrevious { get; set; }
        public float TotalWithdrawalsPreviousCost { get; set; }
        public float WaitingWithdrawalConfirmation { get; set; }

        public float CurrentAvailableWithdrawals { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        [Required]
        public Currency Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        public UserType UserType { get; set; }
        public List<Guid> AllOrderItemWithdrawalsList { get; set; }
        public bool IsWithdrawalRefunded { get; set; }
        public bool HasWithdrawalOrder { get; set; }
    }
}
