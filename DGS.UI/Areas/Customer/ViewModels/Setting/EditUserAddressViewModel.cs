using DGS.Resource.Resource.Admin.Setting.User;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Setting
{
    public class EditUserAddressViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Countries", ResourceType = typeof(UserResource))]
        public IEnumerable<SelectListItem> CountryList { get; set; }

        [Display(Name = "Mobile", ResourceType = typeof(UserResource))]
        [Required]
        public string Mobile { get; set; }

        [Display(Name = "MobileCode", ResourceType = typeof(UserResource))]
        public string MobileCode { get; set; }

        public string CurrentMobile { get; set; }

        public AddressViewModel Address { get; set; }
    }
}
