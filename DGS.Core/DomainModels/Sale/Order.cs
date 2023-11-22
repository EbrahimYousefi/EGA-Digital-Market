using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Sale
{
    public class Order : BaseEntity
    {
        public Guid UserId { get; set; }
        public DateTime Date { get; set; }
        public int OrderNo { get; set; }
        public string TransactionId { get; set; }
        public bool IsConfirm { get; set; }
        public bool NeedToVerification { get; set; }
        public float CommissionAmount { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
        public virtual ICollection<Payment> Payments { get; set; }
    }
}
