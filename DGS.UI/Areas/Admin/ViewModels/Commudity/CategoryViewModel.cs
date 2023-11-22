using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{

    public class CategoryViewModel : BaseViewModel
    {
        public Guid ParentId { get; set; }

        [Display(Name = "EnglishTitle", ResourceType = typeof(CategoryResource))]
        [Required(ErrorMessageResourceType = typeof(CategoryResource), ErrorMessageResourceName = "EnglishTitleRequired")]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(CategoryResource))]
        [Required(ErrorMessageResourceType = typeof(CategoryResource), ErrorMessageResourceName = "ArabicTitleRequired")]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(CategoryResource))]
        [Required(ErrorMessageResourceType = typeof(CategoryResource), ErrorMessageResourceName = "KurdishTitleRequired")]
        public string KurdishTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(CategoryResource))]
        [Required]
        public string RussianTitle { get; set; }

        public int Code { get; set; }
    }
    public class CategoryViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(CategoryResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(CategoryResource))]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(CategoryResource))]
        public string KurdishTitle { get; set; }
        public string EditCommand { get { return "loadEditCategoryDialog(\"" + Id + "\")"; } }
    }

}
