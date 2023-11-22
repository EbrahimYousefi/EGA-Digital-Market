using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class FirstOfferViewModel
    {
        public FirstOfferViewModel()
        {
            ProductOffer = new ProductOffersViewModel();
        }

        public Guid ProductId { get; set; }
        public string ProductTitle { get; set; }
        public ProductOffersViewModel ProductOffer { get; set; }
    }
}
