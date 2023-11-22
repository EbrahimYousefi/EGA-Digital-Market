using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Commudity.Filter;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductUserFilterViewModel
    {
        [Display(Name = "Currency", ResourceType = typeof(ProductUserFilterResource))]
        public Currency? Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        [Display(Name = "Status", ResourceType = typeof(ProductUserFilterResource))]
        public Status? Status { get; set; }
        public IEnumerable<SelectListItem> StatusList { get; set; }

        [Display(Name = "Title", ResourceType = typeof(ProductUserFilterResource))]
        public string Title { get; set; }

        [Display(Name = "FromCreateDate", ResourceType = typeof(ProductUserFilterResource))]
        public DateTime? FromCreateDate { get; set; }

        [Display(Name = "ToCreateDate", ResourceType = typeof(ProductUserFilterResource))]
        public DateTime? ToCreateDate { get; set; }

        [Display(Name = "CategoryId", ResourceType = typeof(ProductUserFilterResource))]
        public Guid? CategoryId { get; set; }
        public IEnumerable<SelectListItem> CategoryList { get; set; }

        [Display(Name = "FromPrice", ResourceType = typeof(ProductUserFilterResource))]
        public int? FromPrice { get; set; }

        [Display(Name = "ToPrice", ResourceType = typeof(ProductUserFilterResource))]
        public int? ToPrice { get; set; }

        [Display(Name = "Email", ResourceType = typeof(ProductUserFilterResource))]
        public string Email { get; set; }
    }
}
