using DGS.Core.DomainModels.Review;
using DGS.Resource.Resource.Admin.Review.Comment;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Review
{
    public class CommentFilterViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(CommentResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "SelleEmail", ResourceType = typeof(CommentResource))]
        public string SelleEmail { get; set; }

        [Display(Name = "CustomerEmail", ResourceType = typeof(CommentResource))]
        public string CustomerEmail { get; set; }

        [Display(Name = "CommentTypes", ResourceType = typeof(CommentResource))]
        public CommentType? CommentTypes { get; set; }
        public IEnumerable<SelectListItem> CommentTypesList { get; set; }

        [Display(Name = "FromCreateDate", ResourceType = typeof(CommentResource))]
        public DateTime? FromCreateDate { get; set; }

        [Display(Name = "ToCreateDate", ResourceType = typeof(CommentResource))]
        public DateTime? ToCreateDate { get; set; }
    }
}
