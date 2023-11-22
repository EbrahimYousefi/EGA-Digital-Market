using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class CouponProductUserViewModel
    {
        public Guid Id { get; set; }
        public string ProductEnglishTitle { get; set; }
        public string UserUserName { get; set; }
        public UserType UserType { get; set; }
    }
}
