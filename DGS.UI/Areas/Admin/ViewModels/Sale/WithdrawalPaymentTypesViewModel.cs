using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class WithdrawalPaymentTypesViewModel : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(OrderResource))]
        [Required]
        public string Title { get; set; }

        [Display(Name = "Description", ResourceType = typeof(OrderResource))]
        [Required]
        public string Description { get; set; }
    }

    public class WithdrawalPaymentTypesViewModelList : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(OrderResource))]
        public string Title { get; set; }

        [Display(Name = "Description", ResourceType = typeof(OrderResource))]
        public string Description { get; set; }

        public string EditCommand { get { return "loadEditWithdrawalPaymentTypeDialog(\"" + Id + "\")"; } }
    }
}
