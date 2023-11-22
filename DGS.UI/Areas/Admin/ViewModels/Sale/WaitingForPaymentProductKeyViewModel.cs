using Agrin2.Helper.UIHelper.Attributes;
using DGS.Resource.Resource.Admin.Commudity.SellerProductUser;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class WaitingForPaymentProductKeyViewModel : JGrid2BaseViewModel
    {
        [Display(Name = "Key", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public string Key { get; set; }

        [Display(Name = "CustomerEmail", ResourceType = typeof(SellerProductUserResource))]
        public string Email { get; set; }

        [Display(Name = "KeyExpireTime", ResourceType = typeof(SellerProductUserResource))]
        public float Time { get; set; }

        [DoNotShow]
        public DateTime CreatedDate { get; set; }
    }

    public class WaitingForPaymentOthetProductViewModel : JGrid2BaseViewModel
    {
        [Display(Name = "CustomerEmail", ResourceType = typeof(SellerProductUserResource))]
        public string Email { get; set; }

        [Display(Name = "Quantity", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public int Quantity { get; set; }

        [Display(Name = "KeyExpireTime", ResourceType = typeof(SellerProductUserResource))]
        public float Time { get; set; }

        [DoNotShow]
        public DateTime CreatedDate { get; set; }
    }
}
