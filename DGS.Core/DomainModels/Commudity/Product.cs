
using Agrin2.Entities;
using DGS.Core.DomainModels.Blogs;
using DGS.Core.DomainModels.Chat;
using DGS.Core.DomainModels.Review;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Commudity
{
    public class Product : BaseEntity
    {
        public int Code { get; set; }
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public string EnglishDescription { get; set; }
        public string ArabicDescription { get; set; }
        public string KurdishDescription { get; set; }
        public string RussianDescription { get; set; }
        public string SystemRequirement { get; set; }
        public string MacSystemRequirement { get; set; }
        public string LinuxSystemRequirement { get; set; }
        public string TextWarningTitle { get; set; }
        public string TextWarningMessage { get; set; }
        public string Publisher { get; set; }
        public bool IsPreorder { get; set; }
        public bool IsPrivate { get; set; }
        public bool IsPublic { get; set; }
        public string Developer { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public DateTime? Date { get; set; }
        public Status Status { get; set; }
        public Guid UserId { get; set; }
        public ProductType ProductType { get; set; }
        public int WithdrawalTime { get; set; }

        public virtual ICollection<ProductCategory> ProductCategories { get; set; }
        public virtual ICollection<ProductTag> ProductTags { get; set; }
        public virtual ICollection<ProductUser> ProductUsers { get; set; }
        public virtual ICollection<ProfitRange> ProfitRanges { get; set; }
        public virtual ICollection<Withdrawal> Withdrawals { get; set; }
        public virtual ICollection<BlogRelatedProducts> BlogRelatedProducts { get; set; }
        public virtual ICollection<ProductCountry> ProductCountries { get; set; }
        public virtual ICollection<Slider> Sliders { get; set; }
        public virtual ICollection<ProductPaymentMethod> ProductPaymentMethods { get; set; }

        public virtual User User { get; set; }
    }

    public enum ProductType
    {
        Digital,
        Physical,
        Downloadable
    }
}
