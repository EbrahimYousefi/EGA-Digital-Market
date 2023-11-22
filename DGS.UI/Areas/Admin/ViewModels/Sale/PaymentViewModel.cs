using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.Resource.Resource.Admin.Sale.Payment;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class PaymentViewModelList : BaseViewModel
    {
        [Display(Name = "Date", ResourceType = typeof(PaymentResource))]
        public DateTime Date { get; set; }

        [Display(Name = "PaymentType", ResourceType = typeof(PaymentResource))]
        public PaymentType PaymentType { get; set; }

        [Display(Name = "Total", ResourceType = typeof(PaymentResource))]
        public float Total { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(PaymentResource))]
        public Currency Currency { get; set; }

        [Display(Name = "CustomerInformation", ResourceType = typeof(PaymentResource))]
        public string OrderUserEmail { get; set; }

        [Display(Name = "PaymentStatus", ResourceType = typeof(PaymentResource))]
        public PaymentStatus PaymentStatus { get; set; }

        [Display(Name = "SuccessOrder", ResourceType = typeof(OrderResource))]
        public string SuccessOrder
        {
            get
            {
                if ((PaymentStatus == PaymentStatus.Waiting || PaymentStatus == PaymentStatus.Failed))
                {
                    return "<a style='color:white;cursor:pointer' class='badge badge-success font-weight-bold' onclick='changePaymentToPaid(\"" + Id + "\")'>" + DGS.Resource.Resource.Admin.BaseResource.MarkPaid + "</a>";
                }
                else
                {
                    return "<i style='color:red' class='fa fa-lock'></i>";
                }
            }
        }

        [Display(Name = "CustomerInformation", ResourceType = typeof(PaymentResource))]
        public string CustomerInformation { get { return "<a onclick='customerInformation(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-user'></i></a>"; } }
    }
}
