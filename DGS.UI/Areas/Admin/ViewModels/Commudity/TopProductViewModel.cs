using DGS.Resource.Resource.Admin.Commudity.Product;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class TopProductViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(ProductResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "SellerEmail", ResourceType = typeof(ProductResource))]
        public string Email { get; set; }

        [Display(Name = "SalesNumber", ResourceType = typeof(ProductResource))]
        public int NumberOfSales { get; set; }
    }
}
