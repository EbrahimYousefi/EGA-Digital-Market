using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Commudity
{
    public class ProductUserParametersViewModel
    {
        public ProductUserParametersViewModel()
        {
            Items = new List<ProductUserParametersItemsViewModel>();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public string KurdishName { get; set; }
        public string KurdishComment { get; set; }
        public string ArabicName { get; set; }
        public string ArabicComment { get; set; }
        public string RussianName { get; set; }
        public string RussianComment { get; set; }
        public int Index { get; set; }
        public bool IsRequired { get; set; }
        public string Type { get; set; }
        public string EnteredValue  { get; set; }
        public List<ProductUserParametersItemsViewModel> Items { get; set; }
    }

    public class ProductUserParametersItemsViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Text { get; set; }
        public string MinusPlus { get; set; }
        public string SumPercentage { get; set; }
        public string PriceModifier { get; set; }
        public bool IsDefault { get; set; }
        public string ParentId { get; set; }
        public float FinalValue { get; set; }
        public bool IsSelectedByUser { get; set; }
    }
}
