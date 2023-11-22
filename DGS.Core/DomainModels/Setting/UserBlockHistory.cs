using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class UserBlockHistory : BaseEntity
    {
        public Guid UserId { get; set; }
        public string BockReason { get; set; }

        public virtual User User { get; set; }
    }
}
