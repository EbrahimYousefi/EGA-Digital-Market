using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class PaymentMethod : BaseEntity
    {
        public string Title { get; set; }
        public float Commission { get; set; }
        public float? VerificationAmount { get; set; }
        public bool NeedVerificationAmount { get; set; }
        public PaymentType PaymentType { get; set; }

        public virtual ICollection<ProductPaymentMethod> ProductPaymentMethods { get; set; }
    }
}
