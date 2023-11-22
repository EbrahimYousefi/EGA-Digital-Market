using Agrin2.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DGS.Core.DomainModels.Setting
{
    public class SupportHub : BaseEntity
    {
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public string EnglishDescription { get; set; }
        public string ArabicDescription { get; set; }
        public string KurdishDescription { get; set; }
        public string RussianDescription { get; set; }
        public Guid ParentId { get; set; }
        public int Code { get; set; }
        public SupportHubType? SupportHubType { get; set; }

        public SupportHub supportHub { get; set; }
        public virtual ICollection<SupportHub> SupportHubs { get; set; }
    }

    public enum SupportHubType
    {
        [Display(Name = "General Assistance")]
        GeneralAssistance,
        [Display(Name = "Top 10 FAQs")]
        TopFAQs,
        [Display(Name = "Technical Help")]
        TechnicalHelp,
        [Display(Name = "Orders and Payments")]
        OrdersAndPayments,
        [Display(Name = "Product Questions")]
        ProductQuestions,
        [Display(Name = "Egadm Assistant")]
        EgadmAssistant,
    }
}
