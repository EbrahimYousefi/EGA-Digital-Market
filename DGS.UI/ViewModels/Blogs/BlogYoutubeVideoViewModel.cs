using DGS.UI.ViewModels.Commudity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Blogs
{
    public class BlogYoutubeVideoViewModel
    {
        public BlogYoutubeVideoViewModel()
        {
            YoutubeLinkList = new List<YoutubeLinkList>();
        }

        public string BlogTitle { get; set; }
        public List<YoutubeLinkList> YoutubeLinkList { get; set; }
    }
}
