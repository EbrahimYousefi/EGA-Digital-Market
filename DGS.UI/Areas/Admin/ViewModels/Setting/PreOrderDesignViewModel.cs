using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class PreOrderDesignViewModel : BaseViewModel
    {
        [Display(Name = "ViewOrder", ResourceType = typeof(CompanyResource))]
        [Required]
        public int? PreOrderViewOrder { get; set; }

        public IEnumerable<SelectListItem> ViewOrderList { get; set; }

        [Display(Name = "SectionDesign", ResourceType = typeof(CompanyResource))]
        [Required]
        public SectionDesign? SectionDesign { get; set; }

        public IEnumerable<SelectListItem> SectionDesignList { get; set; }
    }
}
