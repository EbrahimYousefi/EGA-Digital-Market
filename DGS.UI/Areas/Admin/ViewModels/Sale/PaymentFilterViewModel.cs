using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Payment;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class PaymentFilterViewModel
    {
        [Display(Name = "PaymentType", ResourceType = typeof(PaymentResource))]
        public PaymentType? PaymentType { get; set; }
        public IEnumerable<SelectListItem> PaymentTypeList { get; set; }

        [Display(Name = "PaymentStatus", ResourceType = typeof(PaymentResource))]
        public PaymentStatus? PaymentStatus { get; set; }
        public IEnumerable<SelectListItem> PaymentStatusList { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(PaymentResource))]
        public Currency? Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        [Display(Name = "FromPrice", ResourceType = typeof(PaymentResource))]
        public int? FromPrice { get; set; }

        [Display(Name = "CustomerInformation", ResourceType = typeof(PaymentResource))]
        public string OrderUserEmail { get; set; }

        [Display(Name = "ToPrice", ResourceType = typeof(PaymentResource))]
        public int? ToPrice { get; set; }

        [Display(Name = "FromCreateDate", ResourceType = typeof(PaymentResource))]
        public DateTime? FromCreateDate { get; set; }

        [Display(Name = "ToCreateDate", ResourceType = typeof(PaymentResource))]
        public DateTime? ToCreateDate { get; set; }
    }
}
