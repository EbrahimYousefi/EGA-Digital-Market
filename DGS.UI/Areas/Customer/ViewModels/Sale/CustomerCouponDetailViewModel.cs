using DGS.Resource.Resource.Admin.Sale.Coupon;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Sale
{
    public class CustomerCouponDetailViewModel
    {
        public CustomerCouponDetailViewModel()
        {
            ItemList = new List<CustomerCouponItemViewModel>();
        }
        [Display(Name = "ToDate", ResourceType = typeof(CouponResource))]
        public DateTime? ToDate { get; set; }

        [Display(Name = "Rate", ResourceType = typeof(CouponResource))]
        public float Rate { get; set; }

        [Display(Name = "CouponCode", ResourceType = typeof(CouponResource))]
        public string CouponCode { get; set; }

        [Display(Name = "AmountOfUses", ResourceType = typeof(CouponResource))]
        public int AmountOfUses { get; set; }

        public List<CustomerCouponItemViewModel> ItemList { get; set; }
    }
}
