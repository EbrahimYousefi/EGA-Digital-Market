using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Commudity.SellerProductUser;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class SellerProductUserViewModel : BaseViewModel
    {
        public SellerProductUserViewModel()
        {
            ProductUserParameters = new List<ProductUserParametersViewModel>();
        }

        [Display(Name = "Title", ResourceType = typeof(SellerProductUserResource))]
        public string EnglishTitle { get; set; }

        [Display(Name = "EnglishDescription", ResourceType = typeof(SellerProductUserResource))]
        [Required(ErrorMessageResourceType = typeof(SellerProductUserResource), ErrorMessageResourceName = "EnglishDescriptionRequired")]
        public string EnglishDescription { get; set; }

        [Display(Name = "KurdishDescription", ResourceType = typeof(SellerProductUserResource))]
        public string KurdishDescription { get; set; }

        [Display(Name = "ArabicDescription", ResourceType = typeof(SellerProductUserResource))]
        public string ArabicDescription { get; set; }

        [Display(Name = "RussianDescription", ResourceType = typeof(SellerProductUserResource))]
        public string RussianDescription { get; set; }

        [Display(Name = "Price", ResourceType = typeof(SellerProductUserResource))]
        [Required(ErrorMessageResourceType = typeof(SellerProductUserResource), ErrorMessageResourceName = "PriceRequired")]
        [Range(0, float.MaxValue, ErrorMessageResourceType = typeof(SellerProductUserResource), ErrorMessageResourceName = "PriceRange")]
        public float Price { get; set; }

        [Display(Name = "ProductId", ResourceType = typeof(SellerProductUserResource))]
        [Required(ErrorMessageResourceType = typeof(SellerProductUserResource), ErrorMessageResourceName = "ProductIdRequired")]
        public Guid ProductId { get; set; }
        public IEnumerable<SelectListItem> ProductsList { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(SellerProductUserResource))]
        [Required]
        public Currency? Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        [Display(Name = "OnSalePrice", ResourceType = typeof(SellerProductUserResource))]
        [Range(0, float.MaxValue, ErrorMessageResourceType = typeof(SellerProductUserResource), ErrorMessageResourceName = "OnSalePriceRange")]
        public float? OnSalePrice { get; set; }

        [Display(Name = "ExpireDate", ResourceType = typeof(SellerProductUserResource))]
        public DateTime? ExpireDate { get; set; }

        [Display(Name = "CurrentStatus", ResourceType = typeof(SellerProductUserResource))]
        public Status CurrentStatus { get; set; }

        [Display(Name = "DeliveryTime", ResourceType = typeof(SellerProductUserResource))]
        public int DeliveryTime { get; set; }

        [Display(Name = "InstructionsOfUse", ResourceType = typeof(SellerProductUserResource))]
        public string InstructionsOfUse { get; set; }

        [Display(Name = "KeyFromClipboard", ResourceType = typeof(SellerProductUserResource))]
        public string KeyFromClipboard { get; set; }

        [Display(Name = "Stock", ResourceType = typeof(SellerProductUserResource))]
        public int Stock { get; set; }

        [UIHint("MultiFileUpload")]
        [Display(Name = "Attachments", ResourceType = typeof(SellerProductUserResource))]
        public MultiFileUploadViewModel Attachments { get; set; }

        [Display(Name = "IsCanCouponGenerate", ResourceType = typeof(SellerProductUserResource))]
        public bool IsCanCouponGenerate { get; set; }
        public List<ProductUserKeyViewModel> ProductsKeyList { get; set; }

        [UIHint("KeyFileUpload")]
        [Display(Name = "ProductKeyFileList", ResourceType = typeof(SellerProductUserResource))]
        public FileUploadViewModel ProductKeyFileList { get; set; }

        [UIHint("ProductKeysMultiFileUpload")]
        [Display(Name = "ProductKeyFiles", ResourceType = typeof(SellerProductUserResource))]
        public MultiFileUploadViewModel ProductKeyFiles { get; set; }

        [Display(Name = "EnglishVariableItemName", ResourceType = typeof(SellerProductUserResource))]
        public string EnglishVariableItemName { get; set; }

        [Display(Name = "KurdishVariableItemName", ResourceType = typeof(SellerProductUserResource))]
        public string KurdishVariableItemName { get; set; }

        [Display(Name = "ArabicVariableItemName", ResourceType = typeof(SellerProductUserResource))]
        public string ArabicVariableItemName { get; set; }

        [Display(Name = "RussianVariableItemName", ResourceType = typeof(SellerProductUserResource))]
        public string RussianVariableItemName { get; set; }

        [Display(Name = "VariableUnitName", ResourceType = typeof(SellerProductUserResource))]
        public string VariableUnitName { get; set; }

        [Display(Name = "VariableItemUnit", ResourceType = typeof(SellerProductUserResource))]
        public int VariableItemUnit { get; set; }

        [Display(Name = "VariableMinimumPurchase", ResourceType = typeof(SellerProductUserResource))]
        public int VariableMinimumPurchase { get; set; }

        [Display(Name = "VariableMaximumPurchase", ResourceType = typeof(SellerProductUserResource))]
        public int VariableMaximumPurchase { get; set; }

        public IEnumerable<SelectListItem> ItemUnitList { get; set; }
        public List<ProductUserParametersViewModel> ProductUserParameters { get; set; }

        public ProductUserType ProductUserType { get; set; }
        public VariableProductRestrictions? VariableProductRestrictions { get; set; }
        public bool VariableAllowIntegerValues { get; set; }
        public bool IsUnlimited { get; set; }
        public Guid UserId { get; set; }
        public int Code { get; set; }
        public bool IsOnSale { get; set; }
        public bool IsCanEdit { get; set; }
        public bool IsEdit { get; set; }
        public Guid? ProfitRangeId { get; set; }
        public bool HasOrder { get; set; }
        public bool HasProductUserKeys { get; set; }
        public bool HasKey { get; set; }
        public string ParametersValue { get; set; }
        public bool HasParameters { get; set; }
        public bool IsPreOrderProduct { get; set; }
        public int NumOfKeyMustBeAdded { get; set; }
    }

    public class SellerProductUserViewModelList : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(SellerProductUserResource))]
        public string ProductEnglishTitle { get; set; }

        [Display(Name = "Price", ResourceType = typeof(SellerProductUserResource))]
        public float Price { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(SellerProductUserResource))]
        public Currency Currency { get; set; }

        [Display(Name = "CurrentStatus", ResourceType = typeof(SellerProductUserResource))]
        public Status CurrentStatus { get; set; }
        public string EditCommand { get { return "loadEditProductUserDialog(\"" + Id + "\")"; } }

        [Display(Name = "Status", ResourceType = typeof(SellerProductUserResource))]
        public string Detail { get { return "<a onclick='sellerProductUserDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-bell'></i></a>"; } }
    }
}
