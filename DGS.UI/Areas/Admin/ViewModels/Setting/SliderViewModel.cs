using Agrin2.Helper.UIHelper.Attributes;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class SliderViewModel : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(CompanyResource))]
        [Required]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(CompanyResource))]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(CompanyResource))]
        public string KurdishTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(CompanyResource))]
        public string RussianTitle { get; set; }

        [Display(Name = "ProductEnglishTitle", ResourceType = typeof(CompanyResource))]
        public Guid? ProductId { get; set; }
        public IEnumerable<SelectListItem> ProductList { get; set; }

        [UIHint("MultiFileUpload")]
        [Display(Name = "WebViewImage", ResourceType = typeof(CompanyResource))]
        public MultiFileUploadViewModel WebViewImage { get; set; }

        [UIHint("SecondMultiFileUpload")]
        [Display(Name = "MobileViewImage", ResourceType = typeof(CompanyResource))]
        public MultiFileUploadViewModel MobileViewImage { get; set; }

        [Display(Name = "Link", ResourceType = typeof(CompanyResource))]
        public string Link { get; set; }

        public int Code { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsEdit { get; set; }
    }

    public class SliderViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(CompanyResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "ProductEnglishTitle", ResourceType = typeof(CompanyResource))]
        public string ProductEnglishTitle { get; set; }

        [Display(Name = "Link", ResourceType = typeof(CompanyResource))]
        public string Link { get; set; }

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

        public string EditCommand { get { return "loadEditSliderDialog(\"" + Id + "\")"; } }
    }
}
