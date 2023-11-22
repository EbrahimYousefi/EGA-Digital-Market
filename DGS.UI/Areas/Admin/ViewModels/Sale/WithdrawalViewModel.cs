using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class WithdrawalViewModel : BaseViewModel
    {
        [Display(Name = "ApplyTo", ResourceType = typeof(OrderResource))]
        [Required]
        public ApplyTo? ApplyTo { get; set; }
        public IEnumerable<SelectListItem> ApplyToList { get; set; }

        [Display(Name = "CategoryId", ResourceType = typeof(OrderResource))]
        public Guid? CategoryId { get; set; }
        public IEnumerable<SelectListItem> CategoryList { get; set; }

        [Display(Name = "ProductId", ResourceType = typeof(OrderResource))]
        public Guid? ProductId { get; set; }
        public IEnumerable<SelectListItem> ProductList { get; set; }

        [Display(Name = "WithdrawalTime", ResourceType = typeof(OrderResource))]
        public int WithdrawalTime { get; set; }
    }

    public class WithdrawalViewModelList : BaseViewModel
    {
        [Display(Name = "ProductEnglishName", ResourceType = typeof(OrderResource))]
        public string ProductEnglishTitle { get; set; }

        [Display(Name = "CategoryEnglishName", ResourceType = typeof(OrderResource))]
        public string CategoryEnglishTitle { get; set; }
        [Display(Name = "WithdrawalTime", ResourceType = typeof(OrderResource))]
        public float WithdrawalTime { get; set; }
        public string EditCommand { get { return "loadEditWithdrawalDialog(\"" + Id + "\")"; } }
    }
}
