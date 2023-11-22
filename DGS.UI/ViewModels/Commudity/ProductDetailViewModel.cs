using DGS.Core.DomainModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class ProductDetailViewModel
    {
        public ProductDetailViewModel()
        {
            GalleryDocumentList = new List<DocumentViewModel>();
            AvailableOnTagList = new List<AvailableOnTagViewModel>();
            CategoryEnglishTitle = new List<string>();
            LanguagesTagEnglishTitle = new List<string>();
        }

        public Guid Id { get; set; }
        public string EnglishTitle { get; set; }
        public string ArabicTitle { get; set; }
        public string KurdishTitle { get; set; }
        public string RussianTitle { get; set; }
        public string EnglishDescription { get; set; }
        public string ArabicDescription { get; set; }
        public string KurdishDescription { get; set; }
        public string RussianDescription { get; set; }
        public string SystemRequirement { get; set; }
        public string MacSystemRequirement { get; set; }
        public string LinuxSystemRequirement { get; set; }
        public string TextWarningTitle { get; set; }
        public string TextWarningMessage { get; set; }
        public string Publisher { get; set; }
        public string Developer { get; set; }
        public int Code { get; set; }
        public bool IsPreorder { get; set; }
        public ProductType ProductType { get; set; }
        public DateTime? Date { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string CategoryTitle { get; set; }
        public int PlatformIconCode { get; set; }
        public string PlatformTitle { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsPrivate { get; set; }
        public string SellerUserName { get; set; }
        public bool HasSeller { get; set; }
        public Guid SellerId { get; set; }
        public List<string> LanguagesTagEnglishTitle { get; set; }
        public List<string> CategoryEnglishTitle { get; set; }
        public DocumentViewModel DefaultDocument { get; set; }
        public DocumentViewModel PlatformIcon { get; set; }
        public List<DocumentViewModel> GalleryDocumentList { get; set; }
        public List<AvailableOnTagViewModel> AvailableOnTagList { get; set; }
    }
}
