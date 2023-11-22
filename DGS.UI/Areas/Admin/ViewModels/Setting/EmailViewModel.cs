using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class EmailViewModelList : BaseViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "UserType", ResourceType = typeof(UserResource))]
        public UserType UserType { get; set; }
    }
}
