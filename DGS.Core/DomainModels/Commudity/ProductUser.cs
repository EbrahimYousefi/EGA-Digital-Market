using Agrin2.Entities;
using DGS.Core.DomainModels.Chat;
using DGS.Core.DomainModels.Review;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DGS.Core.DomainModels.Commudity
{
    public class ProductUser : BaseEntity
    {
        public string Title { get; set; }
        public string EnglishDescription { get; set; }
        public string KurdishDescription { get; set; }
        public string ArabicDescription { get; set; }
        public string RussianDescription { get; set; }
        public string EnglishVariableItemName { get; set; }
        public string KurdishVariableItemName { get; set; }
        public string ArabicVariableItemName { get; set; }
        public string RussianVariableItemName { get; set; }
        public string VariableUnitName { get; set; }
        public int? VariableItemUnit { get; set; }
        public int? VariableMinimumPurchase { get; set; }
        public int? VariableMaximumPurchase { get; set; }
        public VariableProductRestrictions? VariableProductRestrictions { get; set; }
        public bool? VariableAllowIntegerValues { get; set; }
        public bool? IsUnlimited { get; set; }
        public float Price { get; set; }
        public int Stock { get; set; }
        public Guid ProductId { get; set; }
        public Guid UserId { get; set; }
        public Currency Currency { get; set; }
        public bool IsCanEdit { get; set; }
        public Status CurrentStatus { get; set; }
        public string InstructionsOfUse { get; set; }
        public int Code { get; set; }
        public int? DeliveryTime { get; set; }
        public DateTime? EndEditTime { get; set; }
        public bool IsCanCouponGenerate { get; set; }
        public Guid? ProfitRangeId { get; set; }
        public ProductUserType? ProductUserType { get; set; }
        public string ParametersValue { get; set; }
        public bool HasParameters { get; set; }

        public virtual Product Product { get; set; }
        public virtual ProfitRange ProfitRange { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<ProductKey> ProductKeys { get; set; }
        public virtual ICollection<ProductUserHistory> ProductUserHistories { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
        public virtual ICollection<CouponItems> CouponItems { get; set; }
        public virtual ICollection<PriceDiscount> PriceDiscounts { get; set; }
        public virtual ICollection<Conversation> Conversations { get; set; }
        public virtual ICollection<ProductUserPriceHistory> ProductUserPriceHistories { get; set; }
    }

    public enum ProductUserType
    {
        FixedPriceUniqueText,
        FixedPriceUniqueFile,
        PreOrderProduct,
        VariablePriceProduct,
    }

    public enum VariableProductRestrictions
    {
        WithoutRestrictions,
        MinimumMaximumRestrictions
    }
}