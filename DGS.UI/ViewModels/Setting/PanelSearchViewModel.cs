using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Setting
{
    public class PanelSearchViewModel
    {
        public Guid Id { get; set; }
        public string EnglishTitle { get; set; }
        public int Code { get; set; }
        public string Url { get; set; }
        public string ModalId { get; set; }
        public string ModalSize { get; set; }
        public string ModalTitle { get; set; }
        public string Email { get; set; }
        public int OrderItemNo { get; set; }
        public Guid ProductUserUserId { get; set; }
    }
}
