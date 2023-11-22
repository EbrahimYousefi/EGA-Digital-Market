using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class AdminConfirmWalletEmailViewModel
    {
        public string UserName { get; set; }
        public string ConfirmCode { get; set; }
        public string WalletNo { get; set; }
        public float Price { get; set; }
        public int NumbersOfGenerate { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
