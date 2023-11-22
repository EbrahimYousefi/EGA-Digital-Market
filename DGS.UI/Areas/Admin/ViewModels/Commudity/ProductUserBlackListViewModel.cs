using DGS.Resource.Resource.Admin.Commudity.SellerProductUser;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductUserBlackListViewModelList : BaseViewModel
    {
        [Display(Name = "BlockDate", ResourceType = typeof(SellerProductUserResource))]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "UserEmail", ResourceType = typeof(SellerProductUserResource))]
        public string UserEmail { get; set; }
    }
}
