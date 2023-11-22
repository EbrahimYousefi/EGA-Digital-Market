using DGS.Core.DomainModels.Setting;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductUserDetailViewModel
    {
        public ProductUserDetailViewModel()
        {
            ProductUserHistories = new List<ProductUserHistoryViewModel>();
            ProductUserKeys = new List<ProductUserKeyViewModel>();
        }
        public SellerProductUserViewModel SellerProductUser { get; set; }
        public List<ProductUserHistoryViewModel> ProductUserHistories { get; set; }
        public List<ProductUserKeyViewModel> ProductUserKeys { get; set; }
        public ProductUserPriceDiscountViewModel ProductUserPriceDiscount { get; set; }
        public List<string> UserRoles { get; set; }
        public UserType UserType { get; set; }
        public string SellerEmail { get; set; }
    }
}
