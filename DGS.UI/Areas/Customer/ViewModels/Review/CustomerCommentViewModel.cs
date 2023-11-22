using DGS.Core.DomainModels.Review;
using DGS.Resource.Resource.Customer.Review.Comment;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Review
{
    public class CustomerCommentViewModel : BaseViewModel
    {
        public Guid ProductUserId { get; set; }
        public Guid UserId { get; set; }
        public Guid OrderItemId { get; set; }

        [Display(Name = "EnglishTitle", ResourceType = typeof(CommentResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "SellerEmail", ResourceType = typeof(CommentResource))]
        public string SellerEmail { get; set; }

        [Display(Name = "Description", ResourceType = typeof(CommentResource))]
        public string Description { get; set; }

        [Display(Name = "Date", ResourceType = typeof(CommentResource))]
        public DateTime Date { get; set; }

        [Display(Name = "CommentTypes", ResourceType = typeof(CommentResource))]
        public CommentType CommentTypes { get; set; }
        public bool IsEdit { get; set; }
    }
    public class CustomerCommentViewModelList : BaseViewModel
    {
        [Display(Name = "ProductUserProductEnglishTitle", ResourceType = typeof(CommentResource))]
        public string ProductUserProductEnglishTitle { get; set; }

        [Display(Name = "ProductUserUserEmail", ResourceType = typeof(CommentResource))]
        public string ProductUserUserEmail { get; set; }

        [Display(Name = "Description", ResourceType = typeof(CommentResource))]
        public string Description { get; set; }

        [Display(Name = "Date", ResourceType = typeof(CommentResource))]
        public DateTime Date { get; set; }

        [Display(Name = "CommentTypes", ResourceType = typeof(CommentResource))]
        public CommentType CommentTypes { get; set; }
        public string EditCommand { get { return "loadEditCommentDialog(\"" + Id + "\")"; } }
    }
}
