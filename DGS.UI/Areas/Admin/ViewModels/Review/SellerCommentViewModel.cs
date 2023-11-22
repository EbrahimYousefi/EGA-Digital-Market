using DGS.Core.DomainModels.Review;
using DGS.Resource.Resource.Admin.Review.Comment;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Review
{
    public class SellerCommentViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(CommentResource))]
        public string ProductUserProductEnglishTitle { get; set; }

        [Display(Name = "CustomerEmail", ResourceType = typeof(CommentResource))]
        public string UserEmail { get; set; }

        [Display(Name = "Description", ResourceType = typeof(CommentResource))]
        public string Description { get; set; }

        [Display(Name = "Date", ResourceType = typeof(CommentResource))]
        public DateTime Date { get; set; }

        [Display(Name = "CommentTypes", ResourceType = typeof(CommentResource))]
        public CommentType CommentTypes { get; set; }
    }
}
