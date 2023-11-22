using Agrin2.Helper.UIHelper.Attributes;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class BlockHistoryViewModelList : BaseViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserUserName { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string UserEmail { get; set; }

        [Display(Name = "BockReason", ResourceType = typeof(UserResource))]
        public string BockReason { get; set; }

        [DoNotShow]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "BlockDate", ResourceType = typeof(UserResource))]
        public string BlockDate { get; set; }
    }
}
