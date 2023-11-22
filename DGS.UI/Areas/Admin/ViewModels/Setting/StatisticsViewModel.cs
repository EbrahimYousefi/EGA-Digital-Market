using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class StatisticsViewModel
    {
        public StatisticsViewModel()
        {
            DayOfWeek = new List<string>();
            DayOfWeekSale = new List<int>();
            DayOfWeekAdd = new List<int>();
            UserRoles = new List<string>();
        }

        public int NumberOfSales { get; set; }
        public int NumberOfSeller { get; set; }
        public int NumberOfCustomers { get; set; }
        public int AvailableProducts { get; set; }
        public int DaySales { get; set; }
        public int WeekSales { get; set; }
        public float DayIncome { get; set; }
        public float WeekIncome { get; set; }
        public int WeeklyRegistration { get; set; }
        public int RegistrationDay { get; set; }
        public List<string> DayOfWeek { get; set; }
        public List<int> DayOfWeekSale { get; set; }
        public List<int> DayOfWeekAdd { get; set; }
        public List<string> UserRoles { get; set; }
        public UserType UserType { get; set; }

    }
}
