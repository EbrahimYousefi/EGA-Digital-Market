using Agrin2.Entities;

namespace DGS.Core.DomainModels.Setting
{
    public class Company : BaseEntity
    {
        public string InstagramLink { get; set; }
        public string TelegramLink { get; set; }
        public string TwitterLink { get; set; }
        public string FacebookLink { get; set; }
        public string DiscordLink { get; set; }
        public string SteamLink { get; set; }
        public string YoutubeLink { get; set; }
        public string LinkedinLink { get; set; }
        public string CompanyPhone { get; set; }
        public string PrivacyCookies { get; set; }
        public string RefundPolicy { get; set; }
        public string News { get; set; }
        public string OurCommudity { get; set; }
        public string AboutUs { get; set; }
        public string TermsConditions { get; set; }
        public string PrivacyCookiesRussian { get; set; }
        public string RefundPolicyRussian { get; set; }
        public string NewsRussian { get; set; }
        public string OurCommudityRussian { get; set; }
        public string AboutUsRussian { get; set; }
        public string TermsConditionsRussian { get; set; }
        public string PrivacyCookiesArabic { get; set; }
        public string RefundPolicyArabic { get; set; }
        public string NewsArabic { get; set; }
        public string OurCommudityArabic { get; set; }
        public string AboutUsArabic { get; set; }
        public string TermsConditionsArabic { get; set; }
        public string PrivacyCookiesKurdish { get; set; }
        public string RefundPolicyKurdish { get; set; }
        public string NewsKurdish { get; set; }
        public string OurCommudityKurdish { get; set; }
        public string AboutUsKurdish { get; set; }
        public string TermsConditionsKurdish { get; set; }
        public bool IsShutdown { get; set; }
        public int PreOrderViewOrder { get; set; }
        public SectionDesign SectionDesign { get; set; }
    }
}

