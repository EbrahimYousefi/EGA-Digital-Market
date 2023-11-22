using DGS.Resource.Resource.Admin.Setting.Roles;
using DGS.UI.Attributes;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class RolesViewModel : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(RolesResource))]
        [Required(ErrorMessageResourceType = typeof(RolesResource), ErrorMessageResourceName = "TitleRequired")]
        public string Title { get; set; }
        public string CurrentTitle { get; set; }

        [Display(Name = "Code", ResourceType = typeof(RolesResource))]
        public int Code { get; set; }
    }

    public class RolesViewModelList : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(RolesResource))]
        public string Title { get; set; }

        [Display(Name = "Code", ResourceType = typeof(RolesResource))]
        public int Code { get; set; }
        public string EditCommand { get { return "loadEditRoleDialog(\"" + Id + "\")"; } }

    }
}
