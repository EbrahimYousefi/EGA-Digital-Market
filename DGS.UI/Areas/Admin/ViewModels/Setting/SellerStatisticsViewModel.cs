using DGS.Resource.Resource.Admin.Setting.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class SellerStatisticsViewModel
    {
        public SellerStatisticsViewModel()
        {
            DayOfWeek = new List<string>();
            DayOfWeekSale = new List<int>();
        }

        public int NumberOfSales { get; set; }
        public int AvailableProducts { get; set; }
        public int NumberOfComplaint { get; set; }
        public int HappyCustomers { get; set; }
        public int DaySales { get; set; }
        public int WeekSales { get; set; }
        public float DayIncome { get; set; }
        public float WeekIncome { get; set; }
        public List<string> DayOfWeek { get; set; }
        public List<int> DayOfWeekSale { get; set; }
    }
}
