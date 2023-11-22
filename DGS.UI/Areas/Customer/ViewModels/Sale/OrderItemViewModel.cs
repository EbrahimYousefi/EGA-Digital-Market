using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Customer.Sale.Order;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Sale
{
    public class OrderItemViewModelList : BaseViewModel
    {
        [Display(Name = "OrderOrderNo", ResourceType = typeof(OrderResource))]
        public int OrderItemNo { get; set; }

        [Display(Name = "CreatedDate", ResourceType = typeof(OrderResource))]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "ProductUserTitle", ResourceType = typeof(OrderResource))]
        public string ProductUserProductEnglishTitle { get; set; }

        [Display(Name = "PaidAmount", ResourceType = typeof(OrderResource))]
        public float PaidAmount { get; set; }

        [Display(Name = "RemainingPrice", ResourceType = typeof(OrderResource))]
        public float RemainingPrice { get; set; }

        [DoNotShow]
        public float OriginalPrice
        {
            get
            {
                return PaidAmount + RemainingPrice;
            }
        }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }

        [Display(Name = "PaymentStatus", ResourceType = typeof(OrderResource))]
        public OrderStatus OrderStatus { get; set; }

        [Display(Name = "Quantity", ResourceType = typeof(OrderResource))]
        public int Quantity { get; set; }

        [Display(Name = "Detail", ResourceType = typeof(OrderResource))]
        [Agrin2GridWidth(Value = "100px")]
        public string Detail
        {
            get
            {
                if (!IsVerified && (OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson))
                {
                    return "<a class='badge badge-success' style='color:#ffffff;cursor:pointer; font-weight: bolder;' onclick='verifyAccount()'>'" + DGS.Resource.Resource.Admin.BaseResource.VerifyNow + "'</a>";
                }
                if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && IsVerified)
                {
                    return "<a onclick='orderDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>";
                }
                else
                {
                    return "<i style='color:red' class='fa fa-ban' aria-hidden='true'></i>";
                }
            }
        }

        [DoNotShow]
        public bool IsVerified { get; set; }
    }

    public class CustomerOrderItemViewModelList : BaseViewModel
    {
        public int OrderItemNo { get; set; }

        public DateTime CreatedDate { get; set; }

        public string ProductUserProductEnglishTitle { get; set; }

        public string ProductUserProductCode { get; set; }

        public Guid ProductUserProductId { get; set; }

        public float PaidAmount { get; set; }

        public float RemainingPrice { get; set; }

        [DoNotShow]
        public float OriginalPrice
        {
            get
            {
                return PaidAmount + RemainingPrice;
            }
        }

        public Currency Currency { get; set; }

        public OrderStatus OrderStatus { get; set; }

        public int Quantity { get; set; }

        public string SellerUserName { get; set; }

        public string ProductPlatform { get; set; }

        public float ProductPrice { get; set; }

        public Currency ProductCurrency { get; set; }

        public bool IsVerified { get; set; }

        public bool NeedToVerification { get; set; }
        public bool IsNotSatisfy { get; set; }

        public DocumentViewModel DefaultDocument { get; set; }
    }
}
