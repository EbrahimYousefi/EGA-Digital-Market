using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductUserCategoryViewModel
    {
        public ProductUserCategoryViewModel()
        {
            ProductsList = new List<ProductViewModel>();
        }
        public string CategoryEnglishTitle { get; set; }
        public List<ProductViewModel> ProductsList { get; set; }
    }
}
