using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class FinalOrederViewModel
    {
        public Guid OrderItemId { get; set; }
        public int OrderItemNo { get; set; }
        public DateTime OrderItemCreatedDate { get; set; }
        public int OrderItemQuantity { get; set; }
        public Guid OrderItemPriceDiscountId { get; set; }
        public Guid ProductUserId { get; set; }
        public float ProductUserPrice { get; set; }
        public Currency ProductUserPriceCurrency { get; set; }
        public Currency PaymentCurrency { get; set; }
        public PaymentType PaymentType { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public float PriceDiscountRate { get; set; }
        public float ProfitRangeRate { get; set; }
        public Currency ProfitRangeCurrency { get; set; }
        public bool ProfitRangeIsPercentage { get; set; }
        public bool ProfitRangeIsSum { get; set; }
        public string CustomerEmail { get; set; }
        public Guid CouponItemId { get; set; }
        public float CouponRate { get; set; }
        public bool CouponIsPercentage { get; set; }
        public bool CouponIsSum { get; set; }
        public Guid CouponUserId { get; set; }
        public int CouponQuantity { get; set; }
    }
}
