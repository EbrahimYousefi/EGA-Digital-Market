using DGS.Resource.Resource.EndUser.RegisterPage;
using DGS.UI.Attributes;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class ResetPasswordViewModel
    {
        public Guid UserId { get; set; }
        [Required(ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "PasswordRequired")]
        [Display(Name = "NewPassword", ResourceType = typeof(RegisterPageResource))]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$", ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "PasswordComplexity")]
        public string NewPassword { get; set; }

        [Required(ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "ConfirmPasswordRequired")]
        [Display(Name = "ConfirmNewPassword", ResourceType = typeof(RegisterPageResource))]
        [Compare("NewPassword", ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "DoesNotMatchPassword")]
        public string ConfirmNewPassword { get; set; }

        public bool IsValid { get; set; }

        [GoogleRecaptchaValidation()]
        [BindProperty(Name = "g-recaptcha-response")]
        public string GoogleRecaptchaResponse { get; set; }
    }
}
