using Agrin2.Entities;
using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Commudity
{
    public class ProductPaymentMethod : BaseEntity
    {
        public Guid ProductId { get; set; }
        public Guid PaymentMethodId { get; set; }

        public virtual Product Product { get; set; }
        public virtual PaymentMethod PaymentMethod { get; set; }
    }
}
