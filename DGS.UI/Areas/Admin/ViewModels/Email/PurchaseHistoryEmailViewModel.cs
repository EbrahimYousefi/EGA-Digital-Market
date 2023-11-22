using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Helper.EntityHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class PurchaseHistoryEmailViewModel
    {
        public PurchaseHistoryEmailViewModel()
        {
            OrderItemList = new List<GeneralOrderViewModel>();
        }

        public string PageLink { get; set; }
        public int OrderNo { get; set; }
        public bool InPersonPayment { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerName { get; set; }
        public string SellerEmail { get; set; }
        public string SellerName { get; set; }
        public string CustomerPhoneNumber { get; set; }
        public DateTime DeliveryTime { get; set; }
        public int Quantity { get; set; }
        public string Key { get; set; }
        public PaymentType PaymentType { get; set; }
        public Currency Currency { get; set; }
        public float Total { get; set; }
        public float AmountPaid { get; set; }
        public float Discount { get; set; }
        //public float Total
        //{
        //    get
        //    {
        //        float sum = 0;
        //        foreach (var item in OrderItemList)
        //        {
        //            sum += item.Price * item.Quantity;
        //        }
        //        return sum;
        //    }
        //    set
        //    {
        //        value = this.Total;
        //    }
        //}
        //public float AmountPaid
        //{
        //    get
        //    {
        //        float amountPaid = 0;
        //        foreach (var item in OrderItemList)
        //        {
        //            amountPaid += item.FinalPrice * item.Quantity;
        //        }
        //        return amountPaid;
        //    }
        //    set
        //    {
        //        value = this.AmountPaid;
        //    }
        //}
        //public float Discount
        //{
        //    get
        //    {
        //        return Total - AmountPaid;
        //    }
        //    set
        //    {
        //        value = this.AmountPaid;
        //    }
        //}
        public float CashDeliveryAmount { get; set; }
        public float NewDiscount { get; set; }
        public DateTime Date { get; set; }
        public AddressViewModel Address { get; set; }
        public List<GeneralOrderViewModel> OrderItemList { get; set; }
    }
}
