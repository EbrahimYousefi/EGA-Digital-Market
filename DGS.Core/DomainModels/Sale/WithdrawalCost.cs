using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class WithdrawalCost : BaseEntity
    {
        public Guid WithdrawalPaymentTypesId { get; set; }
        public float ExchangeRate { get; set; }
        public float Amount { get; set; }
        public Currency Currency { get; set; }

        public virtual WithdrawalPaymentTypes WithdrawalPaymentTypes { get; set; }
    }
}
