using Agrin2.Entities;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;

namespace DGS.Core.DomainModels.Commudity
{
    public class Category : BaseEntity
    {
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public Guid ParentId { get; set; }
        public int Code { get; set; }

        public Category category { get; set; }
        public virtual ICollection<Category> Categories { get; set; }
        public virtual ICollection<CategoryTag> CategoryTags { get; set; }
        public virtual ICollection<ProductCategory> ProductCategories { get; set; }
        public virtual ICollection<CouponItems> CouponItems { get; set; }
        public virtual ICollection<ProfitRange> ProfitRanges { get; set; }
        public virtual ICollection<Withdrawal> Withdrawals { get; set; }
        public virtual ICollection<HomeSectionCategory> HomeSectionCategories { get; set; }
    }
}
