using Agrin2.Helper.UIHelper.Attributes;
using DGS.Resource.Resource;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels
{
    public class BaseViewModel
    {
        public BaseViewModel()
        {
            Id = Guid.NewGuid();
        }

        [Required]
        [DoNotShow]
        public Guid Id { get; set; }

        [Agrin2GridWidth(Value = "60px")]
        [Display(Name = "RowIndex", ResourceType = typeof(BaseResource))]
        public int RowIndex { get; set; }
    }
}
