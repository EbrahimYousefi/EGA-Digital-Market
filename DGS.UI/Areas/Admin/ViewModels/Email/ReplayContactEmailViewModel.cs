using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class ReplayContactEmailViewModel : BaseViewModel
    {
        public string Name { get; set; }
        public string EmailTo { get; set; }

        [Display(Name = "EmailBody", ResourceType = typeof(CompanyResource))]
        [Required]
        public string EmailBody { get; set; }
    }
}
