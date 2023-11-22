using DGS.Core.DomainModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class ProductYoutubeVideoViewModel
    {
        public ProductYoutubeVideoViewModel()
        {
            YoutubeLinkList = new List<YoutubeLinkList>();        
        }

        public string ProductTitle { get; set; }
        public List<YoutubeLinkList> YoutubeLinkList { get; set; }
    }

    public class YoutubeLinkList
    {
        public string Link { get; set; }
        public string LinkId { get; set; }
        public string ThumbNailLink { get; set; }
        public string LinkTitle { get; set; }
        public Guid RelatedId { get; set; }
        public LinkType LinkType { get; set; }
    }
}
