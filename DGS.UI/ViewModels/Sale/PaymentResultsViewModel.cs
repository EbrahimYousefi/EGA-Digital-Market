using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class PaymentResultsViewModel
    {
        public Guid Id { get; set; }
        public DateTime CreateDate { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public PaymentType PaymentType { get; set; }
        public string Description { get; set; }
        public float PaymentAmount { get; set; }
    }
}
