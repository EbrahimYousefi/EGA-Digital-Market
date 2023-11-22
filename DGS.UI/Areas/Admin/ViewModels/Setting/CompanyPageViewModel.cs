using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class CompanyPageViewModel : BaseViewModel
    {
        [Display(Name = "PrivacyCookies", ResourceType = typeof(CompanyResource))]
        public string PrivacyCookies { get; set; }

        [Display(Name = "RefundPolicy", ResourceType = typeof(CompanyResource))]
        public string RefundPolicy { get; set; }

        [Display(Name = "News", ResourceType = typeof(CompanyResource))]
        public string News { get; set; }

        [Display(Name = "OurCommudity", ResourceType = typeof(CompanyResource))]
        public string OurCommudity { get; set; }

        [Display(Name = "AboutUs", ResourceType = typeof(CompanyResource))]
        public string AboutUs { get; set; }

        [Display(Name = "TermsConditions", ResourceType = typeof(CompanyResource))]
        public string TermsConditions { get; set; }

        [Display(Name = "PrivacyCookiesRussian", ResourceType = typeof(CompanyResource))]
        public string PrivacyCookiesRussian { get; set; }

        [Display(Name = "RefundPolicyRussian", ResourceType = typeof(CompanyResource))]
        public string RefundPolicyRussian { get; set; }

        [Display(Name = "NewsRussian", ResourceType = typeof(CompanyResource))]
        public string NewsRussian { get; set; }

        [Display(Name = "OurCommudityRussian", ResourceType = typeof(CompanyResource))]
        public string OurCommudityRussian { get; set; }

        [Display(Name = "AboutUsRussian", ResourceType = typeof(CompanyResource))]
        public string AboutUsRussian { get; set; }

        [Display(Name = "TermsConditionsRussian", ResourceType = typeof(CompanyResource))]
        public string TermsConditionsRussian { get; set; }

        [Display(Name = "PrivacyCookiesArabic", ResourceType = typeof(CompanyResource))]
        public string PrivacyCookiesArabic { get; set; }

        [Display(Name = "RefundPolicyArabic", ResourceType = typeof(CompanyResource))]
        public string RefundPolicyArabic { get; set; }

        [Display(Name = "NewsArabic", ResourceType = typeof(CompanyResource))]
        public string NewsArabic { get; set; }

        [Display(Name = "OurCommudityArabic", ResourceType = typeof(CompanyResource))]
        public string OurCommudityArabic { get; set; }

        [Display(Name = "AboutUsArabic", ResourceType = typeof(CompanyResource))]
        public string AboutUsArabic { get; set; }

        [Display(Name = "TermsConditionsArabic", ResourceType = typeof(CompanyResource))]
        public string TermsConditionsArabic { get; set; }

        [Display(Name = "PrivacyCookiesKurdish", ResourceType = typeof(CompanyResource))]
        public string PrivacyCookiesKurdish { get; set; }

        [Display(Name = "RefundPolicyKurdish", ResourceType = typeof(CompanyResource))]
        public string RefundPolicyKurdish { get; set; }

        [Display(Name = "NewsKurdish", ResourceType = typeof(CompanyResource))]
        public string NewsKurdish { get; set; }

        [Display(Name = "OurCommudityKurdish", ResourceType = typeof(CompanyResource))]
        public string OurCommudityKurdish { get; set; }

        [Display(Name = "AboutUsKurdish", ResourceType = typeof(CompanyResource))]
        public string AboutUsKurdish { get; set; }

        [Display(Name = "TermsConditionsKurdish", ResourceType = typeof(CompanyResource))]
        public string TermsConditionsKurdish { get; set; }
    }
}
