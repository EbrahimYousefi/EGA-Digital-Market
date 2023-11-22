using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class CountryRestrictionsViewModel
    {
        public string Title { get; set; }
        public string Iso { get; set; }
        public bool IsActivates { get; set; }
        public bool IsInValid { get; set; }
        public Guid ProductId { get; set; }
    }
}
