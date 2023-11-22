using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.ViewModels.Commudity;
using DGS.UI.ViewModels.Sale;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.EntityHelper
{
    public interface IEntityHelper
    {
        SaleCurrencyExchangeViewModel CurrencyExchange(Currency from, Currency to);
        Currency GetCurrencyByString(string currency);
        string GetCookiesValue(HttpContext context, string cookieName);
        bool IsFavorite(string favoriteCookieValue, string productCode);
        Document GetProductDocument(Guid relatedId, DocumentType documentType);
        void GetPlatformoIcon(ProductShowViewModel currentProduct);
        void GetPlatformoIcon(ProductDetailViewModel currentProduct);
        IEnumerable<Category> GetProductCategories(Guid productId);
        string GetAllCategoryTitle(IEnumerable<Category> categories);
        int GetSaleCount(Guid productUserId);
        string GetUserName(Guid userId);
        void GetBestOffer(ProductShowViewModel currentProduct, string currencyCookieValue, Guid? userId = null);
        void GetBestOffer(FirstOfferViewModel currentProduct, string currencyCookieValue);
        IEnumerable<ProductOffersViewModel> GetProductUserList(Guid productId, Guid? userId = null);
        void SetOffersPriceDiscount(ProductOffersViewModel productOffersItem, string currencyCookieValue);
        float ConvertFloatValueToTwoDigit(float value);
        public void CheckInPersonPayment(ProductDetailCartViewModel productItem);
        List<FinalOrederViewModel> GetAllOrders();
        public List<string> GetUserRoles(Guid userId);
        public List<Guid> GetUserIdByRoleTitle(string roleTitle);
        public void UploadGalleryDocument(MultiFileUploadViewModel attachments, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.ProductGalleryImage);
        public void UploadDefaultDocument(FileUploadViewModel defaultImage, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.ProductCoverImage);
        public void UpdateGalleryDocument(MultiFileUploadViewModel attachments, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.ProductGalleryImage);
        public void UpdateDefaultDocument(FileUploadViewModel defaultImage, Guid relatedId, int code, string entityName, DocumentType documentType = DocumentType.ProductCoverImage);
        public List<DocumentViewModel> GetDocumentList(string entityName, Guid relatedId, DocumentType documentType);
        public DocumentViewModel GetCoverImage(string entityName, Guid relatedId, DocumentType documentType);
        public void DeleteAllDocuments(Guid relatedId, int code, string entityName);
        public bool CheckUserInStoreBlackList(Guid userId, Guid productUserId);
        public void UpdateSiteMap(HttpContext httpContext);
        public void UpdateSectionSiteMap();
        public void UpdatePanelSearch();
        public void UpdateCategorySiteMap();
        Task<bool> GetSiteStatus();
        public string GetCurrentCulture();
        public string RemoveHTMLTags(string html);
        public string RemoveStyleAttribute(string html);
        public int GetCurrntProductUserStock(Guid productUserId);
        public string GetStaticFileVersion();
        public void SendFinalPayEmail(Order order, Payment payment, List<GeneralOrderViewModel> generalOrderList, HttpContext httpContext);
        public DateTime ConvertUtcToLocalDateTime(DateTime utcDateTime);
    }
}