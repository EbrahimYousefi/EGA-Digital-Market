using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Resource.Resource.Admin.Commudity.Tag;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class TagViewModel : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(TagResource))]
        [Required(ErrorMessageResourceType = typeof(TagResource), ErrorMessageResourceName = "EnglishTitleRequired")]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(TagResource))]
        [Required(ErrorMessageResourceType = typeof(TagResource), ErrorMessageResourceName = "ArabicTitleRequired")]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(TagResource))]
        [Required(ErrorMessageResourceType = typeof(TagResource), ErrorMessageResourceName = "KurdishTitleRequired")]
        public string KurdishTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(TagResource))]
        [Required]
        public string RussianTitle { get; set; }

        public int Code { get; set; }

        [Display(Name = "TagType", ResourceType = typeof(TagResource))]
        [Required]
        public TagType? TagType { get; set; }
        public IEnumerable<SelectListItem> TagTypeList { get; set; }

        [Display(Name = "PlatformIcon", ResourceType = typeof(TagResource))]
        [UIHint("SingleFileUpload")]
        public FileUploadViewModel PlatformIcon { get; set; }

    }
    public class TagViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(TagResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(TagResource))]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(TagResource))]
        public string KurdishTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(TagResource))]
        public string RussianTitle { get; set; }

        [Display(Name = "TagTypeList", ResourceType = typeof(TagResource))]
        public TagType TagType { get; set; }
        public string EditCommand { get { return "loadEditTagDialog(\""+Id+"\")"; } }
    }
}
