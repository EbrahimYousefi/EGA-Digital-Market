using Agrin2.Helper.UIHelper.Attributes;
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
    public class HomeSectionViewModel : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(CompanyResource))]
        [Required]
        public string Title { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(CompanyResource))]
        [Required]
        public string KurdishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(CompanyResource))]
        [Required]
        public string ArabicTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(CompanyResource))]
        [Required]
        public string RussianTitle { get; set; }

        [Display(Name = "ViewOrder", ResourceType = typeof(CompanyResource))]
        [Required]
        public int? ViewOrder { get; set; }
        public IEnumerable<SelectListItem> ViewOrderList { get; set; }

        [Display(Name = "SectionDesign", ResourceType = typeof(CompanyResource))]
        [Required]
        public SectionDesign? SectionDesign { get; set; }
        public IEnumerable<SelectListItem> SectionDesignList { get; set; }

        [Display(Name = "Categories", ResourceType = typeof(CompanyResource))]
        public IEnumerable<SelectListItem> CategoryLevelOneList { get; set; }

        public IEnumerable<SelectListItem> CategoryLevelTwoList { get; set; }
        public IEnumerable<SelectListItem> CategoryLevelThreeList { get; set; }

        [Required]
        public List<Guid> CategoryIdLevelOneList { get; set; }

        [Required]
        public List<Guid> CategoryIdLevelTwoList { get; set; }

        public List<Guid> CategoryIdLevelThresList { get; set; }

        public bool IsDeleted { get; set; }
        public bool IsEdit { get; set; }
    }

    public class HomeSectionViewModelList : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(CompanyResource))]
        public string Title { get; set; }

        [Display(Name = "ViewOrder", ResourceType = typeof(CompanyResource))]
        public int ViewOrder { get; set; }

        [Display(Name = "SectionDesign", ResourceType = typeof(CompanyResource))]
        public SectionDesign SectionDesign { get; set; }

        [DoNotShow]
        public bool IsDeleted { get; set; }

        [Display(Name = "Show", ResourceType = typeof(CompanyResource))]
        public string Enable
        {
            get
            {
                if (!IsDeleted)
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.Show.ToUpper() + "</span>";
                }
                else
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.Hide.ToUpper() + "</span>";
                }
            }
        }

        public string EditCommand { get { return "loadEditHomeSectionDialog(\"" + Id + "\")"; } }
    }
}
