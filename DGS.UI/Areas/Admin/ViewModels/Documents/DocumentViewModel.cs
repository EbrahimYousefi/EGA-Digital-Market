using DGS.Core.DomainModels.Setting;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Documents
{
    public class DocumentViewModel : BaseViewModel
    {
        public string FileName { get; set; }
        public string RelativePath { get; set; }
        public string EntityName { get; set; }
        public Guid RelatedId { get; set; }
        public DocumentType DocumentType { get; set; }
    }
}
