using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class SellerProfitViewModel
    {
        [Display(Name = "TotalSale", ResourceType = typeof(OrderResource))]
        public float TotalSale { get; set; }

        [Display(Name = "SellerProfit", ResourceType = typeof(OrderResource))]
        public float SellerProfit { get; set; }

        [Display(Name = "SiteProfit", ResourceType = typeof(OrderResource))]
        public float SiteProfit { get; set; }

        [Display(Name = "SellerRefundFee", ResourceType = typeof(OrderResource))]
        public float SellerRefundFee { get; set; }

        [Display(Name = "AllAvailableWithdrawals", ResourceType = typeof(OrderResource))]
        public float AvailableWithdrawals { get; set; }

        [Display(Name = "SellerDebt", ResourceType = typeof(OrderResource))]
        public float SellerDebt { get; set; }
    }

    public class SellerDebetViewModelList : BaseViewModel
    {
        [Display(Name = "SellerEmail", ResourceType = typeof(OrderResource))]
        public string SellerEmail { get; set; }

        [Display(Name = "SellerDebt", ResourceType = typeof(OrderResource))]
        public float SellerDebt { get; set; }

        [Display(Name = "TotalSale", ResourceType = typeof(OrderResource))]
        public float TotalSale { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }
    }

    public class SellerProfitViewModelList : BaseViewModel
    {
        [Display(Name = "SellerEmail", ResourceType = typeof(OrderResource))]
        public string SellerEmail { get; set; }

        [Display(Name = "SellerProfit", ResourceType = typeof(OrderResource))]
        public float SellerProfit { get; set; }

        [Display(Name = "TotalSale", ResourceType = typeof(OrderResource))]
        public float TotalSale { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }
    }

    public class SellerSiteProfitViewModelList : BaseViewModel
    {
        [Display(Name = "SellerEmail", ResourceType = typeof(OrderResource))]
        public string SellerEmail { get; set; }

        [Display(Name = "SiteProfit", ResourceType = typeof(OrderResource))]
        public float SiteProfit { get; set; }

        [Display(Name = "TotalSale", ResourceType = typeof(OrderResource))]
        public float TotalSale { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }
    }

    public class SellerWithdrawalViewModelList : BaseViewModel
    {
        [Display(Name = "SellerEmail", ResourceType = typeof(OrderResource))]
        public string SellerEmail { get; set; }

        [Display(Name = "AllAvailableWithdrawals", ResourceType = typeof(OrderResource))]
        public float AvailableWithdrawals { get; set; }

        [Display(Name = "TotalSale", ResourceType = typeof(OrderResource))]
        public float TotalSale { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }
    }
}
