using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Sale
{
    public class PaymentToken : BaseEntity
    {
        public string Token { get; set; }
        public bool IsUsed { get; set; }
    }
}
