using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class ConfirmEmailViewModel
    {
        public string Message { get; set; }
        public string UserName { get; set; }
        public bool IsValid { get; set; }
    }
}
