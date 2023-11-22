using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class SubHubViewModel : BaseViewModel
    {
        public SubHubViewModel()
        {
            ChildrenList = new List<SubHubViewModel>();
        }
        public Guid ParentId { get; set; }
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string EnglishDescription { get; set; }
        public string ArabicDescription { get; set; }
        public string KurdishDescription { get; set; }
        public int Code { get; set; }
        public List<SubHubViewModel> ChildrenList { get; set; }
    }
}
