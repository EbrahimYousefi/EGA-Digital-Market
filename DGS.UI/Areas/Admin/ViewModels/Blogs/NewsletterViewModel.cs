using DGS.Resource.Resource.Admin.Blogs;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Blogs
{
    public class NewsletterViewModel
    {
        public NewsletterViewModel()
        {
            EmailsList = new List<string>();
        }

        [Display(Name = "EmailTitles", ResourceType = typeof(BlogResource))]
        [Required]
        public string EmailTitle { get; set; }

        [Display(Name = "EmailBody", ResourceType = typeof(BlogResource))]
        [Required]
        public string EmailBody { get; set; }

        [Display(Name = "CustomerEmails", ResourceType = typeof(BlogResource))]
        public IEnumerable<SelectListItem> CustomerEmailList { get; set; }

        [Display(Name = "SellerEmails", ResourceType = typeof(BlogResource))]
        public IEnumerable<SelectListItem> SellerEmailList { get; set; }


        [Display(Name = "SendFor", ResourceType = typeof(BlogResource))]
        public NewsletterEmailType? NewsletterEmailType { get; set; }
        public IEnumerable<SelectListItem> NewsletterEmailTypeList { get; set; }

        public List<string> EmailsList { get; set; }

        [UIHint("FirstMultiFileUpload")]
        [Display(Name = "EmailAttachments", ResourceType = typeof(BlogResource))]
        public MultiFileUploadViewModel Attachments { get; set; }
    }

    public enum NewsletterEmailType
    {
        [Display(Name = "All User's")]
        AllUser,
        [Display(Name = "All Seller's")]
        AllSeller,
        [Display(Name = "All Customer's")]
        AllCustomer
    }
}
