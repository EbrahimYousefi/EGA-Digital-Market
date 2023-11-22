using DGS.Core.DomainModels.Blogs;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Blogs
{
    public class BlogDetailsViewModel : BaseViewModel
    {
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public string EnglishShortDescription { get; set; }
        public string ArabicShortDescription { get; set; }
        public string KurdishShortDescription { get; set; }
        public string RussianShortDescription { get; set; }
        public string EnglishDescription { get; set; }
        public string ArabicDescription { get; set; }
        public string KurdishDescription { get; set; }
        public string RussianDescription { get; set; }
        public BlogType BlogType { get; set; }
        public int Code { get; set; }
        public string UserUserName { get; set; }
        public DateTime CreatedDate { get; set; }

        public DocumentViewModel Document { get; set; }
    }
}
