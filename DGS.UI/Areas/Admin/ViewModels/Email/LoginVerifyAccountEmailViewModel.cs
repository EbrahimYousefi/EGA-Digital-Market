using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class LoginVerifyAccountEmailViewModel
    {
        public string UserName { get; set; }
        public string Code { get; set; }
        public string Email { get; set; }
    }
}
