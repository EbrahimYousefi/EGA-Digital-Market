using Agrin2.Entities;
using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Commudity
{
    public class PriceDiscount : BaseEntity
    {
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public float Rate { get; set; }
        public Guid ProductUserId { get; set; }

        public virtual ProductUser ProductUser { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
