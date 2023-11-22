using Agrin2.Entities;
using System.ComponentModel.DataAnnotations;

namespace DGS.Core.DomainModels.Sale
{
    public class CurrencyExchange : BaseEntity
    {
        public Currency FromCurrency { get; set; }
        public Currency ToCurrency { get; set; }
        public float AmountFrom { get; set; }
        public float AmountTo { get; set; }
        public float Rate { get; set; }
    }

    public enum Currency
    {
        [Display(Name = "USD")]
        USD,
        [Display(Name = "IQD")]
        IQD,
        [Display(Name = "EUR")]
        EUR,
        [Display(Name = "RUB")]
        RUB,
        [Display(Name = "GBP")]
        GBP,
        [Display(Name = "INR")]
        INR,
        [Display(Name = "TL")]
        TL,
        [Display(Name = "AED")]
        AED,
        [Display(Name = "SAR")]
        SAR,
        [Display(Name = "KWD")]
        KWD
    }
}
