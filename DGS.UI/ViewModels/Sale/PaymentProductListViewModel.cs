using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class PaymentProductListViewModel
    {
        public PaymentProductListViewModel()
        {
            CouponOrderItems = new List<CouponOrderItemViewModel>();
        }

        public Guid Id { get; set; }
        public Guid? PriceDiscountId { get; set; }
        public Guid? CouponItemsId { get; set; }
        public string ProductEnglishTitle { get; set; }
        public float FinalPrice { get; set; }
        public float OrginalPrice { get; set; }
        public float ProfitRangeValue { get; set; }
        public Guid ProfitRangeId { get; set; }
        public int CartCount { get; set; }
        public string CouponCode { get; set; }
        public float TotalPrice { get; set; }
        public int ProductCode { get; set; }
        public string UserName { get; set; }
        public Currency Currency { get; set; }
        public ProductUserType ProductUserType { get; set; }
        public bool HasParameters { get; set; }
        public List<CouponOrderItemViewModel> CouponOrderItems { get; set; }
    }
}
