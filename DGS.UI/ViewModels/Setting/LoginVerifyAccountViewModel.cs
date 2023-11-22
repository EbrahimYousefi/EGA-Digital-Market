using DGS.Resource.Resource.Admin.Balance;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class LoginVerifyAccountViewModel
    {
        [Display(Name = "VerificationCode", ResourceType = typeof(BalanceResource))]
        [Required]
        public string VerificationCode { get; set; }
        public string ReturnUri { get; set; }
        public bool TrustDevice { get; set; }
        public Guid Id { get; set; }
    }
}
