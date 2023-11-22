using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class FavoriteViewModel
    {
        public FavoriteViewModel()
        {
            ProducList = new List<ProductShowViewModel>();
        }

        public int AllFavoriteCount { get; set; }
        public List<ProductShowViewModel> ProducList { get; set; }
    }
}
