using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Sale
{
    public class CouponItems : BaseEntity
    {
        public Guid? ProductUserId { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? UserId { get; set; }
        public Guid CouponId { get; set; }

        public virtual ProductUser ProductUser { get; set; }
        public virtual Category Category { get; set; }
        public virtual User User { get; set; }
        public virtual Coupon Coupon { get; set; }
        public virtual ICollection<CouponOrderItem> CouponOrderItems { get; set; }
    }
}
