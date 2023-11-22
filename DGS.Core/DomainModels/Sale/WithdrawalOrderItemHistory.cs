using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class WithdrawalOrderItemHistory : BaseEntity
    {
        public Guid OrderItemId { get; set; }
        public Guid WithdrawalHistoryId { get; set; }

        public virtual OrderItem OrderItem { get; set; }
        public virtual WithdrawalHistory WithdrawalHistory { get; set; }
    }
}
