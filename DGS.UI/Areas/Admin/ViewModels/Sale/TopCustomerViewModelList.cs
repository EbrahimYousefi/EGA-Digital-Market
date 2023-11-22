using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class TopCustomerViewModelList : BaseViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }

        [Display(Name = "Mobile", ResourceType = typeof(UserResource))]
        public string Mobile { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "PurchasesNumber", ResourceType = typeof(UserResource))]
        public int NumberOfPurchases { get; set; }
    }
}
