using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Customer.ViewModels.Setting
{
    public class IndividualSellerVerificationViewModel : BaseViewModel
    {
        [Display(Name = "FirstName", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "FirstNameRequired")]
        public string EnglishName { get; set; }

        [Display(Name = "LastName", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "FamilyNameRequired")]
        public string FamilyName { get; set; }

        [Display(Name = "BirthDate", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "BirthDateRequired")]
        public DateTime? BirthDate { get; set; }

        [Display(Name = "Countries", ResourceType = typeof(UserResource))]
        public IEnumerable<SelectListItem> CountryList { get; set; }
        public string Mobile { get; set; }
        public string MobileCode { get; set; }

        [Display(Name = "Nationality", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "NationalityRequired")] 
        public Guid NationalityId { get; set; }
        public string Nationality { get; set; }
        public AddressViewModel Address { get; set; }

        [UIHint("FirstMultiFileUpload")]
        [Display(Name = "PersonalAttachments", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "PersonalAttachmentsRequired")]
        public MultiFileUploadViewModel PersonalAttachments { get; set; }

        [UIHint("SecondMultiFileUpload")]
        [Display(Name = "AddressAttachments", ResourceType = typeof(UserResource))]
        public MultiFileUploadViewModel AddressAttachments { get; set; }
        public int Code { get; set; }
        public RequestBecomeSellerStatus RequestBecomeSellerStatus { get; set; }
    }
}
