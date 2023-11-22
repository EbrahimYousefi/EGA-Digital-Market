using DGS.Core.DomainModels.Setting;
using DGS.UI.ViewModels.Commudity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class HomeSectionListViewModel : BaseViewModel
    {
        public HomeSectionListViewModel()
        {
            ProductList = new List<ProductShowViewModel>();
        }

        public string Title { get; set; }
        public string KurdishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string RussianTitle { get; set; }
        public int ViewOrder { get; set; }
        public SectionDesign SectionDesign { get; set; }
        public string Design { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsPreOrder { get; set; }

        public List<ProductShowViewModel> ProductList { get; set; }
    }
}
