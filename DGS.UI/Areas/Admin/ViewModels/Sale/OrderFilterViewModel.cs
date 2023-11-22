using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class OrderFilterViewModel
    {
        [Display(Name = "OrderOrderNo", ResourceType = typeof(OrderResource))]
        public int? OrderOrderNo { get; set; }

        [Display(Name = "EnglishTitle", ResourceType = typeof(OrderResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "FromPrice", ResourceType = typeof(OrderResource))]
        public int? FromPrice { get; set; }

        [Display(Name = "ToPrice", ResourceType = typeof(OrderResource))]
        public int? ToPrice { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency? Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        [Display(Name = "Email", ResourceType = typeof(OrderResource))]
        public string Email { get; set; }

        [Display(Name = "PaymentStatus", ResourceType = typeof(OrderResource))]
        public OrderStatus? OrderStatus { get; set; }
        public IEnumerable<SelectListItem> OrderStatusList { get; set; }

        [Display(Name = "PaymentType", ResourceType = typeof(OrderResource))]
        public PaymentType? PaymentType { get; set; }
        public IEnumerable<SelectListItem> PaymentTypeList { get; set; }

        [Display(Name = "FromCreateDate", ResourceType = typeof(OrderResource))]
        public DateTime? FromCreateDate { get; set; }

        [Display(Name = "ToCreateDate", ResourceType = typeof(OrderResource))]
        public DateTime? ToCreateDate { get; set; }
    }
}
