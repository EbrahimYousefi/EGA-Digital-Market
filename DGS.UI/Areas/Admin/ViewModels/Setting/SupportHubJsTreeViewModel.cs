using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class SupportHubJsTreeViewModel
    {
        public SupportHubJsTreeViewModel()
        {
            state = new JsTreeNodeState();
            children = new List<SupportHubJsTreeViewModel>();
        }

        public Guid id { set; get; }
        public string text { set; get; }
        public string icon { set; get; }
        public string type { set; get; }
        public int code { get; set; }
        public JsTreeNodeState state { set; get; }
        public List<SupportHubJsTreeViewModel> children { set; get; }
    }

    public class JsTreeNodeState
    {
        public bool opened { set; get; }
        public bool disabled { set; get; }
        public bool selected { set; get; }

        public JsTreeNodeState()
        {
            opened = false;
        }
    }
}
