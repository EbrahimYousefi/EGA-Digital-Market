using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGS.Core.DomainModels.Sale
{
    public class Coupon : BaseEntity
    {
        public DateTime FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public float Rate { get; set; }
        public string CouponName { get; set; }
        public int AmountOfUses { get; set; }
        public int Count { get; set; }
        public bool IsSum { get; set; }
        public bool IsPercentage { get; set; }
        public string CouponCode { get; set; }
        public Guid UserId { get; set; }
        public Currency Currency { get; set; }
        public CouponType CouponType { get; set; }

        public virtual ICollection<CouponItems> CouponItems { get; set; }
        public virtual User User { get; set; }
    }

    public enum CouponType
    {
        Discount,
        [Display(Name = "Cash Delivery")]
        InPersonPayment
    }
}
