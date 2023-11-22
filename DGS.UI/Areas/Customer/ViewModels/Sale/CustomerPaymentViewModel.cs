using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Customer.Sale.Payment;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Sale
{
    public class CustomerPaymentViewModelList : BaseViewModel
    {
        [Display(Name = "Date", ResourceType = typeof(PaymentResource))]
        public DateTime Date { get; set; }

        [Display(Name = "PaymentType", ResourceType = typeof(PaymentResource))]
        public PaymentType PaymentType { get; set; }

        [Display(Name = "PaymentStatus", ResourceType = typeof(PaymentResource))]
        public PaymentStatus PaymentStatus { get; set; }

        [Display(Name = "Total", ResourceType = typeof(PaymentResource))]
        public float Total { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(PaymentResource))]
        public Currency Currency { get; set; }
    }
}
