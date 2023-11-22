using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class SaleCurrencyExchangeViewModel
    {
        public Currency FromCurrency { get; set; }
        public Currency ToCurrency { get; set; }
        public float Rate { get; set; }
    }
}
