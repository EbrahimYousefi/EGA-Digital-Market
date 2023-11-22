using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class WithdrawalHistory : BaseEntity
    {
        public int WithdrawalNo { get; set; }
        public Guid UserId { get; set; }
        public Guid? OrderItemId { get; set; }
        public Guid WithdrawalPaymentTypesId { get; set; }
        public float Amount { get; set; }
        public float WithdrawalCost { get; set; }
        public float? ReceiveDebt { get; set; }
        public float TotalProfit { get; set; }
        public string TransactionId { get; set; }
        public string PaymentMethodNumber { get; set; }
        public DateTime Date { get; set; }
        public WithdrawalStatus WithdrawalStatus { get; set; }
        public Currency Currency { get; set; }
        public string Message { get; set; }
        public string Ip { get; set; }

        public virtual User User { get; set; }
        public virtual OrderItem OrderItem { get; set; }
        public virtual WithdrawalPaymentTypes WithdrawalPaymentTypes { get; set; }
        public virtual ICollection<WithdrawalOrderItemHistory> WithdrawalOrderItemHistories { get; set; }
    }

    public enum WithdrawalStatus
    {
        [Display(Name = "Waiting")]
        Waiting,
        [Display(Name = "Accepted")]
        Accepted,
        [Display(Name = "Rejected")]
        Rejected
    }
}
