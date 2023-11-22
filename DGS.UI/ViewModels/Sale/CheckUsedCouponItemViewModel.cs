using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class CheckUsedCouponItemViewModel
    {
        public Guid? CouponItemId { get; set; }
        public int? AmountOfUses { get; set; }
    }
}
