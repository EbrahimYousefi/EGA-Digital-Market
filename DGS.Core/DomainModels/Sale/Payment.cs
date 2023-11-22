using Agrin2.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DGS.Core.DomainModels.Sale
{
    public class Payment : BaseEntity
    {
        public Guid OrderId { get; set; }
        public PaymentType PaymentType { get; set; }
        public PaymentStatus PaymentStatus { get; set; }
        public Currency Currency { get; set; }
        public float Total { get; set; }
        public DateTime Date { get; set; }
        public DateTime? ConfirmDate { get; set; }
        public string Ip { get; set; }
        public virtual Order Order { get; set; }
    }

    public enum PaymentType
    {
        PayPal,
        Bitcoin,
        Visa,
        MasterCard,
        FastPay,
        USDTTRC20,
        USDTERC20,
        AsiaHawala,
        ZainCash,
        WebMoney,
        DebitCard,
        CreditCard,
        Yana,
        Stripe,
        Wallet,
        [Display(Name = "Visa/Mastercard")]
        QI,
        Crypto
    }

    public enum PaymentStatus
    {
        [Display(Name = "Waiting For Payment")]
        Waiting,
        Paid,
        Failed,
        [Display(Name = "Cash Delivery")]
        InPerson
    }
}
