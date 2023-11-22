using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class UserDetailViewModel : BaseViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }

        [Display(Name = "FirstName", ResourceType = typeof(UserResource))]
        public string EnglishName { get; set; }

        [Display(Name = "LastName", ResourceType = typeof(UserResource))]
        public string FamilyName { get; set; }

        [Display(Name = "BirthDate", ResourceType = typeof(UserResource))]
        public DateTime BirthDate { get; set; }

        [Display(Name = "Mobile", ResourceType = typeof(UserResource))]
        public string Mobile { get; set; }
        public string MobileCode { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "Nationality", ResourceType = typeof(UserResource))]
        public string Nationality { get; set; }

        [Display(Name = "UserType", ResourceType = typeof(UserResource))]
        public UserType UserType { get; set; }

        [Display(Name = "CompanyName", ResourceType = typeof(UserResource))]
        public string CompanyName { get; set; }

        [Display(Name = "RegistrationNumber", ResourceType = typeof(UserResource))]
        public string RegistrationNumber { get; set; }

        [Display(Name = "TaxNumber", ResourceType = typeof(UserResource))]
        public string TaxNumber { get; set; }

        [Display(Name = "MonthlyTurnover", ResourceType = typeof(UserResource))]
        public MonthlyTurnover MonthlyTurnover { get; set; }

        [Display(Name = "BusinessEntityType", ResourceType = typeof(UserResource))]
        public BusinessEntityType BusinessEntityType { get; set; }

        [Display(Name = "PayoutDestination", ResourceType = typeof(UserResource))]
        public string PayoutDestination { get; set; }

        [Display(Name = "CompanyRole", ResourceType = typeof(UserResource))]
        public CompanyRole CompanyRole { get; set; }
        public SellerType RequestBecomeSellerType { get; set; }
        public int Code { get; set; }

        [Display(Name = "RequestBecomeSellerStatus", ResourceType = typeof(UserResource))]
        public RequestBecomeSellerStatus RequestBecomeSellerStatus { get; set; }

        public VerificationStatus VerificationStatus { get; set; }
    }
}
