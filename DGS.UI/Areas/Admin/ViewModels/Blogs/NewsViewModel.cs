using DGS.Core.DomainModels.Blogs;
using DGS.Resource.Resource.Admin.Blogs;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Blogs
{
    public class NewsViewModel : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(BlogResource))]
        [Required]
        public string Title { get; set; }

        [Display(Name = "Message", ResourceType = typeof(BlogResource))]
        [Required]
        public string Message { get; set; }

        [Display(Name = "NewsUser", ResourceType = typeof(BlogResource))]
        [Required]
        public NewsUser? NewsUser { get; set; }
        public IEnumerable<SelectListItem> NewsUserList { get; set; }

        public Guid UserId { get; set; }
        public bool IsEdit { get; set; }
    }

    public class NewsViewModelList : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(BlogResource))]
        public string Title { get; set; }

        [Display(Name = "NewsUser", ResourceType = typeof(BlogResource))]
        public NewsUser NewsUser { get; set; }

        [Display(Name = "UserUserName", ResourceType = typeof(BlogResource))]
        public string UserUserName { get; set; }

        public string EditCommand { get { return "loadEditNewsDialog(\"" + Id + "\")"; } }
    }
}
