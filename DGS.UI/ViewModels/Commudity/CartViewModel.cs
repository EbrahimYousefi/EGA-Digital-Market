using DGS.Core.DomainModels.Sale;
using DGS.UI.ViewModels.Sale;
using DGS.UI.ViewModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class CartViewModel
    {
        public CartViewModel()
        {
            ProductCartList = new List<ProductDetailCartViewModel>();
            CheckUsedCouponItems = new List<CheckUsedCouponItemViewModel>();
            CheckUser = new CheckUserViewModel();
        }

        public float SumPrice { get; set; }
        public float TotalPrice { get; set; }
        public float SavePrice { get; set; }
        public int AllCartCount { get; set; }
        public Currency CartCurrency { get; set; }
        public List<ProductDetailCartViewModel> ProductCartList { get; set; }
        public List<CheckUsedCouponItemViewModel> CheckUsedCouponItems { get; set; }
        public CheckUserViewModel CheckUser { get; set; }
        public bool IsPhysical { get; set; }
        public bool HasCoupon { get; set; }
    }
}
