using DGS.UI.Attributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels
{
    public class GoogleRecaptchaBaseViewModel
    {
        [GoogleRecaptchaValidation()]
        [BindProperty(Name = "g-recaptcha-response")]
        public string GoogleRecaptchaResponse { get; set; }
    }
}
