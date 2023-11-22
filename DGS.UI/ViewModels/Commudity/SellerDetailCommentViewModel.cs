using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Review;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class SellerDetailCommentViewModel
    {
        public SellerDetailCommentViewModel()
        {
            Comments = new List<SellerCommentViewModel>();
        }

        public Guid UserId { get; set; }
        public int UserCode { get; set; }
        public string UserName { get; set; }
        public int CommentPositiveCount { get; set; }
        public int CommentPositiveRate { get; set; }
        public int CommentNegativeCount { get; set; }
        public bool IsSeller { get; set; }
        public int TotalSale { get; set; }
        public List<SellerCommentViewModel> Comments { get; set; }
        public DocumentViewModel ProfileImage { get; set; }
    }
}
