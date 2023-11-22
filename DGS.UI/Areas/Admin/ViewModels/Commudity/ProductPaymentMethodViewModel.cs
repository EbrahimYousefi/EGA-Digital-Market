using Agrin2.Helper.UIHelper.Attributes;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductPaymentMethodViewModel : BaseViewModel
    {
        public ProductPaymentMethodViewModel()
        {
            PaymentMethodIds = new List<Guid>();
        }

        public Guid ProductId { get; set; }

        [Required]
        public List<Guid> PaymentMethodIds { get; set; }

        [Display(Name = "SelectProduct", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public IEnumerable<SelectListItem> ProductList { get; set; }

        [Display(Name = "SelectPaymentMethod", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public IEnumerable<SelectListItem> PaymentMethodList { get; set; }

        public bool IsEdit { get; set; }
        public Guid CurrentProductId { get; set; }
    }

    public class ProductPaymentMethodViewModelList : BaseViewModel
    {
        [DoNotShow]
        public Guid ProductId { get; set; }

        [Display(Name = "Product", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public string ProductEnglishTitle { get; set; }

        [Display(Name = "PaymentMethod", ResourceType = typeof(DGS.Resource.Resource.Admin.BaseResource))]
        public string PaymentMethodTitle { get; set; }

        public string EditCommand { get { return "loadEditProductPaymentMethodDialog(\"" + Id + "\")"; } }
    }
}
