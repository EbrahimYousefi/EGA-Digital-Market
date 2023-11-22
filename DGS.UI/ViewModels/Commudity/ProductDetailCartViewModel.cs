using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class ProductDetailCartViewModel
    {
        public ProductDetailCartViewModel()
        {
            CouponOrderItems = new List<CouponOrderItemViewModel>();
        }

        public Guid Id { get; set; }
        public string ProductEnglishTitle { get; set; }
        public int ProductCode { get; set; }
        public string Title { get; set; }
        public int Code { get; set; }
        public string PlatformEnglishTitle { get; set; }
        public int PlatformCode { get; set; }
        public int CartCount { get; set; }
        public float Price { get; set; }
        public float DiscountPrice { get; set; }
        public float FinalPrice { get; set; }
        public Guid ProfitRangeId { get; set; }
        public float PriceDiscountRate { get; set; }
        public int Stock { get; set; }
        public Currency Currency { get; set; }
        public string UserName { get; set; }
        public bool IsPreorder { get; set; }
        public Guid? PriceDiscountId { get; set; }
        public bool IsInPersonPayment { get; set; }
        public bool UsedInCashPay { get; set; }
        public string CouponCode { get; set; }
        public bool HasProductCoupon { get; set; }
        public ProductUserType ProductUserType { get; set; }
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
        public string VariablePriceProductUnitValue { get; set; }
        public string ParametersValue { get; set; }
        public bool HasParameters { get; set; }
        public DocumentViewModel DefaultDocument { get; set; }
        public DocumentViewModel PlatformIcon { get; set; }
        public List<CouponOrderItemViewModel> CouponOrderItems { get; set; }
    }
}
