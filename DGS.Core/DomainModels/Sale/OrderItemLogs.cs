using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class OrderItemLogs : BaseEntity
    {
        public Guid OrderItemId { get; set; }
        public string Logs { get; set; }
        public int OrderItemNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string EnglishTitle { get; set; }
        public float Price { get; set; }
        public string WebSiteProfit { get; set; }
        public Currency Currency { get; set; }
        public int Quantity { get; set; }
        public string Email { get; set; }
        public string SellerEmail { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public PaymentType PaymentType { get; set; }
        public float RemainingPrice { get; set; }
        public float AdditionalPrice { get; set; }
        public float DiscountPriceValue { get; set; }
        public bool HasCoupon { get; set; }
        public Currency CouponCurrency { get; set; }
        public bool IsNotSatisfy { get; set; }
        public bool CouponBySum { get; set; }
        public string CouponCode { get; set; }
        public float CouponRateValue { get; set; }
        public float BasePrice { get; set; }
        public float PaymentMethodCommission { get; set; }
        public float CommissionAmountValue { get; set; }
        public OrderWithdrawalStatus OrderWithdrawalStatus { get; set; }
        public int WithdrawalTime { get; set; }
        public int RemainingWithdrawalTime { get; set; }

        public virtual OrderItem OrderItem { get; set; }
    }
}
