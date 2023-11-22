using DGS.Core.DomainModels.Commudity;
using DGS.Resource.Resource.Admin.Commudity.Product;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class AdminProductFilterViewModel
    {
        [Display(Name = "Status", ResourceType = typeof(ProductResource))]
        public Status? Status { get; set; }
        public IEnumerable<SelectListItem> StatusList { get; set; }

        [Display(Name = "EnglishTitle", ResourceType = typeof(ProductResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(ProductResource))]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(ProductResource))]
        public string KurdishTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(ProductResource))]
        public string RussianTitle { get; set; }

        [Display(Name = "FromCreateDate", ResourceType = typeof(ProductResource))]
        public DateTime? FromCreateDate { get; set; }

        [Display(Name = "ToCreateDate", ResourceType = typeof(ProductResource))]
        public DateTime? ToCreateDate { get; set; }

        [Display(Name = "CategoryId", ResourceType = typeof(ProductResource))]
        public Guid? CategoryId { get; set; }
        public IEnumerable<SelectListItem> CategoryList { get; set; }

        [Display(Name = "ProductType", ResourceType = typeof(ProductResource))]
        public ProductType? ProductType { get; set; }
        public IEnumerable<SelectListItem> ProductTypeList { get; set; }

        [Display(Name = "Platforms", ResourceType = typeof(ProductResource))]
        public Guid? PlatformId { get; set; }
        public IEnumerable<SelectListItem> PlatformList { get; set; }

        [Display(Name = "Languages", ResourceType = typeof(ProductResource))]
        public Guid? LanguageId { get; set; }
        public IEnumerable<SelectListItem> LanguageList { get; set; }

        [Display(Name = "AvailableOn", ResourceType = typeof(ProductResource))]
        public Guid? AvailableOnId { get; set; }
        public IEnumerable<SelectListItem> AvailableOnList { get; set; }

        [Display(Name = "Developer", ResourceType = typeof(ProductResource))]
        public string Developer { get; set; }
    }
}
