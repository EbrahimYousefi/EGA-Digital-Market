using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Blogs;
using DGS.Resource.Resource.Admin.Blogs;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Blogs
{
    public class BlogViewModel : BaseViewModel
    {
        public BlogViewModel()
        {
            ProductIdList = new List<Guid>();
            TagsIdList = new List<Guid>();
        }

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

        [Display(Name = "EnglishShortDescription", ResourceType = typeof(BlogResource))]
        [StringLength(70, ErrorMessage = "The {0} value cannot exceed {1} characters. ")]
        [Required]
        public string EnglishShortDescription { get; set; }

        [Display(Name = "ArabicShortDescription", ResourceType = typeof(BlogResource))]
        [StringLength(70, ErrorMessage = "The {0} value cannot exceed {1} characters. ")]
        [Required]
        public string ArabicShortDescription { get; set; }

        [Display(Name = "KurdishShortDescription", ResourceType = typeof(BlogResource))]
        [StringLength(70, ErrorMessage = "The {0} value cannot exceed {1} characters. ")]
        [Required]
        public string KurdishShortDescription { get; set; }

        [Display(Name = "RussianShortDescription", ResourceType = typeof(BlogResource))]
        [StringLength(70, ErrorMessage = "The {0} value cannot exceed {1} characters. ")]
        [Required]
        public string RussianShortDescription { get; set; }

        [Display(Name = "EnglishDescription", ResourceType = typeof(BlogResource))]
        [Required]
        public string EnglishDescription { get; set; }

        [Display(Name = "ArabicDescription", ResourceType = typeof(BlogResource))]
        public string ArabicDescription { get; set; }

        [Display(Name = "KurdishDescription", ResourceType = typeof(BlogResource))]
        public string KurdishDescription { get; set; }

        [Display(Name = "RussianDescription", ResourceType = typeof(BlogResource))]
        public string RussianDescription { get; set; }

        [Display(Name = "BlogType", ResourceType = typeof(BlogResource))]
        [Required]
        public BlogType? BlogType { get; set; }
        public IEnumerable<SelectListItem> BlogTypeList { get; set; }

        [Display(Name = "RelatedProducts", ResourceType = typeof(BlogResource))]
        public List<Guid> ProductIdList { get; set; }
        public IEnumerable<SelectListItem> ProductList { get; set; }

        [Display(Name = "Tags", ResourceType = typeof(BlogResource))]
        public List<Guid> TagsIdList { get; set; }
        public IEnumerable<SelectListItem> TagsList { get; set; }

        [UIHint("MultiFileUpload")]
        [Display(Name = "Attachments", ResourceType = typeof(BlogResource))]
        public MultiFileUploadViewModel Attachments { get; set; }

        [UIHint("SingleFileUpload")]
        [Display(Name = "DefaultImage", ResourceType = typeof(BlogResource))]
        public FileUploadViewModel DefaultImage { get; set; }

        [Display(Name = "YoutubeLink", ResourceType = typeof(BlogResource))]
        public string YoutubeLink { get; set; }

        public int Code { get; set; }
        public Guid UserId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BlogViewModelList : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(BlogResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "BlogType", ResourceType = typeof(BlogResource))]
        public BlogType BlogType { get; set; }

        [Display(Name = "UserUserName", ResourceType = typeof(BlogResource))]
        public string UserUserName { get; set; }

        [Display(Name = "EnableStatus", ResourceType = typeof(BlogResource))]
        public string EnableStatus
        {
            get
            {
                if (IsDeleted == true)
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.Disable.ToUpper() + "</span>";
                }
                else
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.Enable.ToUpper() + "</span>";
                }
            }
        }

        public string EditCommand { get { return "loadEditBlogDialog(\"" + Id + "\")"; } }

        [DoNotShow]
        public bool IsDeleted { get; set; }
    }
}
