using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Chat
{
    public class ChatOrderItemDetailViewModel
    {
        public ChatOrderItemDetailViewModel()
        {
            FileContentList = new List<DocumentViewModel>();
        }

        public Guid Id { get; set; }
        public int OrderItemNo { get; set; }
        public Guid ProductKeyId { get; set; }
        public Guid ProductUserId { get; set; }
        public DateTime DateOfPurchase { get; set; }
        public DateTime DateOfInvoice { get; set; }
        public string ProductKey { get; set; }
        public ProductKeyType ProductKeyType { get; set; }
        public string Email { get; set; }
        public bool IsVerified { get; set; }
        public string Ip { get; set; }
        public OrderStatus PaymentStatus { get; set; }
        public PaymentType PaymentType { get; set; }
        public float TotalPayed { get; set; }
        public float RemainingPrice { get; set; }
        public float WalletBalance { get; set; }
        public float SiteProfit { get; set; }
        public Currency Currency { get; set; }
        public int? DeliveryTime { get; set; }
        public ProductType ProductType { get; set; }
        public int ProductUserCode { get; set; }
        public UserType UserType { get; set; }
        public Guid CustomerId { get; set; }
        public Guid SellerId { get; set; }
        public bool IsBlock { get; set; }
        public ProductUserType ProductUserType { get; set; }
        public bool HasParameters { get; set; }
        public List<DocumentViewModel> FileContentList { get; set; }
    }
}
