using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class CheckUserLoginedViewModel
    {
        public bool IsLogin { get; set; }
        public string Email { get; set; }
        public bool IsLightMode { get; set; }
        public UserType UserType { get; set; }
        public string CurrentCulture { get; set; }
    }
}
