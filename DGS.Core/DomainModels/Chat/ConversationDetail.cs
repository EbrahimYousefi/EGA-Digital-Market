using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Chat
{
    public class ConversationDetail : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid ConversationId { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadDate { get; set; }
        public MessageType MessageType { get; set; }
        public int Code { get; set; }

        public virtual User User { get; set; }
        public virtual Conversation Conversation { get; set; }
    }

    public enum MessageType
    {
        Text,
        File
    }
}
