using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Sale
{
    public class FastPayCartViewModel
    {
        public string name { get; set; }
        public int qty { get; set; }
        public int unit_price { get; set; }
        public int sub_total { get; set; }
    }
}
