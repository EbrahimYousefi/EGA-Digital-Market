using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class CouponOrderItem : BaseEntity
    {
        public Guid OrderItemId { get; set; }
        public Guid CouponItemsId { get; set; }
        public Guid UserId { get; set; }
        public int Quantity { get; set; }

        public virtual OrderItem OrderItem { get; set; }
        public virtual CouponItems CouponItems { get; set; }
        public virtual User User { get; set; }
    }
}
