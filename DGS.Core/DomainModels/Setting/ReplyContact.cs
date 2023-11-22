using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class ReplyContact : BaseEntity
    {
        public Guid ContactsUsId { get; set; }
        public string Message { get; set; }
        public DateTime ReplyDate { get; set; }

        public virtual ContactsUs ContactsUs { get; set; }
    }
}
