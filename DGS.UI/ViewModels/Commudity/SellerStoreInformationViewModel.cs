using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels.Commudity
{
    public class SellerStoreInformationViewModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public int Code { get; set; }
        public int NumberOfProduct { get; set; }
        public int TotalSale { get; set; }
        public int CommentPositiveRate { get; set; }
        public int CommentPositiveCount { get; set; }
        public int CommentNegativeCount { get; set; }
        public string EnglishName { get; set; }
        public string FamilyName { get; set; }
        public string Nationality { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Street { get; set; }
        public string CompanyPhone { get; set; }
        public string CompanyName { get; set; }
        public DocumentViewModel ProfileImage { get; set; }
    }
}
