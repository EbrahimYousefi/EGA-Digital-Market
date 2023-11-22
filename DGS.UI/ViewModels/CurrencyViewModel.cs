using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels
{
    public class CurrencyViewModel
    {
        public CurrencyViewModel()
        {
            CurrencyList = new List<SelectListItem>();
        }

        public string CurrentCurrency { get; set; }
        public List<SelectListItem> CurrencyList { get; set; }
    }
}
