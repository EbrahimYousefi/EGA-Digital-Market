using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class OrderItemRefund : BaseEntity
    {
        public Guid OrderItemId { get; set; }
        public Guid UserId { get; set; }
        public string PaymentMethodNumber { get; set; }
        public RefundStatus RefundStatus { get; set; }
        public float? RefundFee { get; set; }
        public Currency? Currency { get; set; }

        public virtual User User { get; set; }
        public virtual OrderItem OrderItem { get; set; }
    }

    public enum RefundStatus
    {
        Waiting,
        [Display(Name = "In Progress")]
        InProgress,
        Refunded
    }
}
