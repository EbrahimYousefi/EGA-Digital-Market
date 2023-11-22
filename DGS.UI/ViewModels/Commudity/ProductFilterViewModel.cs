using DGS.UI.Areas.Admin.ViewModels.Commudity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class ProductFilterViewModel
    {
        public ProductFilterViewModel()
        {
            SubCategory = new List<CategoryViewModel>();
            Platforms = new List<TagViewModel>();
        }

        public List<CategoryViewModel> SubCategory { get; set; }
        public int CurrentCategoryCode { get; set; }
        public string CurrentCategoryTitle { get; set; }
        public int CurrentCategoryParentCode { get; set; }
        public string CurrentCategoryParentTitle { get; set; }
        public string Currency { get; set; }
        public float? FromPrice { get; set; }
        public float? ToPrice { get; set; }
        public List<TagViewModel> Platforms { get; set; }
        public List<Guid> PlatformIds { get; set; }
        public string Keyword { get; set; }
        public ProductSortBy SortBy { get; set; }
    }

    public enum ProductSortBy
    {
        BestMatch,
        LatestRelease,
        LowestPrice,
        HighestPrice,
        PreOrders
    }
}
