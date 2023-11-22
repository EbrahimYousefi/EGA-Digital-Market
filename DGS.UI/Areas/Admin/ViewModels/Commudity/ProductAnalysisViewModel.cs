using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductAnalysisViewModel
    {
        public UserType UserType { get; set; }
        public int TotalProducts { get; set; }
        public int DayAddProducts { get; set; }
        public int MonthlyAddProducts { get; set; }
        public int YearAddProducts { get; set; }
    }
}
