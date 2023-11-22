using DGS.UI.Areas.Admin.ViewModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SupportHubHelper
{
    public interface ISupportHubHelper
    {
        List<SupportHubJsTreeViewModel> getAllCategories(string parentIcon, string childIcon);
    }
}
