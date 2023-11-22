using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Balance;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Balance
{
    public class WalletViewModel : BaseViewModel
    {
        [Display(Name = "Price", ResourceType = typeof(BalanceResource))]
        [Required]
        [Range(5, 1000, ErrorMessageResourceType = typeof(BalanceResource), ErrorMessageResourceName = "PriceRange")]
        public float Price { get; set; }
        public IEnumerable<SelectListItem> PriceList { get; set; }

        [Display(Name = "NumbersOfGenerate", ResourceType = typeof(BalanceResource))]
        [Required]
        [Range(1, 100, ErrorMessageResourceType = typeof(BalanceResource), ErrorMessageResourceName = "NumbersOfGenerateRange")]
        public int NumbersOfGenerate { get; set; }

        [Display(Name = "Countries", ResourceType = typeof(BalanceResource))]
        public List<Guid> CountryIdList { get; set; }

        public IEnumerable<SelectListItem> CountryList { get; set; }

        public int Code { get; set; }
        public Guid CreatorId { get; set; }
        public bool IsEdit { get; set; }
    }

    public class WalletViewModelList : BaseViewModel
    {
        [Display(Name = "Operations", ResourceType = typeof(BalanceResource))]
        public string Operations
        {
            get
            {
                if (CurrentUserType == UserType.Admin && IsApproved == false)
                {
                    return "<button onclick='enableWallet(\"" + Id + "\")' style='color: white' type='button' class='btn btn-bg-primary font-weight-bold'>" + Resource.Resource.Admin.BaseResource.Approval + "</button>";
                }
                else
                {
                    return "";
                }
            }
        }

        [Display(Name = "Code", ResourceType = typeof(BalanceResource))]
        public int Code { get; set; }

        [Display(Name = "Creator", ResourceType = typeof(BalanceResource))]
        public string Creator
        {
            get
            {
                if (UserUserType == CurrentUserType)
                {
                    return Resource.Resource.Admin.BaseResource.ByYou;
                }
                else
                {
                    return UserEmail;
                }
            }
        }

        [Display(Name = "Price", ResourceType = typeof(BalanceResource))]
        public float Price { get; set; }

        [Display(Name = "EnableStatus", ResourceType = typeof(BalanceResource))]
        public string EnableStatus
        {
            get
            {
                if (IsApproved == false)
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.WaitingForApproval + "</span>";
                }
                else
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.Approved + "</span>";
                }
            }
        }

        [Display(Name = "Details", ResourceType = typeof(BalanceResource))]
        public string Details
        {
            get
            {
                return "<a onclick='loadWalletCodes(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>";
            }
        }

        public string EditCommand { get { return "loadEditWalletDialog(\"" + Id + "\")"; } }

        [DoNotShow]
        public bool IsApproved { get; set; }

        [DoNotShow]
        public string UserEmail { get; set; }

        [DoNotShow]
        public UserType UserUserType { get; set; }

        [DoNotShow]
        public UserType CurrentUserType { get; set; }

        [DoNotShow]
        public DateTime CreatedDate { get; set; }
    }
}
