using Agrin2.Entities;
using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Text;

namespace DGS.Core.DomainModels.Communication
{
    public class Notification : BaseEntity
    {
        public Guid From { get; set; }
        public Guid To { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
        public DateTime? ReadDate { get; set; }
        public string Title { get; set; }
        public NotificationType NotificationType { get; set; }
        public EntityType EntityType { get; set; }
        public Guid RelatedId { get; set; }

        public virtual User User { get; set; }
    }

    public enum NotificationType
    {
        Complaint,
        AdminMessage,
        Typical,
        Like
    }

    public enum EntityType
    {
        SellerChatList,
        CustomerChatList,
        ProductList,
        EditProductUserList,
        CouponList,
        CustomerCouponList,
        RefundList,
        AdminRequestToSellerList,
        CustomerRequestToSellerList,
        CommentList,
        SaleProduct,
        CustomerRefundList,
        WithdrawalHistory,
        Contacts,
        AcceptProductUserList,
        AccountVerification,
        AccountVerificationRefundList,
        NewsList,
        AdminChatList
    }
}
