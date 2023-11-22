using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class AvailableOnTagViewModel
    {
        public Guid Id { get; set; }
        public int Code { get; set; }
        public string EnglishTitle { get; set; }
        public DocumentViewModel Icon { get; set; }
    }
}
