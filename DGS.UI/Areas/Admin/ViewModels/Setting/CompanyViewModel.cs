using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class CompanyViewModel : BaseViewModel
    {
        [Display(Name = "InstagramLink", ResourceType = typeof(CompanyResource))]
        public string InstagramLink { get; set; }

        [Display(Name = "TelegramLink", ResourceType = typeof(CompanyResource))]
        public string TelegramLink { get; set; }

        [Display(Name = "TwitterLink", ResourceType = typeof(CompanyResource))]
        public string TwitterLink { get; set; }

        [Display(Name = "FacebookLink", ResourceType = typeof(CompanyResource))]
        public string FacebookLink { get; set; }

        [Display(Name = "DiscordLink", ResourceType = typeof(CompanyResource))]
        public string DiscordLink { get; set; }

        [Display(Name = "SteamLink", ResourceType = typeof(CompanyResource))]
        public string SteamLink { get; set; }

        [Display(Name = "YoutubeLink", ResourceType = typeof(CompanyResource))]
        public string YoutubeLink { get; set; }

        [Display(Name = "LinkedinLink", ResourceType = typeof(CompanyResource))]
        public string LinkedinLink { get; set; }

        [Display(Name = "CompanyPhone", ResourceType = typeof(CompanyResource))]
        public string CompanyPhone { get; set; }

        public bool IsShutdown { get; set; }
        public UserType UserType { get; set; }

        [Display(Name = "SiteLogo", ResourceType = typeof(CompanyResource))]
        [UIHint("SingleFileUpload")]
        public FileUploadViewModel SiteLogo { get; set; }
    }
}
