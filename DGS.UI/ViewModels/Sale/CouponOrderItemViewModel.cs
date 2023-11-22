using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class CouponOrderItemViewModel
    {
        public Guid CouponItemId { get; set; }
        public int Quantity { get; set; }
        public CouponType CouponType { get; set; }
    }
}
