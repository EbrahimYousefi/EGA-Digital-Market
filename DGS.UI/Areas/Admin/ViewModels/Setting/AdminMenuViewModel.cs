using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class AdminMenuViewModel
    {
        public AdminMenuViewModel()
        {
            UserRoles = new List<string>();
        }

        public UserType UserType { get; set; }
        public List<string> UserRoles { get; set; }
    }
}
