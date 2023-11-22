using DGS.Core.DomainModels.Commudity;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductUserHistoryViewModel
    {
        public Status Status { get; set; }
        public DateTime? ConfirmDate { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate  { get; set; }
        public Guid ProductUserId { get; set; }
    }
}
