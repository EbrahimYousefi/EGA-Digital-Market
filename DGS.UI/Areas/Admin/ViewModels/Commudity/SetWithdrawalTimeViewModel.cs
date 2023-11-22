using DGS.Resource.Resource.Admin.Commudity.Product;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class SetWithdrawalTimeViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "EnglishTitle", ResourceType = typeof(ProductResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "WithdrawalTime", ResourceType = typeof(ProductResource))]
        [Range(0, int.MaxValue, ErrorMessageResourceType = typeof(ProductResource), ErrorMessageResourceName = "WithdrawalTimeRange")]
        [Required]
        public int? WithdrawalTime { get; set; }
    }
}
