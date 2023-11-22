using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class CustomerOrderList : BaseViewModel
    {
        [Display(Name = "OrderOrderNo", ResourceType = typeof(OrderResource))]
        public int OrderItemNo { get; set; }

        [Display(Name = "PurchaseDate", ResourceType = typeof(OrderResource))]
        public DateTime PurchaseDate { get; set; }

        [Display(Name = "CustomerEmail", ResourceType = typeof(OrderResource))]
        public string  CustomerEmail { get; set; }

        [Display(Name = "SellerEmail", ResourceType = typeof(OrderResource))]
        public string SellerEmail { get; set; }

        [Display(Name = "ProductTitle", ResourceType = typeof(OrderResource))]
        public string ProductTitle { get; set; }

        [Display(Name = "PaymentType", ResourceType = typeof(OrderResource))]
        public PaymentType PaymentType { get; set; }

        [Display(Name = "PaymentStatus", ResourceType = typeof(OrderResource))]
        public PaymentStatus PaymentStatus { get; set; }

        [Display(Name = "PayedAmount", ResourceType = typeof(OrderResource))]
        public float PayedAmount { get; set; }

        [Display(Name = "AdditionalPriceValue", ResourceType = typeof(OrderResource))]
        public float AdditionalPrice { get; set; }

        [Display(Name = "RemainingPrice", ResourceType = typeof(OrderResource))]
        public float RemainingPrice { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }

        [DoNotShow]
        public int Quantity { get; set; }

        [DoNotShow]
        public Guid OrderId { get; set; }

        [DoNotShow]
        public Guid ProductUserId { get; set; }

        [DoNotShow]
        public Guid PriceDiscountId { get; set; }

        [DoNotShow]
        public Guid ProductUserPriceHistoryId { get; set; }

        [DoNotShow]
        public Currency ProductCurrency { get; set; }

        [DoNotShow]
        public float OrginalPrice { get; set; }
    }
}
