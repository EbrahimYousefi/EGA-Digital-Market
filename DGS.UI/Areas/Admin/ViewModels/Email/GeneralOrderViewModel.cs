using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class GeneralOrderViewModel
    {
        public Guid OrderItemId { get; set; }
        public Guid ProductUserId { get; set; }
        public Guid PriceDiscountId { get; set; }
        public Guid ProductKeyId { get; set; }
        public Guid ProductId { get; set; }
        public int DeliveryTime { get; set; }
        public int OrderItemNo { get; set; }
        public string Title { get; set; }
        public string SellerUserName { get; set; }
        public string SellerEmail { get; set; }
        public string SellerName { get; set; }
        public int Quantity { get; set; }
        public float Price { get; set; }
        public float FinalPrice { get; set; }
        public float OrginalPrice { get; set; }
        public int Code { get; set; }
        public int Stock { get; set; }
        public string NewStock { get; set; }
        public bool? Unlimited { get; set; }
        public string VariablePriceProductContent { get; set; }
        public Currency Currency { get; set; }
        public ProductType ProductType { get; set; }
        public DocumentViewModel DefaultDocument { get; set; }
        public DocumentViewModel PlatformIcon { get; set; }
    }
}
