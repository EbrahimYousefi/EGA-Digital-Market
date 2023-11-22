using DGS.Core.DomainModels.Setting;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class SalesAnalysisViewModel
    {
        public SalesAnalysisViewModel()
        {
            TopList = new List<SelectListItem>();
        }

        public UserType UserType { get; set; }
        public int TotalSales { get; set; }
        public int DaySales { get; set; }
        public int MonthlySales { get; set; }
        public int YearSales { get; set; }
        public int TotalRefunds { get; set; }
        public int DayRefunds { get; set; }
        public int MonthlyRefunds { get; set; }
        public int YearRefunds { get; set; }
        public int WeeklySale { get; set; }
        public List<SelectListItem> TopList { get; set; }
        public string TopValue { get; set; }
    }
}
