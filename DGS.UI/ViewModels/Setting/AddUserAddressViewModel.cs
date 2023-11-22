using DGS.Resource.Resource.Admin.Setting.User;
using DGS.Resource.Resource.EndUser.RegisterPage;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGS.UI.ViewModels.Setting
{
    public class AddUserAddressViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Email", ResourceType = typeof(RegisterPageResource))]
        public string Email { get; set; }

        [Display(Name = "Mobile", ResourceType = typeof(RegisterPageResource))]
        [Required]
        public string Mobile { get; set; }

        public string CurrentMobile { get; set; }

        [Display(Name = "MobileCode", ResourceType = typeof(RegisterPageResource))]
        public string MobileCode { get; set; }

        [Required]
        public Guid CountryId { get; set; }

        [Display(Name = "Countries", ResourceType = typeof(UserResource))]
        public IEnumerable<SelectListItem> CountryList { get; set; }

        public CartUserAddressViewModel UserAddress { get; set; }
    }
}
