using DGS.Core.DomainModels.Review;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class SellerCommentViewModel : BaseViewModel
    {
        public Guid UserId { get; set; }
        public string ProductUserProductEnglishTitle { get; set; }
        public string UserUserName { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public CommentType CommentTypes { get; set; }
        public SellerCommentViewModel ReplyComment { get; set; }
    }
}
