using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Email
{
    public class MessageEmailViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string ProductTitle { get; set; }
        public string PageLink { get; set; }
        public string Message { get; set; }
    }
}
