using DGS.Core.DomainModels.Blogs;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Blogs
{
    public class ShowNewestNewsViewModel : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public string Title { get; set; }

        [Display(Name = "Message", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public string Message { get; set; }

        [Display(Name = "CreatedDate", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public DateTime CreatedDate { get; set; }
    }
}
