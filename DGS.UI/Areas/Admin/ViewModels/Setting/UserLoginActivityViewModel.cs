using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class UserLoginActivityViewModel : BaseViewModel
    {
        public Guid UserId { get; set; }
        public DateTime EnterDate { get; set; }
        public DateTime? ExitDate { get; set; }
        public DateTime RealExitDate { get; set; }
        public string Ip { get; set; }
    }
}
