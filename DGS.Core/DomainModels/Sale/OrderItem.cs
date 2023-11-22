using Agrin2.Entities;
using DGS.Core.DomainModels.Chat;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Review;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Sale
{
    public class OrderItem : BaseEntity
    {
        public Guid ProductUserId { get; set; }
        public Guid ProductUserPriceHistoryId { get; set; }
        public Guid? ProductKeyId { get; set; }
        public Guid? PriceDiscountId { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProfitRangeHistoryId { get; set; }
        public int Quantity { get; set; }
        public int OrderItemNo { get; set; }
        public float AmountPaid { get; set; }
        public string Description { get; set; }
        public float AdditionalPrice { get; set; }
        public string ProductUserParameters { get; set; }
        public bool IsNotSatisfy { get; set; }
        public string VariablePriceProductContent { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public OrderWithdrawalStatus OrderWithdrawalStatus { get; set; }

        public virtual ProductUser ProductUser { get; set; }
        public virtual ProductUserPriceHistory ProductUserPriceHistory { get; set; }
        public virtual Order Order { get; set; }
        public virtual PriceDiscount PriceDiscount { get; set; }
        public virtual ProductKey ProductKey { get; set; }
        public virtual ProfitRangeHistory ProfitRangeHistory { get; set; }
        public virtual ICollection<CouponOrderItem> CouponOrderItems { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<Conversation> Conversations { get; set; }
        public virtual ICollection<OrderItemRefund> OrderItemRefunds { get; set; }
        public virtual ICollection<WithdrawalHistory> WithdrawalHistories { get; set; }
        public virtual ICollection<WithdrawalOrderItemHistory> WithdrawalOrderItemHistories { get; set; }
        public virtual ICollection<OrderItemLogs> OrderItemLogs { get; set; }
    }

    public enum OrderStatus
    {
        Paid,
        Refunded,
        [Display(Name = "Cash Delivery")]
        InPerson,
        [Display(Name = "Waiting For Payment")]
        Waiting,
        Failed,
    }

    public enum OrderWithdrawalStatus
    {
        [Display(Name = "No Withdrawal")]
        NoWithdrawal,
        [Display(Name = "Waiting")]
        WaitingForSpecificWithdrawal,
        [Display(Name = "Waiting")]
        WaitingForAllWithdrawal,
        [Display(Name = "Accepted")]
        Accepted,
    }
}
