using DGS.Resource.Resource.Admin.Blogs;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Blogs
{
    public class TagsViewModel : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(BlogResource))]
        [Required]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(BlogResource))]
        [Required]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(BlogResource))]
        [Required]
        public string KurdishTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(BlogResource))]
        [Required]
        public string RussianTitle { get; set; }
    }

    public class TagsViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(BlogResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(BlogResource))]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(BlogResource))]
        public string KurdishTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(BlogResource))]
        public string RussianTitle { get; set; }

        public string EditCommand { get { return "loadEditTagsDialog(\"" + Id + "\")"; } }
    }
}
