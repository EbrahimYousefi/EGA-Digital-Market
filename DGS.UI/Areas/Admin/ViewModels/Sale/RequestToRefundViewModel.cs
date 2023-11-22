using Agrin2.Helper.UIHelper.Attributes;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class RequestToRefundViewModelList : BaseViewModel
    {
        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }
        [Display(Name = "VerifyAccount", ResourceType = typeof(UserResource))]
        public string VerifyAccount
        {
            get
            {
                if (!IsVerified)
                {
                    return "<span class='badge badge-danger'>'" + DGS.Resource.Resource.Admin.BaseResource.NotVerified.ToUpper() + "'</span>";
                }
                else
                {
                    return "<span class='badge badge-success'>'" + DGS.Resource.Resource.Admin.BaseResource.Verified.ToUpper() + "'</span>";
                }
            }
        }

        [Display(Name = "Detail", ResourceType = typeof(UserResource))]
        public string Detail { get { return "<a onclick='requestToRefundDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>"; } }

        [DoNotShow]
        public bool IsVerified { get; set; }
    }
}
