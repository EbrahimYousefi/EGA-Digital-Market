using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Setting
{
    public class AddressViewModel : BaseViewModel
    {
        public Guid CountryId { get; set; }
        public string CountryTitle { get; set; }

        [Display(Name = "State", ResourceType = typeof(UserResource))]
        public string State { get; set; }

        [Display(Name = "City", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "CityRequired")]
        public string City { get; set; }

        [Display(Name = "ZipCode", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "ZipCodeRequired")]
        public string ZipCode { get; set; }

        [Display(Name = "Street", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "StreetRequired")]
        public string Street { get; set; }

        [Display(Name = "HouseNumber", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "HouseNumberRequired")]
        public string HouseNumber { get; set; }

        public bool IsDefault { get; set; }
        public AddressType AddressType { get; set; }
    }
}
