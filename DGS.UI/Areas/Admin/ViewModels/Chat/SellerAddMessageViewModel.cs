using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Chat
{
    public class SellerAddMessageViewModel
    {
        public string Description { get; set; }
        public Guid OrderItemId { get; set; }
        public FileUploadViewModel Attachment { get; set; }
    }
}
