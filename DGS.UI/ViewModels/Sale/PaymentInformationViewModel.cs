using DGS.Core.DomainModels.Sale;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class PaymentInformationViewModel
    {
        public PaymentInformationViewModel()
        {
            PaymentProductList = new List<PaymentProductListViewModel>();
            CheckUsedCouponItems = new List<CheckUsedCouponItemViewModel>();
            PaymentMethods = new List<PaymentMethodViewModel>();
            ProductUserParameters = new List<ProductUserParametersViewModel>();
        }

        public string UserEmail { get; set; }
        public float PaymentTotalPrice { get; set; }
        public int PaymentProductCount { get; set; }
        public Currency Currency { get; set; }
        public float WalletBalance { get; set; }
        public DateTime Created { get; set; }
        public DateTime Expiry { get; set; }
        public float EthereumFee { get; set; }
        public float TeronFee { get; set; }
        public List<CheckUsedCouponItemViewModel> CheckUsedCouponItems { get; set; }
        public List<PaymentProductListViewModel> PaymentProductList { get; set; }
        public List<PaymentMethodViewModel> PaymentMethods { get; set; }
        public List<ProductUserParametersViewModel> ProductUserParameters { get; set; }
    }
}
