using Agrin2.Helper.UIHelper.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels
{
    public class JGrid2BaseViewModel : BaseViewModel
    {
        [DoNotShow]
        public int NotChangedIndex { get; set; }
        [DoNotShow]
        public bool IsDeleted { get; set; }
        [DoNotShow]
        public bool IsEmptyRow { get; set; }
        [DoNotShow]
        public bool IsNew { get; set; }
        [DoNotShow]
        public bool IsEdited { get; set; }
    }
}
