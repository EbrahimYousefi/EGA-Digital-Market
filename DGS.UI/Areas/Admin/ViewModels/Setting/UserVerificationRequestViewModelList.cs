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
    public class UserVerificationRequestViewModelList : BaseViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "VerificationStatus", ResourceType = typeof(UserResource))]
        public VerificationStatus VerificationStatus { get; set; }

        [Display(Name = "RequestDetail", ResourceType = typeof(UserResource))]
        public string RequestDetail { get { return "<a onclick='userVerificationRequestDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye'></i></a>"; } }
    }
}
