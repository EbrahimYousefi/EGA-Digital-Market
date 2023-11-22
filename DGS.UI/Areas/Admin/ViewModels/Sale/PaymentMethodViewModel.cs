using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Sale.Payment;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class PaymentMethodViewModel : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(PaymentResource))]
        [Required(ErrorMessageResourceType = typeof(PaymentResource), ErrorMessageResourceName = "TitleRequired")]
        public string Title { get; set; }

        [Display(Name = "Commission", ResourceType = typeof(PaymentResource))]
        [Required(ErrorMessageResourceType = typeof(PaymentResource), ErrorMessageResourceName = "CommissionRequired")]
        [Range(0, float.MaxValue, ErrorMessageResourceType = typeof(PaymentResource), ErrorMessageResourceName = "CommissionRange")]
        public float Commission { get; set; }

        [Display(Name = "VerificationAmount", ResourceType = typeof(BaseResource))]
        [Range(0, float.MaxValue, ErrorMessageResourceType = typeof(PaymentResource), ErrorMessageResourceName = "VerificationAmountRange")]
        public float? VerificationAmount { get; set; }

        [Display(Name = "PaymentType", ResourceType = typeof(PaymentResource))]
        [Required]
        public PaymentType? PaymentType { get; set; }

        public IEnumerable<SelectListItem> PaymentTypeList { get; set; }

        public PaymentType CurrentPaymentType { get; set; }
        public bool IsDeleted { get; set; }
        public bool NeedVerificationAmount { get; set; }
    }

    public class PaymentMethodViewModelList : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(PaymentResource))]
        public string Title { get; set; }

        [Display(Name = "Commission", ResourceType = typeof(PaymentResource))]
        public float Commission { get; set; }

        [Display(Name = "PaymentType", ResourceType = typeof(PaymentResource))]
        public PaymentType PaymentType { get; set; }

        [DoNotShow]
        public bool IsDeleted { get; set; }

        [DoNotShow]
        public bool NeedVerificationAmount { get; set; }

        [Display(Name = "Enable", ResourceType = typeof(PaymentResource))]
        public string Enable
        {
            get
            {
                if (!IsDeleted)
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.Enable + "</span>";
                }
                else
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.Disable + "</span>";
                }
            }
        }

        [Display(Name = "Verification", ResourceType = typeof(BaseResource))]
        public string NeedToVerification
        {
            get
            {
                if (NeedVerificationAmount)
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.On.ToUpper() + "</span>";
                }
                else
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.Off.ToUpper() + "</span>";
                }
            }
        }

        [Display(Name = "VerificationAmount", ResourceType = typeof(BaseResource))]
        public float? VerificationAmount { get; set; }

        public string EditCommand { get { return "loadEditPaymentMethodDialog(\"" + Id + "\")"; } }
    }
}
