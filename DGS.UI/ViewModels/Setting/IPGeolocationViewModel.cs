using DGS.Resource.Resource.Admin.Setting.Company;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class IPGeolocationViewModel
    {
        [Display(Name = "ip", ResourceType = typeof(CompanyResource))]
        public string ip { get; set; }

        [Display(Name = "continent_name", ResourceType = typeof(CompanyResource))]
        public string continent_name { get; set; }

        [Display(Name = "country_name", ResourceType = typeof(CompanyResource))]
        public string country_name { get; set; }

        [Display(Name = "country_capital", ResourceType = typeof(CompanyResource))]
        public string country_capital { get; set; }

        [Display(Name = "state_prov", ResourceType = typeof(CompanyResource))]
        public string state_prov { get; set; }

        [Display(Name = "district", ResourceType = typeof(CompanyResource))]
        public string district { get; set; }

        [Display(Name = "city", ResourceType = typeof(CompanyResource))]
        public string city { get; set; }

        [Display(Name = "zipcode", ResourceType = typeof(CompanyResource))]
        public string zipcode { get; set; }

        [Display(Name = "asn", ResourceType = typeof(CompanyResource))]
        public string asn { get; set; }

        [Display(Name = "isp", ResourceType = typeof(CompanyResource))]
        public string isp { get; set; }

        [Display(Name = "languages", ResourceType = typeof(CompanyResource))]
        public string languages { get; set; }

    }
}
