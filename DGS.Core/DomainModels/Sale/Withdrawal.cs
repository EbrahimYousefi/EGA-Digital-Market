using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class Withdrawal : BaseEntity
    {
        public Guid? CategoryId { get; set; }
        public Guid? ProductId { get; set; }
        public int WithdrawalTime { get; set; }

        public virtual Product Product { get; set; }
        public virtual Category Category { get; set; }
    }
}
