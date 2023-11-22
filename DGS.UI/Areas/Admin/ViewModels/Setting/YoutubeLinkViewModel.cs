using Agrin2.Helper.UIHelper.Attributes;
using DGS.Resource.Resource.Admin.Blogs;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class YoutubeLinkViewModel : JGrid2BaseViewModel
    {
        [Display(Name = "Link", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public string Link { get; set; }

        [JGrid2Delete]
        [Display(Name = "Delete", ResourceType = typeof(BlogResource))]
        [Agrin2GridWidth(Value = "50px")]
        public string Delete { get; set; }
    }
}
