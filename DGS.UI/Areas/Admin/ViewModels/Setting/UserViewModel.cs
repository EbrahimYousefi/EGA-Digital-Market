using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGS.UI.Areas.Admin.ViewModels.Setting
{
    public class UserViewModel : BaseViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "UserNameRequired")]
        public string UserName { get; set; }

        [Display(Name = "Password", ResourceType = typeof(UserResource))]
        //[RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$", ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "PasswordComplexity")]
        public string Password { get; set; }

        [Display(Name = "ConfirmPassword", ResourceType = typeof(UserResource))]
        //[Compare("Password", ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "PasswordDoesNotMatch")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "EnglishName", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "EnglishNameRequired")]
        public string EnglishName { get; set; }

        [Display(Name = "KurdishName", ResourceType = typeof(UserResource))]
        public string KurdishName { get; set; }

        [Display(Name = "ArabicName", ResourceType = typeof(UserResource))]
        public string ArabicName { get; set; }

        [Display(Name = "FamilyName", ResourceType = typeof(UserResource))]
        public string FamilyName { get; set; }

        [Display(Name = "Mobile", ResourceType = typeof(UserResource))]
        public string Mobile { get; set; }

        [Display(Name = "Tell", ResourceType = typeof(UserResource))]
        public string Tell { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        [Required(ErrorMessageResourceType = typeof(UserResource), ErrorMessageResourceName = "EmailRequired")]
        public string Email { get; set; }

        [Display(Name = "UserType", ResourceType = typeof(UserResource))]
        [Required]
        public UserType? UserType { get; set; }
        public IEnumerable<SelectListItem> UserTypeList { get; set; }

        [Display(Name = "UserRoles", ResourceType = typeof(UserResource))]
        public List<Guid> UserRoles { get; set; }
        public List<RolesViewModel> RolesList { get; set; }

        [Display(Name = "Countries", ResourceType = typeof(UserResource))]
        public IEnumerable<SelectListItem> CountryList { get; set; }

        [Display(Name = "IsSuspended", ResourceType = typeof(UserResource))]
        public bool IsSuspended { get; set; }

        public bool TwoFactorEnabled { get; set; }

        public AddressViewModel UserAddress { get; set; }
        public bool IsEdit { get; set; }
        public string CurrentUserName { get; set; }
        public string CurrentMobile { get; set; }
        public string CurrentEmail { get; set; }
        public int Code { get; set; }
        public int MobileCode { get; set; }
    }

    public class UserViewModelList : BaseViewModel
    {
        [Display(Name = "CreateAccount", ResourceType = typeof(Resource.Resource.BaseResource))]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }

        [Display(Name = "Mobile", ResourceType = typeof(UserResource))]
        public string Mobile { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "UserTypeView", ResourceType = typeof(UserResource))]
        public UserType UserType { get; set; }

        [Display(Name = "VerifyAccount", ResourceType = typeof(UserResource))]
        public string VerifyAccount
        {
            get
            {
                if (!IsVerified && (UserType == UserType.Customer || UserType == UserType.Seller))
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.NotVerified.ToUpper() + "</span>";
                }
                else
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.Verified.ToUpper() + "</span>";
                }
            }
        }

        [Display(Name = "LoginActivity", ResourceType = typeof(UserResource))]
        public string LoginActivity
        {
            get
            {
                return "<a onclick='userLoginActivity(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-history' aria-hidden='true'></i></a>";
            }
        }

        [Display(Name = "BlockHistory", ResourceType = typeof(UserResource))]
        public string BlockHistory
        {
            get
            {
                return "<a onclick='userBlockHistory(\"" + Id + "\")'><i style='color:#dc3545;cursor:pointer' class='fa fa-lock' aria-hidden='true'></i></a>";
            }
        }

        [DoNotShow]
        public bool IsVerified { get; set; }

        public string EditCommand { get { return "loadEditUserDialog(\"" + Id + "\")"; } }
    }

    public class SellerViewModelList : BaseViewModel
    {
        [Display(Name = "UserName", ResourceType = typeof(UserResource))]
        public string UserName { get; set; }

        [Display(Name = "Mobile", ResourceType = typeof(UserResource))]
        public string Mobile { get; set; }

        [Display(Name = "Email", ResourceType = typeof(UserResource))]
        public string Email { get; set; }

        [Display(Name = "SellerType", ResourceType = typeof(UserResource))]
        public SellerType SellerType { get; set; }

        [Display(Name = "Detail", ResourceType = typeof(UserResource))]
        public string Detail { get { return "<a onclick='loadSellerDetailDialog(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>"; } }
    }
}
