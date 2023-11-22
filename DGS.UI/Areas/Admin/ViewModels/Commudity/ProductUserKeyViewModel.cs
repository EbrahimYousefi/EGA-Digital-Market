using Agrin2.Helper.UIHelper.Attributes;
using DGS.Resource.Resource.Admin.Commudity.ProductUserKey;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductUserKeyViewModel : JGrid2BaseViewModel
    {
        [Display(Name = "Key", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public string Key { get; set; }

        [JGrid2Delete]
        [Display(Name = "Delete", ResourceType = typeof(ProductUserKeyResource))]
        [Agrin2GridWidth(Value = "50px")]
        public string Delete { get; set; }
    }

    public class AdminProductUserKeyViewModel : JGrid2BaseViewModel
    {
        [Display(Name = "Key", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public string Key { get; set; }
    }
}
