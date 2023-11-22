using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGS.Core.DomainModels.Sale
{
    public class ProfitRange : BaseEntity
    {
        public float Rate { get; set; }
        public bool IsSum { get; set; }
        public bool IsPercentage { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? ProductId { get; set; }
        public ProfitRangeType ProfitRangeType { get; set; }
        public Currency Currency { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public virtual Product Product { get; set; }
        public virtual Category Category { get; set; }
        public virtual ICollection<ProductUser> ProductUsers { get; set; }
        public virtual ICollection<ProfitRangeHistory> ProfitRangeHistories { get; set; }
    }

    public enum ProfitRangeType
    {
        [Display(Name = "Based on seller price")]
        SellerPrice,
        [Display(Name = "Based on additional amount to the seller's price")]
        AdditionalAmount
    }
}
