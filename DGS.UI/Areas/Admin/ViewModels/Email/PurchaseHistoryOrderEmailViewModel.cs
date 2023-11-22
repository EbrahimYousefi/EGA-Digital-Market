using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class PurchaseHistoryOrderEmailViewModel
    {
        public Guid Id { get; set; }
        public Guid ProductUserId { get; set; }
        public Guid PriceDiscountId { get; set; }
        public string ProductTitle { get; set; }
        public string SellerUserName { get; set; }
        public string SellerEmail { get; set; }
        public string SellerName { get; set; }
        public int Quantity { get; set; }
        public float Price { get; set; }
        public float FinalPrice { get; set; }
        public int Code { get; set; }
        public int Stock { get; set; }
        public Currency Currency { get; set; }
    }
}
