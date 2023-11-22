using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class TwoFactorAuthenticationEmailViewModel
    {
        public string UserName { get; set; }
        public string ConfirmCode { get; set; }
        public string Email { get; set; }
    }
}
