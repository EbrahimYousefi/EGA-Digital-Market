using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Setting
{
    public class VerifyAccountViewModel
    {
        public Guid UserId { get; set; }
        public int Code { get; set; }

        [UIHint("FirstSingelFileUpload")]
        [Display(Name = "PassportAttachments", ResourceType = typeof(UserResource))]
        public FileUploadViewModel PassportAttachments { get; set; }

        [UIHint("SecondSingleFileUpload")]
        [Display(Name = "PhotoAttachments", ResourceType = typeof(UserResource))]
        public FileUploadViewModel SelfiePhotoAttachments { get; set; }
    }
}