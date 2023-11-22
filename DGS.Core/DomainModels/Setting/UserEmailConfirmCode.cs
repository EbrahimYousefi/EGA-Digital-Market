using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class UserEmailConfirmCode : BaseEntity
    {
        public string Code { get; set; }
        public bool IsUsed { get; set; }
        public DateTime ExpiryDate { get; set; }
        public Guid UserId { get; set; }

        public virtual User User { get; set; }
    }
}
