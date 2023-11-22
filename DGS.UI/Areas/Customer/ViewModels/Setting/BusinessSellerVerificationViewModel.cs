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
    public class BusinessSellerVerificationViewModel : BaseViewModel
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

        [Display(Name = "Mobile", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "MobileRequired")]
        public string Mobile { get; set; }
        public string MobileCode { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "EmailRequired")]
        public string Email { get; set; }

        [Display(Name = "Nationality", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "NationalityRequired")]
        public Guid NationalityId { get; set; }

        public string Nationality { get; set; }

        [Display(Name = "CompanyName", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "CompanyNameRequired")]
        public string CompanyName { get; set; }

        [Display(Name = "RegistrationNumber", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "RegistrationNumberRequired")]
        public string RegistrationNumber { get; set; }

        [Display(Name = "TaxNumber", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "TaxNumberRequired")]
        public string TaxNumber { get; set; }

        [Display(Name = "MonthlyTurnover", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "MonthlyTurnoverRequired")]
        public MonthlyTurnover? MonthlyTurnover { get; set; }
        public IEnumerable<SelectListItem> MonthlyTurnoverList { get; set; }

        [Display(Name = "BusinessEntityType", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "BusinessEntityTypeRequired")]
        public BusinessEntityType? BusinessEntityType { get; set; }
        public IEnumerable<SelectListItem> BusinessEntityTypeList { get; set; }

        [Display(Name = "PayoutDestination", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "PayoutDestinationRequired")]
        public string PayoutDestination { get; set; }

        [Display(Name = "CompanyRole", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "CompanyRoleRequired")]
        public CompanyRole? CompanyRole { get; set; }
        public IEnumerable<SelectListItem> CompanyRoleList { get; set; }

        [Display(Name = "AcceptTerms", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "AcceptTermsRequired")]
        public bool AcceptTerms { get; set; }

        public AddressViewModel RegisteredAddress { get; set; }
        public AddressViewModel BusinessAddress { get; set; }
        public AddressViewModel ResidentialAddress { get; set; }

        [UIHint("FirstMultiFileUpload")]
        [Display(Name = "BusinessPersonalAttachments", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "BusinessPersonalAttachmentsRequired")]
        public MultiFileUploadViewModel BusinessPersonalAttachments { get; set; }

        [UIHint("SecondMultiFileUpload")]
        [Display(Name = "BusinessAttachments", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "BusinessAttachmentsRequired")]
        public MultiFileUploadViewModel BusinessAttachments { get; set; }

        [UIHint("ThirdMultiFileUpload")]
        [Display(Name = "CertificateAttachments", ResourceType = typeof(UserResource))]
        public MultiFileUploadViewModel CertificateAttachments { get; set; }
        public int Code { get; set; }
        public RequestBecomeSellerStatus RequestBecomeSellerStatus { get; set; }
    }
}
