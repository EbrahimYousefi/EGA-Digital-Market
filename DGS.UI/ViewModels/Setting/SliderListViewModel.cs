using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class SliderListViewModel : BaseViewModel
    {
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public Guid? ProductId { get; set; }
        public string Link { get; set; }
        public int Code { get; set; }
        public string ProductEnglishTitle { get; set; }
        public int ProductCode { get; set; }

        public DocumentViewModel MobileViewImage { get; set; }
        public DocumentViewModel WebViewImage { get; set; }
    }
}
