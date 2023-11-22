using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class ContactsViewModel : BaseViewModel
    {
        [Display(Name = "Name", ResourceType = typeof(CompanyResource))]
        public string Name { get; set; }

        [Display(Name = "Email", ResourceType = typeof(CompanyResource))]
        public string Email { get; set; }

        [Display(Name = "Subject", ResourceType = typeof(CompanyResource))]
        public string Subject { get; set; }

        [Display(Name = "OrderNumber", ResourceType = typeof(CompanyResource))]
        public string OrderNumber { get; set; }

        [Display(Name = "Message", ResourceType = typeof(CompanyResource))]
        public string Message { get; set; }

        [Display(Name = "Attachment", ResourceType = typeof(CompanyResource))]
        public DocumentViewModel Attachment { get; set; }
        public int Code { get; set; }
    }

    public class ContactsViewModelList : BaseViewModel
    {
        [Display(Name = "ContactsUsCode", ResourceType = typeof(CompanyResource))]
        public int Code { get; set; }

        [Display(Name = "Name", ResourceType = typeof(CompanyResource))]
        public string Name { get; set; }

        [Display(Name = "Email", ResourceType = typeof(CompanyResource))]
        public string Email { get; set; }

        [Display(Name = "Subject", ResourceType = typeof(CompanyResource))]
        public string Subject { get; set; }

        [Display(Name = "OrderNumber", ResourceType = typeof(CompanyResource))]
        public string OrderNumber { get; set; }

        [Display(Name = "Detail", ResourceType = typeof(CompanyResource))]
        public string Detail { get { return "<a onclick='contactsDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>"; } }
    }
}
