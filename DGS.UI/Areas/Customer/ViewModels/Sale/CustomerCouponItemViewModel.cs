using DGS.Resource.Resource.Admin.Sale.Coupon;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Sale
{
    public class CustomerCouponItemViewModel
    {
        [Display(Name = "ProductTitle", ResourceType = typeof(CouponResource))]
        public string ProductTitle { get; set; }

        [Display(Name = "UserEmail", ResourceType = typeof(CouponResource))]
        public string UserEmail { get; set; }
    }
}
