using DGS.UI.Areas.Admin.ViewModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class HubsViewModel
    {
        public HubsViewModel()
        {
            SupportList = new List<SupportHubViewModel>();
        }
        public string CurrentSupportTitle { get; set; }
        public int CurrentSupportCode { get; set; }
        public List<SupportHubViewModel> SupportList { get; set; }
    }
}
