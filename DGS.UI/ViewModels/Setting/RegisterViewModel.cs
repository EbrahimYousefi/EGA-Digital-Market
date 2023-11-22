using DGS.Resource.Resource.Admin.Setting.User;
using DGS.Resource.Resource.EndUser.RegisterPage;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Attributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class RegisterViewModel : BaseViewModel
    {
        [Required(ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "UserNameRequired")]
        [Display(Name = "UserName", ResourceType = typeof(RegisterPageResource))]
        [RegularExpression(@"^(?=.{4,20}$)(?![_.])(?!.*[_.]{2})[a-zA-Z0-9._]+(?<![_.])$", ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "InvalidUserName")]
        public string UserName { get; set; }

        [Required(ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "PasswordRequired")]
        [Display(Name = "Password", ResourceType = typeof(RegisterPageResource))]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$", ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "PasswordComplexity")]
        public string Password { get; set; }

        [Required(ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "EmailRequired")]
        [Display(Name = "Email", ResourceType = typeof(RegisterPageResource))]
        [EmailAddress(ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "InvaildEmail")]
        public string Email { get; set; }

        [GoogleRecaptchaValidation()]
        [BindProperty(Name = "g-recaptcha-response")]
        public string GoogleRecaptchaResponse { get; set; }

        public int Code { get; set; }
    }
}
