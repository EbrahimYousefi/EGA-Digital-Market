using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class UserLoginActivity : BaseEntity
    {
        public Guid UserId { get; set; }
        public DateTime EnterDate { get; set; }
        public DateTime? ExitDate { get; set; }
        public string Ip { get; set; }

        public virtual User User { get; set; }

    }
}
