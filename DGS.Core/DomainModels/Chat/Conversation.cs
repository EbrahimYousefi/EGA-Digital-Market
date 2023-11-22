using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Chat
{
    public class Conversation : BaseEntity
    {
        public Guid? OrderItemId { get; set; }
        public Guid? ProductUserId { get; set; }

        public Guid CreatorId { get; set; }       
        public string Title { get; set; }
        public int Code { get; set; }
        public ConversationType ConversationType { get; set; }

        public virtual ProductUser ProductUser { get; set; }  
        public virtual OrderItem OrderItem { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<ConversationDetail> ConversationDetails { get; set; }
    }

    public enum ConversationType
    {
        Buyers,
        Administration
    }
}
