using DGS.Resource.Resource.Admin.Sale.Coupon;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Sale
{
    public class CustomerCouponViewModel
    {
    }
    public class CustomerCouponViewModelList : BaseViewModel
    {
        [Display(Name = "FromDate", ResourceType = typeof(CouponResource))]
        public DateTime FromDate { get; set; }

        [Display(Name = "ToDate", ResourceType = typeof(CouponResource))]
        public DateTime? ToDate { get; set; }

        [Display(Name = "Rate", ResourceType = typeof(CouponResource))]
        public float Rate { get; set; }

        [Display(Name = "CouponName", ResourceType = typeof(CouponResource))]
        public string CouponName { get; set; }

        [Display(Name = "CouponCode", ResourceType = typeof(CouponResource))]
        public string CouponCode { get; set; }

        [Display(Name = "AmountOfUses", ResourceType = typeof(CouponResource))]
        public int AmountOfUses { get; set; }

        [Display(Name = "CouponStatus", ResourceType = typeof(CouponResource))]
        public CouponStatus CouponStatus { get; set; }

        [Display(Name = "Detail", ResourceType = typeof(CouponResource))]
        public string Detail { get { return "<a onclick='customerCouponDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>"; } }
    }
}
