using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class ReplyContactViewModel : BaseViewModel
    {
        [Display(Name = "ContactsUsCode", ResourceType = typeof(CompanyResource))]
        public int ContactsUsCode { get; set; }

        [Display(Name = "ContactsUsEmail", ResourceType = typeof(CompanyResource))]
        public string ContactsUsEmail { get; set; }

        [Display(Name = "ReplyDate", ResourceType = typeof(CompanyResource))]
        public DateTime ReplyDate { get; set; }

        [Display(Name = "MessageReply", ResourceType = typeof(CompanyResource))]
        public string Message { get; set; }
    }

    public class ReplyContactViewModelList : BaseViewModel
    {
        [Display(Name = "ContactsUsEmail", ResourceType = typeof(CompanyResource))]
        public string ContactsUsEmail { get; set; }

        [Display(Name = "ReplyDate", ResourceType = typeof(CompanyResource))]
        public DateTime ReplyDate { get; set; }

        [Display(Name = "Detail", ResourceType = typeof(CompanyResource))]
        public string Detail { get { return "<a onclick='replayContactsDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>"; } }
    }
}
