using Agrin2.Entities;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Review
{
    public class Comment : BaseEntity
    {
        public Guid ProductUserId { get; set; }
        public Guid UserId { get; set; }
        public Guid OrderItemId { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public CommentStatus Status { get; set; }
        public CommentType CommentTypes { get; set; }
        public Guid? ParentId { get; set; }


        public virtual ProductUser ProductUser { get; set; }
        public virtual User User { get; set; }
        public virtual OrderItem OrderItem { get; set; }
        public Comment comment { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
    }

    public enum CommentType
    {
        Like,
        Dislike,
        Reply
    }
    public enum CommentStatus
    {
        Waiting,
        Accepted,
        Rejected
    }
}
