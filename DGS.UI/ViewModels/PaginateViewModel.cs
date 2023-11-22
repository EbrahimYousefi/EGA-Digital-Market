using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels
{
    public class PaginateViewModel
    {
        public int CurrentPage { get; set; }
        public int Count { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public bool ShowPrevious { get; set; }
        public bool ShowNext { get; set; }
    }
}
