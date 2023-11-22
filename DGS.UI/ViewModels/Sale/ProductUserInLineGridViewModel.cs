using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Customer.Sale.Payment;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class ProductUserInLineGridViewModel : JGrid2BaseViewModel
    {
        public ProductUserInLineGridViewModel()
        {
            CouponOrderItems = new List<CouponOrderItemViewModel>();
        }

        public Guid? PriceDiscountId { get; set; }
        public string ProductEnglishTitle { get; set; }
        public string UserName { get; set; }
        public float FinalPrice { get; set; }
        public int CartCount { get; set; }
        public string CouponCode { get; set; }
        public float TotalPrice { get; set; }
        public float OrginalPrice { get; set; }
        public float ProfitRangeValue { get; set; }
        public Guid ProfitRangeId { get; set; }
        public int ProductCode { get; set; }
        public float DiscountPrice { get; set; }
        public ProductUserType ProductUserType { get; set; }
        public bool HasParameters { get; set; }

        public List<CouponOrderItemViewModel> CouponOrderItems { get; set; }
    }
}
