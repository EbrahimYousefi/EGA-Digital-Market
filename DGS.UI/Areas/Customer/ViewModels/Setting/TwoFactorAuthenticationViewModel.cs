using DGS.Resource.Resource.Admin.Balance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Setting
{
    public class TwoFactorAuthenticationViewModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool TwoFactorEnabled { get; set; }

        [Display(Name = "VerificationCode", ResourceType = typeof(BalanceResource))]
        [Required]
        public string TwoFactorCode { get; set; }
    }
}
