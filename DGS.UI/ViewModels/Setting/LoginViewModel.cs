using DGS.Resource.Resource.EndUser.LoginPage;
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
    public class LoginViewModel
    {
        [Required(ErrorMessageResourceType = typeof(LoginPageResource), ErrorMessageResourceName = "EmailRequired")]
        [Display(Name = "Email", ResourceType = typeof(LoginPageResource))]
        [EmailAddress(ErrorMessageResourceType = typeof(RegisterPageResource), ErrorMessageResourceName = "InvaildEmail")]
        public string Email { get; set; }

        public string ReturnUri { get; set; }

        [GoogleRecaptchaValidation()]
        [BindProperty(Name = "g-recaptcha-response")]
        public string GoogleRecaptchaResponse { get; set; }
    }

    public class AdminLoginViewModel
    {
        [Required(ErrorMessageResourceType = typeof(LoginPageResource), ErrorMessageResourceName = "EmailRequired")]
        [Display(Name = "Email", ResourceType = typeof(LoginPageResource))]
        public string Email { get; set; }

        [Required(ErrorMessageResourceType = typeof(LoginPageResource), ErrorMessageResourceName = "PasswordRequired")]
        [Display(Name = "Password", ResourceType = typeof(LoginPageResource))]
        public string Password { get; set; }
        public string ReturnUri { get; set; }

        [GoogleRecaptchaValidation()]
        [BindProperty(Name = "g-recaptcha-response")]
        public string GoogleRecaptchaResponse { get; set; }
    }
}
