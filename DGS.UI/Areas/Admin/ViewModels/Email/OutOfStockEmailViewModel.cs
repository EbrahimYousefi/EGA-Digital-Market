using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class OutOfStockEmailViewModel
    {
        public OutOfStockEmailViewModel()
        {
            ProductList = new List<GeneralOrderViewModel>();
        }
        public string SellerName { get; set; }
        public string SellerEmail { get; set; }
        public string PageLink { get; set; }

        public List<GeneralOrderViewModel> ProductList { get; set; }
    }
}
