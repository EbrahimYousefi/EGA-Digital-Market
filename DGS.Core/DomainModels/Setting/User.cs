using Agrin2.Entities;
using DGS.Core.DomainConfigurations.Balance;
using DGS.Core.DomainModels.Balance;
using DGS.Core.DomainModels.Blogs;
using DGS.Core.DomainModels.Chat;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Review;
using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGS.Core.DomainModels.Setting
{
    public class User : BaseEntity
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string KurdishName { get; set; }
        public string EnglishName{ get; set; }
        public string ArabicName { get; set; }
        public string FamilyName { get; set; }
        public string Mobile { get; set; }
        public string MobileCode { get; set; }
        public string Tell { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Nationality { get; set; }
        public bool IsConfirmed { get; set; }
        public bool RequestBecomeSeller { get; set; }
        public UserType UserType { get; set; }
        public SellerType SellerType { get; set; }
        public SellerType RequestBecomeSellerType { get; set; }
        public RequestBecomeSellerStatus RequestBecomeSellerStatus { get; set; }
        public DateTime? BirthDate { get; set; }
        public int Code { get; set; }
        public string CompanyName { get; set; }
        public string RegistrationNumber { get; set; }
        public string TaxNumber { get; set; }
        public BusinessEntityType BusinessEntityType { get; set; }
        public MonthlyTurnover MonthlyTurnover { get; set; }
        public string PayoutDestination { get; set; }
        public CompanyRole CompanyRole { get; set; }
        public bool IsSuspended { get; set; }
        public int NumberOfAttempt { get; set; }
        public bool IsVerified { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public string TwoFactorCode { get; set; }
        public DateTime? TwoFactorExpiryDate { get; set; }
        public VerificationStatus VerificationStatus { get; set; }
        public bool HasNews { get; set; }

        public virtual WalletUserAccount WalletUserAccount { get; set; }
        public virtual ICollection<Conversation> Conversations { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; }
        public virtual ICollection<ConversationDetail> ConversationDetails { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
        public virtual ICollection<CouponItems> CouponItems { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Permission> Permissions { get; set; }
        public virtual ICollection<ProductUser> ProductUsers { get; set; }
        public virtual ICollection<Product> Products { get; set; }
        public virtual ICollection<Coupon> Coupons { get; set; }
        public virtual ICollection<CouponOrderItem> CouponOrderItems { get; set; }
        public virtual ICollection<UserAddress> UserAddresses { get; set; }
        public virtual ICollection<OrderItemRefund> OrderItemRefunds { get; set; }
        public virtual ICollection<WithdrawalHistory> WithdrawalHistories { get; set; }
        public virtual ICollection<ContactsUs> ContactsUs { get; set; }
        public virtual ICollection<UserContact> UserContacts { get; set; }
        public virtual ICollection<Wallet> Wallets { get; set; }
        public virtual ICollection<WalletAssign> WalletAssigns { get; set; }
        public virtual ICollection<WalletProgressHistory> WalletProgressHistories { get; set; }
        public virtual ICollection<UserEmailConfirmCode> UserEmailConfirmCodes { get; set; }
        public virtual ICollection<Blog> Blogs { get; set; }
        public virtual ICollection<News> News { get; set; }
        public virtual ICollection<ProductUserBlackList> ProductUserBlackLists { get; set; }
        public virtual ICollection<UserLoginActivity> UserLoginActivities { get; set; }
        public virtual ICollection<UserToken> UserTokens { get; set; }
        public virtual ICollection<UserBlockHistory> UserBlockHistories { get; set; }
    }
    public enum UserType
    {
        Admin,
        Seller,
        Customer, 
        SubAdmin,
        Unknown
    }

    public enum SellerType
    {
        None,
        Individual,
        Business,
    }

    public enum BusinessEntityType
    {
        SoleTrader,
        Company,
        Partnership
    }

    public enum MonthlyTurnover
    {
        [Display(Name = "up to 10k")]
        UpTo10Thousand,

        [Display(Name = "10k - 50k")]
        Between10And50Thousand,

        [Display(Name = "50k - 100k")]
        Between50And100Thousand,

        [Display(Name = "10k - 500k")]
        Between100And500Thousand,

        [Display(Name = "over 500k")]
        Over500Thousand
    }

    public enum CompanyRole
    {
        Owner,
        [Display(Name = "Lawyer, trustee or other legal representative")]
        Lawyer
    }

    public enum RequestBecomeSellerStatus
    {
        Waiting,
        Requested,
        Rejected,
        Accepted
    }

    public enum VerificationStatus
    {
        Waiting,
        Requested,
        Rejected,
        Accepted,
        RequestToRefund
    }
}
