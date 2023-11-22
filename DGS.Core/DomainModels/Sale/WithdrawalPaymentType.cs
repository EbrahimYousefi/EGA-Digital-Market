using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class WithdrawalPaymentTypes : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public virtual ICollection<WithdrawalCost> WithdrawalCosts { get; set; }
        public virtual ICollection<WithdrawalHistory> WithdrawalHistories { get; set; }

    }
}
