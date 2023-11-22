using DGS.Resource.Resource.Admin.Balance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Balance
{
    public class WalletConfirmViewModel
    {
        [Display(Name = "VerificationCode", ResourceType = typeof(BalanceResource))]
        [Required]
        public string VerificationCode { get; set; }

        public int Code { get; set; }
        public float Price { get; set; }
        public int NumbersOfGenerate { get; set; }
        public Guid WalletId { get; set; }
        public Guid UserId { get; set; }
        public string ExpiryDate { get; set; }
    }
}
