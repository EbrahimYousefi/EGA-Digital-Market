using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Infrastructure.Services.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class OrderViewModelList : BaseViewModel
    {
        [Display(Name = "OrderOrderNo", ResourceType = typeof(OrderResource))]
        public int OrderItemNo { get; set; }

        [Display(Name = "CreatedDate", ResourceType = typeof(OrderResource))]
        public DateTime OrderDate { get; set; }

        [Display(Name = "EnglishTitle", ResourceType = typeof(OrderResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "PaidAmount", ResourceType = typeof(OrderResource))]
        public float Price { get; set; }

        [Display(Name = "WebSiteProfit", ResourceType = typeof(OrderResource))]
        public string WebSiteProfit { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(OrderResource))]
        public Currency Currency { get; set; }

        [Display(Name = "Quantity", ResourceType = typeof(OrderResource))]
        public int Quantity { get; set; }

        [Display(Name = "Email", ResourceType = typeof(OrderResource))]
        public string Email { get; set; }

        [Display(Name = "SellerEmail", ResourceType = typeof(OrderResource))]
        public string SellerEmail { get; set; }

        [Display(Name = "PaymentStatus", ResourceType = typeof(OrderResource))]
        public OrderStatus OrderStatus { get; set; }

        [Display(Name = "PaymentType", ResourceType = typeof(OrderResource))]
        public PaymentType PaymentType { get; set; }

        [Display(Name = "RemainingPrice", ResourceType = typeof(OrderResource))]
        public float RemainingPrice { get; set; }

        [DoNotShow]
        public float AdditionalPrice { get; set; }

        [Display(Name = "AdditionalPriceValue", ResourceType = typeof(OrderResource))]
        public string AdditionalPriceValue
        {
            get
            {
                if (AdditionalPrice != 0)
                {
                    return (AdditionalPrice).ToString();
                }
                else
                {
                    return "N/A";
                }
            }
        }

        [DoNotShow]
        public float DiscountPriceValue { get; set; }

        [Display(Name = "DiscountPrice", ResourceType = typeof(OrderResource))]
        public string DiscountPrice
        {
            get
            {
                if (DiscountPriceValue != 0)
                {
                    return (DiscountPriceValue).ToString();
                }
                else
                {
                    return "N/A";
                }
            }
        }

        [DoNotShow]
        public bool HasCoupon { get; set; }

        [DoNotShow]
        public Currency CouponCurrency { get; set; }

        [DoNotShow]
        public bool IsNotSatisfy { get; set; }

        [DoNotShow]
        public bool CouponBySum { get; set; }

        [Display(Name = "CouponCode", ResourceType = typeof(OrderResource))]
        public string CouponCode { get; set; }

        [DoNotShow]
        public float CouponRateValue { get; set; }

        [Display(Name = "CouponRate", ResourceType = typeof(OrderResource))]
        public string CouponRate
        {
            get
            {
                if (HasCoupon && CouponBySum)
                {
                    return CouponRateValue.ToString() + " " + Currency.ToString();
                }
                else if (HasCoupon && !CouponBySum)
                {
                    return CouponRateValue.ToString() + "%";
                }
                else
                {
                    return "N/A";
                }
            }
        }

        [DoNotShow]
        public float OriginalPrice
        {
            get
            {
                return Price + RemainingPrice;
            }
        }

        [DoNotShow]
        public float BasePrice { get; set; }

        [DoNotShow]
        public float PaymentMethodCommission { get; set; }

        [Display(Name = "PaymentMethodCommission", ResourceType = typeof(OrderResource))]
        public string Commission
        {
            get
            {
                if (PaymentMethodCommission != 0)
                {
                    return PaymentMethodCommission.ToString() + "%";
                }
                else if (PaymentMethodCommission == 0)
                {
                    return "N/A";
                }
                else
                {
                    return "<i style='color:red' class='fa fa-lock'></i>";
                }
            }
        }

        [DoNotShow]
        public float CommissionAmountValue { get; set; }

        [Display(Name = "PaymentMethodCommissionAmount", ResourceType = typeof(OrderResource))]
        public string CommissionAmount
        {
            get
            {
                if (CommissionAmountValue != 0)
                {
                    return CommissionAmountValue.ToString() + " " + Currency.ToString();
                }
                else if (CommissionAmountValue == 0)
                {
                    return "N/A";
                }
                else
                {
                    return "<i style='color:red' class='fa fa-lock'></i>";
                }
            }
        }

        [DoNotShow]
        public UserType UserType { get; set; }

        [DoNotShow]
        public bool CanRefund { get; set; }

        [DoNotShow]
        public OrderWithdrawalStatus OrderWithdrawalStatus { get; set; }

        [DoNotShow]
        public int WithdrawalTime { get; set; }

        [Display(Name = "Refund", ResourceType = typeof(OrderResource))]
        public string Refund
        {
            get
            {
                if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && CanRefund == true)
                {
                    return "<a onclick='refundCustmerOrder(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-undo-alt' aria-hidden='true'></i></a>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && (UserType == UserType.Admin || UserType == UserType.SubAdmin))
                {
                    return "<a onclick='refundCustmerOrder(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-undo-alt' aria-hidden='true'></i></a>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && UserType == UserType.Seller && OrderWithdrawalStatus != OrderWithdrawalStatus.Accepted && (DateTime.Now - OrderDate).TotalDays < WithdrawalTime)
                {
                    return "<a onclick='refundCustmerOrder(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-undo-alt' aria-hidden='true'></i></a>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && UserType == UserType.Seller && (DateTime.Now - OrderDate).TotalDays >= WithdrawalTime)
                {
                    return "<i style='color:red' class='fa fa-lock'></i>";
                }
                else if (OrderStatus == OrderStatus.Refunded)
                {
                    return "<i style='color:green' class='fa fa-check-circle' aria-hidden='true'></i>";
                }
                else
                {
                    return "<i style='color:red' class='fa fa-ban' aria-hidden='true'></i>";
                }
            }
        }

        [DoNotShow]
        public int RemainingWithdrawalTime { get; set; }

        [Display(Name = "RemainingWithdrawalTime", ResourceType = typeof(OrderResource))]
        public string RemainingWithdrawalTimeValue { get; set; }

        [Display(Name = "Withdrawal", ResourceType = typeof(OrderResource))]
        public string Withdrawal
        {
            get
            {
                if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && !IsNotSatisfy && (UserType == UserType.Admin || UserType == UserType.SubAdmin) && (DateTime.Now - OrderDate).TotalDays < WithdrawalTime)
                {
                    return "<i style='color:red' class='fa fa-lock'></i>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && !IsNotSatisfy && (UserType == UserType.Admin || UserType == UserType.SubAdmin) && OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal && (DateTime.Now - OrderDate).TotalDays >= WithdrawalTime)
                {
                    return "<i style='#3699FF' class='fa fa-unlock-alt'></i>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && !IsNotSatisfy && (UserType == UserType.Admin || UserType == UserType.SubAdmin) && (OrderWithdrawalStatus == OrderWithdrawalStatus.WaitingForAllWithdrawal || OrderWithdrawalStatus == OrderWithdrawalStatus.WaitingForSpecificWithdrawal) && (DateTime.Now - OrderDate).TotalDays >= WithdrawalTime)
                {
                    return "<i style='#3699FF' class='fas fa-spinner fa-pulse' aria-hidden='true'></i>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && !IsNotSatisfy && (UserType == UserType.Admin || UserType == UserType.SubAdmin) && OrderWithdrawalStatus == OrderWithdrawalStatus.Accepted && (DateTime.Now - OrderDate).TotalDays >= WithdrawalTime)
                {
                    return "<i style='color:green' class='fa fa-check-circle' aria-hidden='true'></i>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && !IsNotSatisfy && UserType == UserType.Seller && (DateTime.Now - OrderDate).TotalDays < WithdrawalTime)
                {
                    return "<i style='color:red' class='fa fa-lock'></i>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && !IsNotSatisfy && UserType == UserType.Seller && OriginalPrice == 0)
                {
                    return "<i style='color:red' class='fa fa-lock'></i>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && !IsNotSatisfy && UserType == UserType.Seller && OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal && (DateTime.Now - OrderDate).TotalDays >= WithdrawalTime)
                {
                    return "<a onclick='withdrawalSingleOrder(\"" + Id + "\",\"" + OriginalPrice + "\",\"" + RemainingPrice + "\",\"" + BasePrice + "\",\"" + Currency + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-credit-card'></i></a>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && !IsNotSatisfy && UserType == UserType.Seller && (OrderWithdrawalStatus == OrderWithdrawalStatus.WaitingForAllWithdrawal || OrderWithdrawalStatus == OrderWithdrawalStatus.WaitingForSpecificWithdrawal))
                {
                    return "<i style='#3699FF' class='fas fa-spinner fa-pulse' aria-hidden='true'></i>";
                }
                else if ((OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson) && !IsNotSatisfy && UserType == UserType.Seller && OrderWithdrawalStatus == OrderWithdrawalStatus.Accepted)
                {
                    return "<i style='color:green' class='fa fa-check-circle' aria-hidden='true'></i>";
                }
                else if (OrderWithdrawalStatus == OrderWithdrawalStatus.Accepted)
                {
                    return "<i style='color:green' class='fa fa-check-circle' aria-hidden='true'></i>";
                }
                else
                {
                    return "<i style='color:red' class='fa fa-ban' aria-hidden='true'></i>";
                }
            }
        }

        [Display(Name = "SatisfyOrder", ResourceType = typeof(OrderResource))]
        public string SatisfyOrder
        {
            get
            {
                if (IsNotSatisfy && (UserType == UserType.Admin || UserType == UserType.SubAdmin) && (OrderStatus == OrderStatus.Paid || OrderStatus == OrderStatus.InPerson))
                {
                    return "<a class='btn btn-outline-danger font-weight-bold' onclick='adminSatisfyOrderItem(\"" + Id + "\")'>" + DGS.Resource.Resource.Admin.BaseResource.MarkSatisfy + "</a>";
                }
                else
                {
                    return "N/A";
                }
            }
        }

        [Display(Name = "TransactionInformation", ResourceType = typeof(OrderResource))]
        public string TransactionInformation
        {
            get
            {
                return "<a onclick='transactionInformationDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-info-circle' aria-hidden='true'></i></a>";
            }
        }
    }

    public class OrderLogsViewModelList : BaseViewModel
    {
        public Guid OrderItemId { get; set; }
        public string Logs { get; set; }
        public int OrderItemNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string EnglishTitle { get; set; }
        public float Price { get; set; }
        public string WebSiteProfit { get; set; }
        public Currency Currency { get; set; }
        public int Quantity { get; set; }
        public string Email { get; set; }
        public string SellerEmail { get; set; }
        public OrderStatus OrderStatus { get; set; }
        public PaymentType PaymentType { get; set; }
        public float RemainingPrice { get; set; }
        public float AdditionalPrice { get; set; }
        public float DiscountPriceValue { get; set; }
        public bool HasCoupon { get; set; }
        public Currency CouponCurrency { get; set; }
        public bool IsNotSatisfy { get; set; }
        public bool CouponBySum { get; set; }
        public string CouponCode { get; set; }
        public float CouponRateValue { get; set; }
        public float BasePrice { get; set; }
        public float PaymentMethodCommission { get; set; }
        public float CommissionAmountValue { get; set; }
        public OrderWithdrawalStatus OrderWithdrawalStatus { get; set; }
        public int WithdrawalTime { get; set; }
        public int RemainingWithdrawalTime { get; set; }
    }
}
