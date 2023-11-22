using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Product;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductViewModel : BaseViewModel
    {
        public ProductViewModel()
        {
            CategoryIdList = new List<Guid>();
            LanguageTagIdList = new List<Guid>();
            AvailableOnTagIdList = new List<Guid>();
            CountryIdList = new List<Guid>();
        }

        [Display(Name = "EnglishTitle", ResourceType = typeof(ProductResource))]
        [Required(ErrorMessageResourceType = typeof(ProductResource), ErrorMessageResourceName = "EnglishTitleRequired")]
        public string EnglishTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(ProductResource))]
        public string KurdishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(ProductResource))]
        public string ArabicTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(ProductResource))]
        public string RussianTitle { get; set; }

        [Display(Name = "EnglishDescription", ResourceType = typeof(ProductResource))]
        [Required]
        public string EnglishDescription { get; set; }

        [Display(Name = "ArabicDescription", ResourceType = typeof(ProductResource))]
        public string ArabicDescription { get; set; }

        [Display(Name = "KurdishDescription", ResourceType = typeof(ProductResource))]
        public string KurdishDescription { get; set; }

        [Display(Name = "RussianDescription", ResourceType = typeof(ProductResource))]
        public string RussianDescription { get; set; }

        [Display(Name = "SystemRequirement", ResourceType = typeof(ProductResource))]
        public string SystemRequirement { get; set; }

        [Display(Name = "MacSystemRequirement", ResourceType = typeof(ProductResource))]
        public string MacSystemRequirement { get; set; }

        [Display(Name = "LinuxSystemRequirement", ResourceType = typeof(ProductResource))]
        public string LinuxSystemRequirement { get; set; }

        [Display(Name = "Publisher", ResourceType = typeof(ProductResource))]
        public string Publisher { get; set; }

        [Display(Name = "TextWarningTitle", ResourceType = typeof(ProductResource))]
        public string TextWarningTitle { get; set; }

        [Display(Name = "TextWarningMessage", ResourceType = typeof(ProductResource))]
        public string TextWarningMessage { get; set; }

        [Display(Name = "Date", ResourceType = typeof(ProductResource))]
        public DateTime? Date { get; set; }

        [Display(Name = "IsPreorder", ResourceType = typeof(ProductResource))]
        public bool IsPreorder { get; set; }

        [Display(Name = "ReleaseDate", ResourceType = typeof(ProductResource))]
        public string ReleaseDate { get; set; }
        public DateTime? CreatedDate { get; set; }

        [Display(Name = "Developer", ResourceType = typeof(ProductResource))]
        public string Developer { get; set; }

        [Display(Name = "Categories", ResourceType = typeof(ProductResource))]
        public IEnumerable<SelectListItem> CategoryList { get; set; }

        [Display(Name = "Platforms", ResourceType = typeof(ProductResource))]
        public IEnumerable<SelectListItem> PlatformTagList { get; set; }

        [Display(Name = "Languages", ResourceType = typeof(ProductResource))]
        public IEnumerable<SelectListItem> LanguageTagList { get; set; }

        [Display(Name = "AvailableOn", ResourceType = typeof(ProductResource))]
        public IEnumerable<SelectListItem> AvailableOnTagList { get; set; }

        [Display(Name = "CountriesRestrictions", ResourceType = typeof(ProductResource))]
        public IEnumerable<SelectListItem> CountryList { get; set; }

        [UIHint("MultiFileUpload")]
        [Display(Name = "Attachments", ResourceType = typeof(ProductResource))]
        public MultiFileUploadViewModel Attachments { get; set; }

        [UIHint("SingleFileUpload")]
        [Display(Name = "DefaultImage", ResourceType = typeof(ProductResource))]
        public FileUploadViewModel DefaultImage { get; set; }

        [Display(Name = "ProductType", ResourceType = typeof(ProductResource))]
        [Required]
        public ProductType? ProductType { get; set; }

        [Display(Name = "WithdrawalTime", ResourceType = typeof(ProductResource))]
        [Required]
        public int? WithdrawalTime { get; set; }

        [Display(Name = "YoutubeLink", ResourceType = typeof(ProductResource))]
        public string YoutubeLink { get; set; }

        public IEnumerable<SelectListItem> ProductTypeList { get; set; }
        public UserType UserType { get; set; }
        public bool IsEdit { get; set; }
        public bool IsPrivate { get; set; }
        public bool CurrentIsPrivate { get; set; }
        public bool IsPublic { get; set; }
        public Status CurrentStatus { get; set; }
        public int Code { get; set; }
        public int CurrentCode { get; set; }
        public bool IsYou { get; set; }
        public string CreatorEmail { get; set; }

        [Required]
        public List<Guid> CategoryIdList { get; set; }
        public List<Guid> LanguageTagIdList { get; set; }
        public List<Guid> AvailableOnTagIdList { get; set; }
        public List<Guid> CountryIdList { get; set; }
        public Guid PlatformTagId { get; set; }
        public bool IsDeleted { get; set; }
        public bool BySeller { get; set; }
    }

    public class ProductViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(ProductResource))]
        public string EnglishTitle { get; set; }

        //[Display(Name = "ArabicTitle", ResourceType = typeof(ProductResource))]
        //public string ArabicTitle { get; set; }

        //[Display(Name = "KurdishTitle", ResourceType = typeof(ProductResource))]
        //public string KurdishTitle { get; set; }

        //[Display(Name = "RussianTitle", ResourceType = typeof(ProductResource))]
        //public string RussianTitle { get; set; }

        //[Display(Name = "Developer", ResourceType = typeof(ProductResource))]
        //public string Developer { get; set; }

        [Display(Name = "Status", ResourceType = typeof(ProductResource))]
        public Status Status { get; set; }

        [DoNotShow]
        public int Code { get; set; }

        [DoNotShow]
        public bool IsDeleted { get; set; }

        [DoNotShow]
        public bool IsPrivate { get; set; }

        [DoNotShow]
        public UserType UserType { get; set; }

        [Display(Name = "Enable", ResourceType = typeof(ProductResource))]
        public string Enable
        {
            get
            {
                if (!IsDeleted)
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.Enable + "</span>";
                }
                else
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.Disable + "</span>";
                }
            }
        }

        [Display(Name = "PrivatePublic", ResourceType = typeof(BaseResource))]
        public string Private
        {
            get
            {
                if (!IsPrivate)
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.Public + "</span>";
                }
                else
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.Private + "</span>";
                }
            }
        }

        [Display(Name = "ProdcutWithdrawalTime", ResourceType = typeof(ProductResource))]
        public int WithdrawalTime { get; set; }

        [Display(Name = "WithdrawalTime", ResourceType = typeof(ProductResource))]
        public string SetWithdrawalTime
        {
            get
            {
                return "<a onclick='setProductWithdrawalTime(\"" + Id + "\")'><i style='color:#6f42c1;cursor:pointer' class='fa fa-clock' aria-hidden='true'></i></a>";
            }
        }

        [Display(Name = "ProfitRangeValue", ResourceType = typeof(ProductResource))]
        public string ProfitRangeValue { get; set; }

        [Display(Name = "ProductProfitRange", ResourceType = typeof(ProductResource))]
        public string ProductProfitRange
        {
            get
            {
                return "<a onclick='seeProductProfitRange(\"" + Id + "\")'><i style='color:#28a745;cursor:pointer' class='fa fa-money-bill-alt' aria-hidden='true'></i></a>";
            }
        }

        [Display(Name = "Detail", ResourceType = typeof(ProductResource))]
        public string Detail
        {
            get
            {
                string title = EnglishTitle;

                title = Regex.Replace(title, @"[^\w\d]", "-").ToUpper();
                title = Regex.Replace(title, @"\-+", "-");

                if (Status == Status.Accepted)
                    return "<a onclick='viewProductOnPage(\"" + title + "\",\"" + Code + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>";
                else
                    return "";
            }
        }

        public string EditCommand { get { return "loadEditProductDialog(\"" + Id + "\")"; } }
    }

    public class SellerProductViewModelList : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(ProductResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "ArabicTitle", ResourceType = typeof(ProductResource))]
        public string ArabicTitle { get; set; }

        [Display(Name = "KurdishTitle", ResourceType = typeof(ProductResource))]
        public string KurdishTitle { get; set; }

        [Display(Name = "RussianTitle", ResourceType = typeof(ProductResource))]
        public string RussianTitle { get; set; }

        [Display(Name = "Developer", ResourceType = typeof(ProductResource))]
        public string Developer { get; set; }

        [Display(Name = "Status", ResourceType = typeof(ProductResource))]
        public Status Status { get; set; }

        [DoNotShow]
        public int Code { get; set; }

        [DoNotShow]
        public bool IsDeleted { get; set; }

        [DoNotShow]
        public bool IsPrivate { get; set; }

        [DoNotShow]
        public UserType UserType { get; set; }

        [Display(Name = "Enable", ResourceType = typeof(ProductResource))]
        public string Enable
        {
            get
            {
                if (!IsDeleted)
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.Enable + "</span>";
                }
                else
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.Disable + "</span>";
                }
            }
        }

        [Display(Name = "PrivatePublic", ResourceType = typeof(BaseResource))]
        public string Private
        {
            get
            {
                if (!IsPrivate)
                {
                    return "<span class='badge badge-success'>" + DGS.Resource.Resource.Admin.BaseResource.Public + "</span>";
                }
                else
                {
                    return "<span class='badge badge-danger'>" + DGS.Resource.Resource.Admin.BaseResource.Private + "</span>";
                }
            }
        }

        [Display(Name = "Detail", ResourceType = typeof(ProductResource))]
        public string Detail
        {
            get
            {
                if (Status == Status.Accepted)
                {
                    string title = EnglishTitle;

                    title = Regex.Replace(title, @"[^\w\d]", "-").ToUpper();
                    title = Regex.Replace(title, @"\-+", "-");

                    return "<a onclick='viewProductOnPage(\"" + title + "\",\"" + Code + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-eye' aria-hidden='true'></i></a>";
                }
                else
                    return "";
            }
        }

        [Display(Name = "GenerateLink", ResourceType = typeof(BaseResource))]
        public string Link
        {
            get
            {
                if (IsPrivate == true && UserType == UserType.Seller)
                    return "<a onclick='copyProductLink(\"" + EnglishTitle.Replace(' ', '-') + "\",\"" + Code + "\")'><i style='color:#3699FF;cursor:pointer' class='fa fa-clone' aria-hidden='true'></i></a>";
                else
                    return "";
            }
        }

        public string EditCommand { get { return "loadEditProductDialog(\"" + Id + "\")"; } }
    }
}
