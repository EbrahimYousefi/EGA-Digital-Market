using Agrin2.Helper.UIHelper.Attributes;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Commudity.AdminProductUser;
using DGS.Resource.Resource.Admin.Commudity.SellerProductUser;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class AdminProductUserViewModel : BaseViewModel
    {
        [Display(Name = "EnglishTitle", ResourceType = typeof(AdminProductUserResource))]
        public string ProductEnglishTitle { get; set; }

        [Display(Name = "EnglishDescription", ResourceType = typeof(AdminProductUserResource))]
        [Required(ErrorMessageResourceType = typeof(AdminProductUserResource), ErrorMessageResourceName = "EnglishDescriptionRequired")]
        public string EnglishDescription { get; set; }

        [Display(Name = "KurdishDescription", ResourceType = typeof(AdminProductUserResource))]
        public string KurdishDescription { get; set; }

        [Display(Name = "ArabicDescription", ResourceType = typeof(AdminProductUserResource))]
        public string ArabicDescription { get; set; }

        [Display(Name = "RussianDescription", ResourceType = typeof(AdminProductUserResource))]
        public string RussianDescription { get; set; }

        [Display(Name = "Price", ResourceType = typeof(AdminProductUserResource))]
        [Required(ErrorMessageResourceType = typeof(AdminProductUserResource), ErrorMessageResourceName = "PriceRequired")]
        [Range(0, float.MaxValue, ErrorMessageResourceType = typeof(AdminProductUserResource), ErrorMessageResourceName = "PriceRange")]
        public float Price { get; set; }

        [Display(Name = "ProductId", ResourceType = typeof(AdminProductUserResource))]
        [Required(ErrorMessageResourceType = typeof(AdminProductUserResource), ErrorMessageResourceName = "ProductIdRequired")]
        public Guid ProductId { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(AdminProductUserResource))]
        public Currency Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        [Display(Name = "Status", ResourceType = typeof(AdminProductUserResource))]
        public Status Status { get; set; }

        [Display(Name = "EndEditTime", ResourceType = typeof(AdminProductUserResource))]
        public DateTime? EndEditTime { get; set; }

        [Display(Name = "InstructionsOfUse", ResourceType = typeof(AdminProductUserResource))]
        public string InstructionsOfUse { get; set; }

        [Display(Name = "DeliveryTime", ResourceType = typeof(AdminProductUserResource))]
        public int? DeliveryTime { get; set; }

        [UIHint("MultiFileUpload")]
        [Display(Name = "Attachments", ResourceType = typeof(AdminProductUserResource))]
        public MultiFileUploadViewModel Attachments { get; set; }

        [UIHint("AdminProductKeysMultiFileUpload")]
        [Display(Name = "ProductKeyFiles", ResourceType = typeof(AdminProductUserResource))]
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

        public List<ProductUserParametersViewModel> ProductUserParameters { get; set; }
        public bool HasParameters { get; set; }

        public Status CurrentStatus { get; set; }
        public int Code { get; set; }
        public ProductType? ProductType { get; set; }
        public int Stock { get; set; }
        public bool IsEdit { get; set; }
        public Guid UserId { get; set; }
        public Guid? ProfitRangeId { get; set; }
        public bool HasOrder { get; set; }
        public ProductUserType ProductUserType { get; set; }
        public VariableProductRestrictions VariableProductRestrictions { get; set; }
        public bool VariableAllowIntegerValues { get; set; }
        public bool IsUnlimited { get; set; }
        public bool HasKey { get; set; }

        public IEnumerable<SelectListItem> ItemUnitList { get; set; }
    }

    public class AdminProductUserViewModelList : BaseViewModel
    {
        [Display(Name = "Title", ResourceType = typeof(AdminProductUserResource))]
        public string ProductEnglishTitle { get; set; }

        [Display(Name = "UserEmail", ResourceType = typeof(AdminProductUserResource))]
        public string UserEmail { get; set; }

        [Display(Name = "Price", ResourceType = typeof(AdminProductUserResource))]
        public float Price { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(AdminProductUserResource))]
        public Currency Currency { get; set; }

        [Display(Name = "CurrentStatus", ResourceType = typeof(AdminProductUserResource))]
        public Status CurrentStatus { get; set; }
        public string EditCommand { get { return "loadAdminEditProductUserDialog(\"" + Id + "\")"; } }

        [DoNotShow]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Status", ResourceType = typeof(AdminProductUserResource))]
        public string Detail { get { return "<a onclick='adminProductUserDetail(\"" + Id + "\")'><i style='color:#3699FF;cursor:pointer' class='fas fa-bell'></i></a>"; } }

    }
}
