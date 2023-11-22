using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class ProfitRangeHistory : BaseEntity
    {
        public Guid ProfitRangeId { get; set; }
        public float Rate { get; set; }

        public virtual ProfitRange ProfitRange { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}