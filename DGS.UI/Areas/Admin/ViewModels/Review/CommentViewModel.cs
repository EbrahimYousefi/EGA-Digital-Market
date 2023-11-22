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
    public class CommentViewModel : BaseViewModel
    {
        public Guid ProductUserId { get; set; }
        public Guid UserId { get; set; }

        [Display(Name = "EnglishTitle", ResourceType = typeof(CommentResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "SelleEmail", ResourceType = typeof(CommentResource))]
        public string SelleEmail { get; set; }

        [Display(Name = "CustomerEmail", ResourceType = typeof(CommentResource))]
        public string CustomerEmail { get; set; }

        public string UserUserName { get; set; }

        [Display(Name = "Description", ResourceType = typeof(CommentResource))]
        public string Description { get; set; }

        [Display(Name = "Date", ResourceType = typeof(CommentResource))]
        public DateTime Date { get; set; }

        [Display(Name = "CommentTypes", ResourceType = typeof(CommentResource))]
        public CommentType CommentTypes { get; set; }
        public CommentViewModel ReplyComment { get; set; }
    }
    public class CommentViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(CommentResource))]
        public string ProductUserProductEnglishTitle { get; set; }

        [Display(Name = "SelleEmail", ResourceType = typeof(CommentResource))]
        public string ProductUserUserEmail { get; set; }

        [Display(Name = "CustomerEmail", ResourceType = typeof(CommentResource))]
        public string UserEmail { get; set; }

        [Display(Name = "Description", ResourceType = typeof(CommentResource))]
        public string Description { get; set; }

        [Display(Name = "Date", ResourceType = typeof(CommentResource))]
        public DateTime Date { get; set; }

        [Display(Name = "CommentTypes", ResourceType = typeof(CommentResource))]
        public CommentType CommentTypes { get; set; }
        [Display(Name = "Detail", ResourceType = typeof(CommentResource))]
        public string Detail { get { return "<a onclick='commentDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>"; } }
    }
}
