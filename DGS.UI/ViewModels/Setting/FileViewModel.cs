using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class FileViewModel : BaseViewModel
    {
        public string FileName { get; set; }
        public string Base64Content { get; set; }
    }
}
