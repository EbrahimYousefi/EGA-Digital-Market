using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Resource.Resource.Admin.Sale.Coupon;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class CouponViewModel : BaseViewModel
    {
        public CouponViewModel()
        {
            ProductUserIdList = new List<Guid?>();
        }
        [Display(Name = "FromDate", ResourceType = typeof(CouponResource))]
        [Required(ErrorMessageResourceType = typeof(CouponResource), ErrorMessageResourceName = "FromDateRequired")]
        public DateTime FromDate { get; set; }

        [Display(Name = "ToDate", ResourceType = typeof(CouponResource))]
        public DateTime? ToDate { get; set; }

        [Display(Name = "Rate", ResourceType = typeof(CouponResource))]
        [Required(ErrorMessageResourceType = typeof(CouponResource), ErrorMessageResourceName = "RateRequired")]
        [Range(0.1, 10000, ErrorMessageResourceType = typeof(CouponResource), ErrorMessageResourceName = "RateRange")]
        public float Rate { get; set; }

        [Display(Name = "CouponName", ResourceType = typeof(CouponResource))]
        [Required(ErrorMessageResourceType = typeof(CouponResource), ErrorMessageResourceName = "CouponNameRequired")]
        public string CouponName { get; set; }

        [Display(Name = "CouponCode", ResourceType = typeof(CouponResource))]
        [Required(ErrorMessageResourceType = typeof(CouponResource), ErrorMessageResourceName = "CouponCodeRequired")]
        public string CouponCode { get; set; }

        [Display(Name = "AmountOfUses", ResourceType = typeof(CouponResource))]
        [Required(ErrorMessageResourceType = typeof(CouponResource), ErrorMessageResourceName = "AmountOfUsesRequired")]
        [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(CouponResource), ErrorMessageResourceName = "AmountOfUsesRange")]
        public int AmountOfUses { get; set; }

        [Display(Name = "SpecificUser", ResourceType = typeof(CouponResource))]
        public string SpecificUser { get; set; }

        [Display(Name = "IsSum", ResourceType = typeof(CouponResource))]
        public bool IsSum { get; set; }

        [Display(Name = "IsPercentage", ResourceType = typeof(CouponResource))]
        public bool IsPercentage { get; set; }
        [Required(ErrorMessageResourceType = typeof(CouponResource), ErrorMessageResourceName = "FromDateRequired")]
        public string FromDateStr { get; set; }
        public string ToDateStr { get; set; }

        [Display(Name = "ApplyTo", ResourceType = typeof(CouponResource))]
        [Required(ErrorMessageResourceType = typeof(CouponResource), ErrorMessageResourceName = "ApplyToRequired")]
        public ApplyToCoupon? ApplyTo { get; set; }
        public IEnumerable<SelectListItem> ApplyToList { get; set; }

        [Display(Name = "ProductUserIds", ResourceType = typeof(CouponResource))]
        public List<Guid?> ProductUserIdList { get; set; }
        public IEnumerable<SelectListItem> ProductUserList  { get; set; }

        [Display(Name = "Currency", ResourceType = typeof(CouponResource))]
        [Required]
        public Currency Currency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        [Display(Name = "CouponType", ResourceType = typeof(CouponResource))]
        [Required]
        public CouponType? CouponType { get; set; }
        public IEnumerable<SelectListItem> CouponTypeList { get; set; }

        public Guid UserId { get; set; }
        public UserType UserType { get; set; }
        public bool HasSale { get; set; }
    }

    public class CouponViewModelList : BaseViewModel
    {
        [Display(Name = "FromDate", ResourceType = typeof(CouponResource))]
        public DateTime FromDate { get; set; }

        [Display(Name = "ToDate", ResourceType = typeof(CouponResource))]
        public DateTime? ToDate { get; set; }

        [Display(Name = "Rate", ResourceType = typeof(CouponResource))]
        public float Rate { get; set; }

        [Display(Name = "CouponName", ResourceType = typeof(CouponResource))]
        public string CouponName { get; set; }

        [Display(Name = "CouponCode", ResourceType = typeof(CouponResource))]
        public string CouponCode { get; set; }

        [Display(Name = "AmountOfUses", ResourceType = typeof(CouponResource))]
        public int AmountOfUses { get; set; }

        [Display(Name = "CouponStatus", ResourceType = typeof(CouponResource))]
        public CouponStatus CouponStatus { get; set; }

        public string EditCommand { get { return "loadEditCouponDialog(\"" + Id + "\")"; } }
    }

    public enum CouponStatus
    {
        Active,
        Expired
    }

    public enum ApplyToCoupon
    {
        [Display(Name = "All Products")]
        AllProducts,
        [Display(Name = "Specific Product")]
        SpecificProduct
    }

}
