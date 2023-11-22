using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Commudity.SellerProductUser;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class OutOfStockProductUserViewModelList : BaseViewModel
    {
        [Display(Name = "ProductContent", ResourceType = typeof(SellerProductUserResource))]
        public string ProductEnglishTitle { get; set; }

        [Display(Name = "SellerEmail", ResourceType = typeof(SellerProductUserResource))]
        public string UserEmail { get; set; }

        [Display(Name = "Price", ResourceType = typeof(SellerProductUserResource))]
        public float Price { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(SellerProductUserResource))]
        public Currency Currency { get; set; }

        [Display(Name = "Stock", ResourceType = typeof(SellerProductUserResource))]
        public int Stock { get; set; }
    }
}
