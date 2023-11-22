using Agrin2.Entities;
using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Commudity
{
    public class ProductUserPriceHistory : BaseEntity
    {
        public Guid ProductUserId { get; set; }
        public float Price { get; set; }
        public Currency Currency { get; set; }

        public virtual ProductUser ProductUser { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
