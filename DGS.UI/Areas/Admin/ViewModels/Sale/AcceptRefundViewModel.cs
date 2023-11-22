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
    public class AcceptRefundViewModel : BaseViewModel
    {
        [Display(Name = "RefundFee", ResourceType = typeof(OrderResource))]
        [Required]
        public float? RefundFee { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        [Required]
        public Currency? Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }
    }
}
