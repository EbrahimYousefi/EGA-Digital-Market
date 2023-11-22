using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class CountryActivationCheckViewModel
    {
        public CountryActivationCheckViewModel()
        {
            CountryActiveList = new List<Guid>();
        }

        public string Title { get; set; }
        public string Iso { get; set; }
        public bool IsActivates { get; set; }
        public bool IsInValid { get; set; }
        public Guid CurrentCountryId { get; set; }
        public Guid CountryId { get; set; }

        public List<Guid> CountryActiveList { get; set; }
        public IEnumerable<SelectListItem> CountryList { get; set; }
    }
}
