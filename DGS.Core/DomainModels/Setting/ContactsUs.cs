using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class ContactsUs : BaseEntity
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string OrderNumber { get; set; }
        public string Message { get; set; }
        public int Code { get; set; }
        public Guid? UserId { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<ReplyContact> ReplyContacts { get; set; }
    }
}
