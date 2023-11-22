using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class ProductListViewModel
    {
        public ProductListViewModel()
        {
            ProducList = new List<ProductShowViewModel>();
            PaginateViewModel = new PaginateViewModel();
        }
        public int CategoryCode { get; set; }
        public string CategoryTitle { get; set; }
        public string FilterParameters { get; set; }
        public string SellerUserName { get; set; }
        public Guid? UserId { get; set; }
        public List<ProductShowViewModel> ProducList { get; set; }
        public PaginateViewModel PaginateViewModel{ get; set; }
    }
}
