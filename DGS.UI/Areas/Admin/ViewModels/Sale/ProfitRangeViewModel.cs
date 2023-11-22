using AutoMapper;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.ProfitRange;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class ProfitRangeViewModel : BaseViewModel
    {
        [Display(Name = "Rate", ResourceType = typeof(ProfitRangeResource))]
        [Required(ErrorMessageResourceType = typeof(ProfitRangeResource), ErrorMessageResourceName = "RateRequired")]
        [Range(0.1, float.MaxValue, ErrorMessageResourceType = typeof(ProfitRangeResource), ErrorMessageResourceName = "RateRange")]
        public float Rate { get; set; }

        [Display(Name = "IsSum", ResourceType = typeof(ProfitRangeResource))]
        public bool IsSum { get; set; }

        [Display(Name = "ApplyTo", ResourceType = typeof(ProfitRangeResource))]
        [Required]
        public ApplyTo? ApplyTo { get; set; }
        public IEnumerable<SelectListItem> ApplyToList { get; set; }

        [Display(Name = "IsPercentage", ResourceType = typeof(ProfitRangeResource))]
        public bool IsPercentage { get; set; }

        [Display(Name = "CategoryId", ResourceType = typeof(ProfitRangeResource))]
        public Guid? CategoryId { get; set; }
        public IEnumerable<SelectListItem> CategoryList { get; set; }

        [Display(Name = "ProductId", ResourceType = typeof(ProfitRangeResource))]
        public Guid? ProductId { get; set; }
        public IEnumerable<SelectListItem> ProductList { get; set; }

        [Display(Name = "ProfitRangeType", ResourceType = typeof(ProfitRangeResource))]
        public ProfitRangeType ProfitRangeType { get; set; }

        [Display(Name = "FromDate", ResourceType = typeof(ProfitRangeResource))]
        public DateTime? FromDate { get; set; }

        [Display(Name = "ToDate", ResourceType = typeof(ProfitRangeResource))]
        public DateTime? ToDate { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(ProfitRangeResource))]
        public Currency Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        public bool IsEdit { get; set; }
    }
    public class ProfitRangeViewModelList : BaseViewModel
    {
        [Display(Name = "ProductEnglishName", ResourceType = typeof(ProfitRangeResource))]
        public string ProductEnglishTitle { get; set; }

        [Display(Name = "CategoryEnglishName", ResourceType = typeof(ProfitRangeResource))]
        public string CategoryEnglishTitle { get; set; }
        [Display(Name = "Rate", ResourceType = typeof(ProfitRangeResource))]
        public float Rate { get; set; }
        [Display(Name = "ProfitRangeTypeView", ResourceType = typeof(ProfitRangeResource))]
        public ProfitRangeType ProfitRangeType { get; set; }
        public string EditCommand { get { return "loadEditProfitRangeDialog(\"" + Id + "\")"; } }

    }

    public enum ApplyTo
    {
        [Display(Name = "All Product")]
        AllProduct,
        [Display(Name = "Specific Product")]
        SpecificProduct,
        [Display(Name = "Specific Category")]
        SpecificCategory
    }
}
