using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Setting
{
    public class UserContactViewModel : BaseViewModel
    {
        [Display(Name = "InstagramLink", ResourceType = typeof(CompanyResource))]
        public string InstagramLink { get; set; }

        [Display(Name = "TelegramLink", ResourceType = typeof(CompanyResource))]
        public string TelegramLink { get; set; }

        [Display(Name = "TwitterLink", ResourceType = typeof(CompanyResource))]
        public string TwitterLink { get; set; }

        [Display(Name = "FacebookLink", ResourceType = typeof(CompanyResource))]
        public string FacebookLink { get; set; }

        [Display(Name = "CompanyPhone", ResourceType = typeof(CompanyResource))]
        [Required]
        public string CompanyPhone { get; set; }

        [Display(Name = "CompanyName", ResourceType = typeof(CompanyResource))]
        [Required]
        public string CompanyName { get; set; }
        public Guid UserId { get; set; }

        [Display(Name = "ProfileImage", ResourceType = typeof(CompanyResource))]
        [UIHint("SingleFileUpload")]
        public FileUploadViewModel ProfileImage { get; set; }
    }
}
