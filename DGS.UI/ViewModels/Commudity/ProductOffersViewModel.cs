using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Review;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class ProductOffersViewModel : BaseViewModel
    {
        public ProductOffersViewModel()
        {
            Comments = new List<CommentViewModel>();
        }

        public string Title { get; set; }
        public string EnglishDescription { get; set; }
        public string KurdishDescription { get; set; }
        public string ArabicDescription { get; set; }
        public string RussianDescription { get; set; }
        public float Price { get; set; }
        public float DiscountPrice { get; set; }
        public float FinalPrice { get; set; }
        public int Stock { get; set; }
        public Guid ProductId { get; set; }
        public Guid UserId { get; set; }
        public Currency Currency { get; set; }
        public int Code { get; set; }
        public int UserCode { get; set; }
        public string UserName { get; set; }
        public string ProductEnglishTitle { get; set; }
        public int SaleCount { get; set; }
        public int CommentPositiveCount { get; set; }
        public int CommentPositiveRate { get; set; }
        public int CommentNegativeCount { get; set; }
        public float PriceDiscountRate { get; set; }
        public bool IsSeller { get; set; }
        public bool IsInPersonPayment { get; set; }
        public int NumberofRefunds { get; set; }
        public ProductUserType ProductUserType { get; set; }
        public string EnglishVariableItemName { get; set; }
        public string KurdishVariableItemName { get; set; }
        public string ArabicVariableItemName { get; set; }
        public string RussianVariableItemName { get; set; }
        public string VariableUnitName { get; set; }
        public int? VariableItemUnit { get; set; }
        public int? VariableMinimumPurchase { get; set; }
        public int? VariableMaximumPurchase { get; set; }
        public VariableProductRestrictions? VariableProductRestrictions { get; set; }
        public bool? VariableAllowIntegerValues { get; set; }
        public bool? IsUnlimited { get; set; }
        public string VariablePriceProductUnitValue { get; set; }
        public bool InCart { get; set; }
        public int PreviousCartQuantity { get; set; }

        public List<CommentViewModel> Comments { get; set; }
        public DocumentViewModel ProfileImage { get; set; }
    }
}
