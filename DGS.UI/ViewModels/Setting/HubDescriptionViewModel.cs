using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class HubDescriptionViewModel : BaseViewModel
    {
       
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public string EnglishDescription { get; set; }
        public string ArabicDescription { get; set; }
        public string KurdishDescription { get; set; }
        public string RussianDescription { get; set; }
        public Guid ParentId { get; set; }
        public int Code { get; set; }
        public int ParentCode { get; set; }
        public string ParentTitle { get; set; }
    }
}
