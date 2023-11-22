using DGS.Resource.Resource.Admin.Blogs;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Blogs
{
    public class CustomerNewsViewModel : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(BlogResource))]
        [Required]
        public string Title { get; set; }

        [Display(Name = "Message", ResourceType = typeof(BlogResource))]
        [Required]
        public string Message { get; set; }
    }

    public class CustomerNewsViewModelList : BaseViewModel
    {
        [Display(Name = "NewsCreatedDate", ResourceType = typeof(BlogResource))]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Title", ResourceType = typeof(BlogResource))]
        public string Title { get; set; }

        [Display(Name = "NewsUserUserName", ResourceType = typeof(BlogResource))]
        public string UserUserName { get; set; }

        [Display(Name = "Detail", ResourceType = typeof(BlogResource))]
        public string Detail { get { return "<a onclick='newsDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>"; } }

    }
}
