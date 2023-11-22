using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using DGS.Resource.Resource.EndUser;
using DGS.UI.Attributes;
using Microsoft.AspNetCore.Mvc;

namespace DGS.UI.ViewModels.Setting
{
    public class NewContactViewModel : BaseViewModel
    {
        [Required(ErrorMessageResourceType = typeof(BaseResource), ErrorMessageResourceName = "NameRequired")]
        [Display(Name = "Name", ResourceType = typeof(BaseResource))]
        public string Name { get; set; }

        [Required(ErrorMessageResourceType = typeof(BaseResource), ErrorMessageResourceName = "EmailRequired")]
        [Display(Name = "Email", ResourceType = typeof(BaseResource))]
        public string Email { get; set; }

        [Required(ErrorMessageResourceType = typeof(BaseResource), ErrorMessageResourceName = "SubjectRequired")]
        [Display(Name = "Subject", ResourceType = typeof(BaseResource))]
        public string Subject { get; set; }

        [Display(Name = "OrderNumber", ResourceType = typeof(BaseResource))]
        public string OrderNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(BaseResource), ErrorMessageResourceName = "MessageRequired")]
        [Display(Name = "Message", ResourceType = typeof(BaseResource))]
        public string Message { get; set; }

        [Display(Name = "Attachment", ResourceType = typeof(BaseResource))]
        [UIHint("SingleFileUpload")]
        public FileUploadViewModel Attachment { get; set; }

        [GoogleRecaptchaValidation()]
        [BindProperty(Name = "g-recaptcha-response")]
        public string GoogleRecaptchaResponse { get; set; }

        public int Code { get; set; }
        public Guid? UserId { get; set; }
    }
}
