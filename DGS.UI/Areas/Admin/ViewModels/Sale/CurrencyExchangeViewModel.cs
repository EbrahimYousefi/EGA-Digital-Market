using AutoMapper;
using DGS.Core.DomainModels.Sale;
using DGS.Resource.Resource.Admin.Sale.CurrencyExchange;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Sale
{
    public class CurrencyExchangeViewModel : BaseViewModel
    {
        [Display(Name = "FromCurrency", ResourceType = typeof(CurrencyExchangeResource))]
        [Required(ErrorMessageResourceType = typeof(CurrencyExchangeResource), ErrorMessageResourceName = "FromCurrencyRequired")]
        public Currency FromCurrency { get; set; }

        [Display(Name = "ToCurrency", ResourceType = typeof(CurrencyExchangeResource))]
        [Required(ErrorMessageResourceType = typeof(CurrencyExchangeResource), ErrorMessageResourceName = "ToCurrencyRequired")]
        public Currency? ToCurrency { get; set; }
        public IEnumerable<SelectListItem> CurrencyList { get; set; }

        [Display(Name = "Rate", ResourceType = typeof(CurrencyExchangeResource))]
        [Required(ErrorMessageResourceType = typeof(CurrencyExchangeResource), ErrorMessageResourceName = "RateRequired")]
        public float Rate { get { return AmountTo / AmountFrom; } }

        [Display(Name = "AmountFrom", ResourceType = typeof(CurrencyExchangeResource))]
        [Required(ErrorMessageResourceType = typeof(CurrencyExchangeResource), ErrorMessageResourceName = "AmountFromRequired")]
        public float AmountFrom { get; set; }

        [Display(Name = "AmountTo", ResourceType = typeof(CurrencyExchangeResource))]
        [Required(ErrorMessageResourceType = typeof(CurrencyExchangeResource), ErrorMessageResourceName = "AmountToRequired")]
        public float AmountTo { get; set; }
        public bool IsEdit { get; set; }
    }
    public class CurrencyExchangeViewModelList : BaseViewModel
    {
        [Display(Name = "FromCurrency", ResourceType = typeof(CurrencyExchangeResource))]
        public Currency FromCurrency { get; set; }

        [Display(Name = "ToCurrency", ResourceType = typeof(CurrencyExchangeResource))]
        public Currency ToCurrency { get; set; }

        [Display(Name = "Rate", ResourceType = typeof(CurrencyExchangeResource))]
        public float Rate { get; set; }
        public string EditCommand { get { return "loadEditCurrencyExchangeDialog(\"" + Id + "\")"; } }
    }
}
