using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Setting.User;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class UserFilterViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }

        [Display(Name = "EnglishName", ResourceType = typeof(UserResource))]
        public string EnglishName { get; set; }

        [Display(Name = "KurdishName", ResourceType = typeof(UserResource))]
        public string KurdishName { get; set; }

        [Display(Name = "ArabicName", ResourceType = typeof(UserResource))]
        public string ArabicName { get; set; }

        [Display(Name = "Mobile", ResourceType = typeof(UserResource))]
        public string Mobile { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "UserType", ResourceType = typeof(UserResource))]
        public UserType? UserType { get; set; }
        public IEnumerable<SelectListItem> UserTypeList { get; set; }

        [Display(Name = "UserRoles", ResourceType = typeof(UserResource))]
        public Guid? UserRoleId { get; set; }
        public IEnumerable<SelectListItem> RoleList { get; set; }
    }
}
