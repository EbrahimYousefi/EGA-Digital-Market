using DGS.Resource.Resource.Admin.Commudity.ProductUserPriceDiscount;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductUserPriceDiscountViewModel
    {
        [Display(Name = "FromDate", ResourceType = typeof(ProductUserPriceDiscountResource))]
        public DateTime FromDate { get; set; }

        [Display(Name = "ToDate", ResourceType = typeof(ProductUserPriceDiscountResource))]
        public DateTime? ToDate { get; set; }

        [Display(Name = "Rate", ResourceType = typeof(ProductUserPriceDiscountResource))]
        public float Rate { get; set; }
    }
}
