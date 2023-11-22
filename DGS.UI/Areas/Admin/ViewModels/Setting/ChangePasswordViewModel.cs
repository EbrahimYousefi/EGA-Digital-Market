using DGS.Resource.Resource.Admin.Setting.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class ChangePasswordViewModel
    {
        public Guid UserId { get; set; }

        [Display(Name = "OldPassword", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "OldPasswordRequired")]
        public string OldPassword { get; set; }

        [Display(Name = "NewPassword", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "NewPasswordRequired")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$", ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "PasswordComplexity")]
        public string NewPassword { get; set; }

        [Display(Name = "ConfirmNewPassword", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "ConfirmNewPasswordRequired")]
        [Compare("NewPassword", ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "PasswordDoesNotMatch")]
        public string ConfirmNewPassword { get; set; }
    }
}
