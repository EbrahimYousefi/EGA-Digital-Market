using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class ProductShowViewModel
    {
        public Guid Id { get; set; }
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public int Code { get; set; }
        public int PlatformIconCode { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public bool IsPreorder { get; set; }
        public bool IsFavorite { get; set; }
        public string CategoryTitle { get; set; }
        public string PlatformIconName { get; set; }
        public string CoverName { get; set; }
        public DocumentViewModel Document { get; set; }
        public DocumentViewModel PlatformIcon { get; set; }
        public ProductOffersViewModel ProductOffers { get; set; }
    }
}
