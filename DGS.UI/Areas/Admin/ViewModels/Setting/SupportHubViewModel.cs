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
    public class SupportHubViewModel : BaseViewModel
    {
        public Guid ParentId { get; set; }

        [Required]
        [Display(Name = "EnglishTitle", ResourceType = typeof(CompanyResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(CompanyResource))]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(CompanyResource))]
        public string KurdishTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(CompanyResource))]
        public string RussianTitle { get; set; }

        [Display(Name = "EnglishDescription", ResourceType = typeof(CompanyResource))]
        public string EnglishDescription { get; set; }

        [Display(Name = "ArabicDescription", ResourceType = typeof(CompanyResource))]
        public string ArabicDescription { get; set; }

        [Display(Name = "KurdishDescription", ResourceType = typeof(CompanyResource))]
        public string KurdishDescription { get; set; }

        [Display(Name = "RussianDescription", ResourceType = typeof(CompanyResource))]
        public string RussianDescription { get; set; }

        [Display(Name = "SupportHubType", ResourceType = typeof(CompanyResource))]
        public SupportHubType? SupportHubType { get; set; }
        public IEnumerable<SelectListItem> SupportHubTypeList { get; set; }

        public int Code { get; set; }
    }

    public class SupportHubViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(CompanyResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(CompanyResource))]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(CompanyResource))]
        public string KurdishTitle { get; set; }

        public string EditCommand { get { return "loadEditSupportHubDialog(\"" + Id + "\")"; } }
    }
}
