using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class ShowCategoryViewModel
    {
        public ShowCategoryViewModel()
        {
            ProducsList = new List<ProductShowViewModel>();
        }
        public Guid CategoryId { get; set; }
        public int CategoryCode { get; set; }
        public string CategoryEnglishTitle { get; set; }
        public List<ProductShowViewModel> ProducsList { get; set; }
    }
}
