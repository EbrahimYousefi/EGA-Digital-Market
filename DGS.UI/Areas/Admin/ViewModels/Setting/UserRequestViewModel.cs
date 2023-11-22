using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class UserRequestViewModelList : BaseViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }

        [Display(Name = "Mobile", ResourceType = typeof(UserResource))]
        public string Mobile { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "RequestBecomeSellerType", ResourceType = typeof(UserResource))]
        public string RequestBecomeSellerType { get; set; }

        [Display(Name = "RequestBecomeSellerStatus", ResourceType = typeof(UserResource))]
        public RequestBecomeSellerStatus RequestBecomeSellerStatus { get; set; }

        [Display(Name = "RequestDetail", ResourceType = typeof(UserResource))]
        public string RequestDetail { get { return "<a onclick='userRequestToSellerDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye'></i></a>"; } }
    }
}
