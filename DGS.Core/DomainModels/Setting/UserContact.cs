using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class UserContact : BaseEntity
    {
        public string InstagramLink { get; set; }
        public string TelegramLink { get; set; }
        public string TwitterLink { get; set; }
        public string FacebookLink { get; set; }
        public string CompanyPhone { get; set; }
        public string CompanyName { get; set; }
        public Guid UserId { get; set; }

        public virtual User User { get; set; }
    }
}
