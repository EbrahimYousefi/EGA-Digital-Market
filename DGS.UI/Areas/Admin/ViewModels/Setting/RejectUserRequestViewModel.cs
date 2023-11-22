using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class RejectUserRequestViewModel
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        [Required]
        public string Message { get; set; }
    }
}
