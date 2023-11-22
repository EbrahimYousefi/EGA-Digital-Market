using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Product;
using DGS.Resource.Resource.Admin.Sale.ProfitRange;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.CategoryHelper;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Commudity
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    public class ProductController : BaseController
    {
        private IProductService _productService;
        private IProductUserService _productUserService;
        private IProfitRangeHistoryService _profitRangeHistoryService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private ICategoryHelper _categoryHelper;
        private ITagService _tagService;
        private IProductTagService _productTagService;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private IProductCategoryService _productCategoryService;
        private IUserService _userService;
        private IOrderItemService _orderItemService;
        private INotificationsService _notificationsService;
        private ICountryService _countryService;
        private IProductCountryService _productCountryService;
        private IProfitRangeService _profitRangeService;
        public IEntityHelper _entityHelper;
        private IYoutubeLinkService _youtubeLinkService;
        private IProductPaymentMethodService _productPaymentMethodService;
        private IUserHub _userHub;
        private IUnitOfWork _uow;
        public ProductController(
            IProductService productService,
            IProductUserService productUserService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IProfitRangeHistoryService profitRangeHistoryService,
            ITagService tagService,
            ICategoryHelper categoryHelper,
            IDocumentHelper documentHelper,
            IProductTagService productTagService,
            IDocumentService documentService,
            IUserService userService,
            IOrderItemService orderItemService,
            INotificationsService notificationsService,
            IHttpContextAccessor httpContextAccessor,
            IProductCategoryService productCategoryService,
            ICountryService countryService,
            IProductCountryService productCountryService,
            IProfitRangeService profitRangeService,
            IEntityHelper entityHelper,
            IYoutubeLinkService youtubeLinkService,
            IProductPaymentMethodService productPaymentMethodService,
            IUserHub userHub,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _productService = productService;
            _productUserService = productUserService;
            _profitRangeHistoryService = profitRangeHistoryService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _tagService = tagService;
            _categoryHelper = categoryHelper;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _productCategoryService = productCategoryService;
            _productTagService = productTagService;
            _userService = userService;
            _orderItemService = orderItemService;
            _notificationsService = notificationsService;
            _entityHelper = entityHelper;
            _countryService = countryService;
            _productCountryService = productCountryService;
            _profitRangeService = profitRangeService;
            _youtubeLinkService = youtubeLinkService;
            _productPaymentMethodService = productPaymentMethodService;
            _userHub = userHub;
            _uow = uow;
        }

        #region Index
        #region Admin Index
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult Index(Guid? categoryId)
        {
            return View(model: categoryId);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public async Task<ActionResult> List(Guid? categoryId, bool isPrivate, int pageNumber = 1, string filterParameters = null, string textSearch = null)
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var productsList = _productService.GetAll().Where(a => a.IsPrivate == isPrivate).OrderByDescending(a => a.CreatedDate).AsQueryable();
            if (categoryId != null && categoryId != Guid.Empty)
            {
                var productCategoriesList = _productCategoryService.GetAll().Where(a => a.CategoryId == categoryId);
                productsList = productsList.Join(productCategoriesList, c => c.Id, c => c.ProductId, (first, second) => first).OrderByDescending(a => a.CreatedDate);
            }

            if (!string.IsNullOrEmpty(textSearch))
                productsList = productTextFilter(textSearch, productsList);

            if (!string.IsNullOrEmpty(filterParameters))
                productsList = productFilter(filterParameters, productsList);

            var pagesCount = await getPagesCount(productsList);
            productsList = productsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<ProductViewModelList>>(productsList);

            result = result.Select(c => { c.UserType = user.UserType; return c; }).ToList();

            result = result.Select(c => { c.ProfitRangeValue = getProductProfitRange(c.Id); return c; }).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<ProductViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }
        #endregion

        #region Seller Index
        [Authorization(Type = AuthorizationType.SellerUser)]
        public IActionResult SellerIndex(Guid? categoryId)
        {
            return View(model: categoryId);
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        public async Task<ActionResult> SellerList(Guid? categoryId, int pageNumber = 1, string filterParameters = null)
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var productsList = _productService.GetAll().Where(a => a.UserId == user.Id);
            if (categoryId != null && categoryId != Guid.Empty)
            {
                var productCategoriesList = _productCategoryService.GetAll().Where(a => a.CategoryId == categoryId);
                productsList = productsList.Join(productCategoriesList, c => c.Id, c => c.ProductId, (first, second) => first).OrderByDescending(a => a.CreatedDate);
            }
            if (!string.IsNullOrEmpty(filterParameters))
            {
                productsList = productTextFilter(filterParameters, productsList);
            }
            var pagesCount = await getPagesCount(productsList);
            productsList = productsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<SellerProductViewModelList>>(productsList);

            result = result.Select(c => { c.UserType = user.UserType; return c; }).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<SellerProductViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }
        #endregion

        private IQueryable<Product> productFilter(string filterParameters, IQueryable<Product> result)
        {
            var filterModel = JsonConvert.DeserializeObject<AdminProductFilterViewModel>(filterParameters);
            if (filterModel != null)
            {
                if (!string.IsNullOrEmpty(filterModel.EnglishTitle))
                    result = result.Where(c => c.EnglishTitle.ToLower().Contains(filterModel.EnglishTitle.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.ArabicTitle))
                    result = result.Where(c => c.ArabicTitle.ToLower().Contains(filterModel.ArabicTitle.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.KurdishTitle))
                    result = result.Where(c => c.KurdishTitle.ToLower().Contains(filterModel.KurdishTitle.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.RussianTitle))
                    result = result.Where(c => c.RussianTitle.ToLower().Contains(filterModel.RussianTitle.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.Developer))
                    result = result.Where(c => c.Developer.ToLower().Contains(filterModel.Developer.ToLower()));
                if (filterModel.FromCreateDate != null && filterModel.ToCreateDate == null)
                    result = result.Where(c => c.CreatedDate >= filterModel.FromCreateDate);
                if (filterModel.ToCreateDate != null && filterModel.FromCreateDate == null)
                    result = result.Where(c => c.CreatedDate <= filterModel.ToCreateDate);
                if (filterModel.ToCreateDate != null && filterModel.FromCreateDate != null)
                    result = result.Where(c => c.CreatedDate <= filterModel.ToCreateDate && c.CreatedDate >= filterModel.FromCreateDate);
                if (!filterModel.Status.Equals(null))
                    result = result.Where(a => a.Status == filterModel.Status);
                if (!filterModel.ProductType.Equals(null))
                    result = result.Where(a => a.ProductType == filterModel.ProductType);
                if (filterModel.CategoryId != null && filterModel.CategoryId != Guid.Empty)
                {
                    var productCategory = _productCategoryService.GetAll().Where(c => c.CategoryId == filterModel.CategoryId);
                    result = result.Join(productCategory, p => p.Id, c => c.ProductId, (first, second) => first);
                }
                if (filterModel.PlatformId != null && filterModel.PlatformId != Guid.Empty)
                {
                    var productTag = _productTagService.GetAll().Where(c => c.TagId == filterModel.PlatformId);
                    result = result.Join(productTag, p => p.Id, c => c.ProductId, (first, second) => first);
                }
                if (filterModel.AvailableOnId != null && filterModel.AvailableOnId != Guid.Empty)
                {
                    var productTag = _productTagService.GetAll().Where(c => c.TagId == filterModel.AvailableOnId);
                    result = result.Join(productTag, p => p.Id, c => c.ProductId, (first, second) => first);
                }
                if (filterModel.LanguageId != null && filterModel.LanguageId != Guid.Empty)
                {
                    var productTag = _productTagService.GetAll().Where(c => c.TagId == filterModel.LanguageId);
                    result = result.Join(productTag, p => p.Id, c => c.ProductId, (first, second) => first);
                }
            }
            return result;
        }

        private static IQueryable<Product> productTextFilter(string textSearch, IQueryable<Product> productsList)
        {
            productsList = productsList.Where(c => c.EnglishTitle.ToLower().Contains(textSearch.ToLower())
                                          || c.KurdishTitle.ToLower().Contains(textSearch.ToLower())
                                          || c.ArabicTitle.ToLower().Contains(textSearch.ToLower())
                                          || c.RussianTitle.ToLower().Contains(textSearch.ToLower())
                                          || c.Developer.ToLower().Contains(textSearch.ToLower()));
            return productsList;
        }

        private async Task<int> getPagesCount(IQueryable<Product> productsList)
        {
            var tagsCount = await productsList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        public async Task<IActionResult> Create(Guid? categoryId)
        {
            var model = new ProductViewModel();
            if (categoryId != null && categoryId != Guid.Empty)
            {
                model.CategoryIdList.Add((Guid)categoryId);
            }

            model.CreatorEmail = "";
            model.Date = null;

            loadProductType(model);
            loadProductCategory(model, false);
            loadProductDocument(model, false);
            loadProductTag(model, false);
            laodCountries(model, false);
            loadUserType(model);
            await setProductCode(model);
            return View(model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        [HttpPost]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (model.UserType == UserType.Seller)
                ModelState.Remove("WithdrawalTime");

            if (ModelState.IsValid)
            {
                if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                    return Json(new { success = false, message = BaseResource.UploadCoverImageIsRequiredMessage });

                model.CreatedDate = DateTime.Now;
                await setProductCode(model);

                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                var kurdishDescription = !string.IsNullOrEmpty(model.KurdishDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.KurdishDescription)).Trim() : model.KurdishDescription;
                var arabicDescription = !string.IsNullOrEmpty(model.ArabicDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.ArabicDescription)).Trim() : model.ArabicDescription;
                var russianDescription = !string.IsNullOrEmpty(model.RussianDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.RussianDescription)).Trim() : model.RussianDescription;

                if (string.IsNullOrEmpty(kurdishDescription))
                    model.KurdishDescription = string.Empty;

                if (string.IsNullOrEmpty(arabicDescription))
                    model.ArabicDescription = string.Empty;

                if (string.IsNullOrEmpty(russianDescription))
                    model.RussianDescription = string.Empty;

                model.EnglishDescription = _entityHelper.RemoveStyleAttribute(model.EnglishDescription);
                model.KurdishDescription = _entityHelper.RemoveStyleAttribute(model.KurdishDescription);
                model.RussianDescription = _entityHelper.RemoveStyleAttribute(model.RussianDescription);
                model.ArabicDescription = _entityHelper.RemoveStyleAttribute(model.ArabicDescription);

                var obj = Mapper.Map<Product>(model);
                obj.IsPublic = true;
                var user = _userService.GetById(CurrentUser.UserId);
                if (user != null)
                {
                    if (model.UserType == UserType.Admin || model.UserType == UserType.SubAdmin)
                        obj.Status = Status.Accepted;
                    else if (model.UserType == UserType.Seller)
                    {
                        obj.Status = Status.Waiting;
                        sendCreateSellerProductNotification(model);
                    }
                    obj.CreatedDate = DateTime.Now;
                    obj.UserId = user.Id;
                }
                else
                    return Json(new { success = false, message = ProductResource.InvalidDate });

                if (string.IsNullOrEmpty(model.ReleaseDate) && model.IsPreorder)
                    return Json(new { success = false, message = ProductResource.EnterReleaseDate });
                if (!string.IsNullOrEmpty(model.ReleaseDate))
                {
                    obj.ReleaseDate = Convert.ToDateTime(model.ReleaseDate);
                    if (obj.ReleaseDate < DateTime.Now)
                        return Json(new { success = false, message = ProductResource.InvalidDate });
                }

                if (model.IsPreorder && model.UserType != UserType.Admin)
                    return Json(new { success = false, message = ProductResource.InvalidDate });

                _productService.Add(obj);
                uploadProductDocument(model);
                uploadProductDefaultDocument(model);
                addProductCategory(model.CategoryIdList, obj.Id);
                addPlatformTag(model.PlatformTagId, obj.Id);
                addProductTag(model.LanguageTagIdList, obj.Id);
                addProductTag(model.AvailableOnTagIdList, obj.Id);
                addProductCountries(model.CountryIdList, obj.Id);
                setYoutubeLink(model);

                _uow.Save();

                if ((user.UserType == UserType.Admin || user.UserType == UserType.SubAdmin) || obj.IsPublic)
                    updateSiteMap();

                return Json(new { success = true, message = ProductResource.ProductSavedSuccessfully });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        public IActionResult Edit(Guid id)
        {
            var obj = _productService.GetById(id);
            if (obj != null)
            {
                var model = Mapper.Map<ProductViewModel>(obj);
                model.UserType = _userService.GetById(CurrentUser.UserId).UserType;
                model.ReleaseDate = Convert.ToDateTime(obj.ReleaseDate).ToShortDateString();
                model.IsEdit = true;
                model.CurrentStatus = obj.Status;
                model.CurrentCode = obj.Code;
                model.CurrentIsPrivate = obj.IsPrivate;

                if (obj.UserId == CurrentUser.UserId)
                    model.IsYou = true;

                var creator = _userService.GetById(obj.UserId);
                model.CreatorEmail = creator.Email;

                if (creator.UserType == UserType.Seller)
                    model.BySeller = true;

                if (obj.ReleaseDate == null)
                    model.ReleaseDate = null;

                loadProductType(model);
                loadProductCategory(model, true);
                loadProductDocument(model, true);
                loadProductTag(model, true);
                laodCountries(model, true);
                loadUserType(model);
                loadYoutubeLinkList(model);
                return View("Create", model);
            }
            else
                return RedirectToAction("Index", "Management", new { Area = "Admin" });
        }

        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        [HttpPost]
        public IActionResult Edit(ProductViewModel model)
        {
            if (model.UserType == UserType.Seller)
                ModelState.Remove("WithdrawalTime");

            if (ModelState.IsValid)
            {
                if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                    return Json(new { success = false, message = BaseResource.UploadCoverImageIsRequiredMessage });

                var existsProduct = _productService.GetAll().Where(a => a.Code == model.Code && a.Code != model.CurrentCode).FirstOrDefault();
                if (existsProduct != null)
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });

                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                var kurdishDescription = !string.IsNullOrEmpty(model.KurdishDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.KurdishDescription)).Trim() : model.KurdishDescription;
                var arabicDescription = !string.IsNullOrEmpty(model.ArabicDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.ArabicDescription)).Trim() : model.ArabicDescription;
                var russianDescription = !string.IsNullOrEmpty(model.RussianDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.RussianDescription)).Trim() : model.RussianDescription;

                if (string.IsNullOrEmpty(kurdishDescription))
                    model.KurdishDescription = string.Empty;

                if (string.IsNullOrEmpty(arabicDescription))
                    model.ArabicDescription = string.Empty;

                if (string.IsNullOrEmpty(russianDescription))
                    model.RussianDescription = string.Empty;

                model.EnglishDescription = _entityHelper.RemoveStyleAttribute(model.EnglishDescription);
                model.KurdishDescription = _entityHelper.RemoveStyleAttribute(model.KurdishDescription);
                model.RussianDescription = _entityHelper.RemoveStyleAttribute(model.RussianDescription);
                model.ArabicDescription = _entityHelper.RemoveStyleAttribute(model.ArabicDescription);

                var obj = _productService.GetById(model.Id);

                var creator = _userService.GetById(obj.UserId);

                if (creator.UserType == UserType.Seller)
                {
                    if (!model.CurrentIsPrivate && model.IsPrivate)
                    {
                        var productUserList = _productUserService.GetAll().Where(a => a.ProductId == obj.Id && a.UserId != obj.UserId && a.CurrentStatus != Status.Rejected);
                        if (productUserList.Any())
                            return Json(new { success = false, message = BaseResource.CannotBePrivateProduct });
                    }
                }

                var user = _userService.GetById(CurrentUser.UserId);

                Mapper.Map(model, obj);

                if (string.IsNullOrEmpty(model.ReleaseDate) && model.IsPreorder)
                    return Json(new { success = false, message = ProductResource.EnterReleaseDate });

                if (model.IsPreorder && model.UserType != UserType.Admin)
                    return Json(new { success = false, message = ProductResource.InvalidDate });

                updateProductCategory(model, obj);
                updateProductDocument(model, obj);
                updateProductDefaultDocument(model);
                updateProductTag(model.AvailableOnTagIdList, obj.Id, TagType.AvailableOn);
                updateProductTag(model.LanguageTagIdList, obj.Id, TagType.Language);
                updatePlatformTag(model.PlatformTagId, obj.Id);
                updateProductCountry(model.CountryIdList, obj.Id);
                updateYoutubeLink(model);

                _uow.Save();

                if (obj.Status == Status.Accepted)
                    updateSiteMap();

                return Json(new { success = true, message = ProductResource.ProductEditedSuccessfully });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]
        public IActionResult AcceptProdut(Guid productId)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null && (user.UserType == UserType.Admin || user.UserType == UserType.SubAdmin))
            {
                var product = _productService.GetById(productId);
                product.Status = Status.Accepted;
                sendAcceptProductNotification(product);
                _uow.Save();
                updateSiteMap();
                return Json(new { success = true, message = ProductResource.ProductEditedSuccessfully });
            }
            else
                return Json(new { success = false, message = ProductResource.InvalidDate });
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]
        public IActionResult RejectProdut(Guid productId)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null && (user.UserType == UserType.Admin || user.UserType == UserType.SubAdmin))
            {
                var product = _productService.GetById(productId);
                product.Status = Status.Rejected;
                sendRejectProductNotification(product);
                _uow.Save();
                updateSiteMap();
                return Json(new { success = true, message = ProductResource.ProductEditedSuccessfully });
            }
            else
                return Json(new { success = false, message = ProductResource.InvalidDate });
        }
        #endregion

        #region Delete
        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _productService.GetById(id);
            deleteAllProductCategory(id);
            deleteAllProductTag(id);
            deleteAllProductCountry(id);
            deleteAllProductYoutubeLink(id);
            deleteAllProductDocuments(id, obj.Code);
            deleteAllProductPaymentMethod(obj.Id);

            var productUser = _productUserService.GetAll().Where(p => p.ProductId == id).AsEnumerable();
            if (productUser.Any())
                return Json(new { success = false, message = ProductResource.ProductDeleteFailed });

            _productService.Delete(obj);

            try
            {
                _uow.Save();
                _documentHelper.DeleteFolder("Product", obj.Code);
                updateSiteMap();
                return Json(new { success = true, message = ProductResource.ProductDeletedSuccessfully });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = ProductResource.ProductDeleteFailed });
            }
        }
        #endregion

        #region Other Function
        protected void loadProductDocument(ProductViewModel model, bool editMode)
        {
            if (editMode)
            {
                var defaultDocument = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductCoverImage).FirstOrDefault();
                if (defaultDocument != null)
                {
                    model.DefaultImage = new FileUploadViewModel(defaultDocument);
                    model.DefaultImage.Base64Content = _documentHelper.ReadBase64Content(model.Code, model.DefaultImage.EntityName, model.DefaultImage.FileName, "Cover");
                }
                else
                    model.DefaultImage = new FileUploadViewModel();

                var documentsList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductGalleryImage).AsEnumerable();
                if (documentsList.Any())
                {
                    model.Attachments = new MultiFileUploadViewModel(documentsList.AsEnumerable());
                    foreach (var item in model.Attachments.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.Attachments = new MultiFileUploadViewModel();
            }
            else
                model.Attachments = new MultiFileUploadViewModel();
        }

        private void uploadProductDocument(ProductViewModel model)
        {
            if (model.Attachments != null && model.Attachments.ItemsList != null)
            {
                foreach (var item in model.Attachments.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.ProductGalleryImage;
                    document = _documentHelper.UploadFile(document, item, model.Code, "Product", document.DocumentType);
                    setDocumentValue(model, document);
                    addProductDocument(document);
                }
            }
        }

        private void addProductDocument(DocumentViewModel document)
        {
            var obj = Mapper.Map<Document>(document);
            _documentService.Add(obj);
        }

        private void updateProductDocument(ProductViewModel model, Product obj)
        {
            var oldProductDocuments = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductGalleryImage).AsEnumerable();
            if (model.Attachments != null && model.Attachments.ItemsList != null)
            {
                var existItems = model.Attachments.ItemsList.Join(oldProductDocuments, c => c.Id, c => c.Id, (first, second) => second);
                var notExistItems = oldProductDocuments.Except(existItems);
                if (notExistItems.Count() > 0)
                {
                    foreach (var deletedItem in notExistItems)
                    {
                        var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == DocumentType.ProductGalleryImage).FirstOrDefault();
                        _documentHelper.DeleteFile("Product", obj.Code, deleteChosenFile.FileName, "Orginal");
                        _documentHelper.DeleteFile("Product", obj.Code, deleteChosenFile.FileName, "ThumbNail");
                        _documentHelper.DeleteFile("Product", obj.Code, deleteChosenFile.FileName, "Zoom");
                        deleteProductDocument(deletedItem);
                    }
                }
                var sharedList = model.Attachments.ItemsList.Join(oldProductDocuments, c => c.Id, c => c.Id, (first, second) => first);
                var mustBeAddedList = model.Attachments.ItemsList.Except(sharedList);
                if (mustBeAddedList.Count() > 0)
                {
                    foreach (var addedItem in mustBeAddedList)
                    {
                        var document = new DocumentViewModel();
                        document.DocumentType = DocumentType.ProductGalleryImage;
                        document = _documentHelper.UploadFile(document, addedItem, model.Code, "Product", document.DocumentType);
                        setDocumentValue(model, document);
                        addProductDocument(document);
                    }
                }
            }
            else
            {
                foreach (var deletedItem in oldProductDocuments)
                {
                    var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == DocumentType.ProductGalleryImage).FirstOrDefault();
                    _documentHelper.DeleteFile("Product", obj.Code, deleteChosenFile.FileName, "Orginal");
                    _documentHelper.DeleteFile("Product", obj.Code, deleteChosenFile.FileName, "ThumbNail");
                    _documentHelper.DeleteFile("Product", obj.Code, deleteChosenFile.FileName, "Zoom");
                    deleteProductDocument(deletedItem);
                }
            }
        }

        private void deleteProductDocument(Document deletedItem)
        {
            var document = _documentService.GetById(deletedItem.Id);
            if (document != null)
                _documentService.Delete(document);
        }

        private void setDocumentValue(ProductViewModel model, DocumentViewModel document)
        {
            document.EntityName = "Product";
            document.RelatedId = model.Id;
        }

        private void uploadProductDefaultDocument(ProductViewModel model)
        {
            if (model.DefaultImage != null && model.DefaultImage.Base64Content != null)
            {
                var document = new DocumentViewModel();
                document.DocumentType = DocumentType.ProductCoverImage;
                document = _documentHelper.UploadFile(document, model.DefaultImage, model.Code, "Product", document.DocumentType);
                setDocumentValue(model, document);
                addProductDocument(document);
            }
        }

        private void updateProductDefaultDocument(ProductViewModel model)
        {
            if (model.DefaultImage.Base64Content != string.Empty)
            {
                var document = _documentService.GetById(model.DefaultImage.Id);
                if (document == null)
                {
                    deleteProductDefaultDocument(model);
                    uploadProductDefaultDocument(model);
                }
            }
        }

        private void deleteProductDefaultDocument(ProductViewModel model)
        {
            var existDocumentInDB = _documentService.GetAll().Where(a => a.RelatedId == model.Id && a.DocumentType == DocumentType.ProductCoverImage).FirstOrDefault();
            if (existDocumentInDB != null)
            {
                _documentHelper.DeleteFile("Product", model.Code, existDocumentInDB.FileName, "Cover");
                _documentService.Delete(existDocumentInDB);
            }
        }

        private void loadProductCategory(ProductViewModel model, bool editMode)
        {
            var lastLevelCategory = _categoryHelper.GetLastLevelCategory();
            model.CategoryList = lastLevelCategory.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
            if (editMode)
                model.CategoryIdList = _productCategoryService.GetAll().Where(p => p.ProductId == model.Id).Select(c => c.CategoryId).ToList();
        }

        private void addProductCategory(List<Guid> categoryIds, Guid productId)
        {
            if (categoryIds.Count() > 0)
            {
                foreach (var subCategoryId in categoryIds)
                {
                    var productCategory = new ProductCategory
                    {
                        CategoryId = subCategoryId,
                        ProductId = productId,
                        Id = Guid.NewGuid()
                    };
                    _productCategoryService.Add(productCategory);
                }
            }
        }

        private void updateProductCategory(ProductViewModel model, Product obj)
        {
            var recentProductCategory = _productCategoryService.GetAll().Where(p => p.ProductId == obj.Id).Select(c => c.CategoryId).ToList();
            if (model.CategoryIdList != null)
            {
                var mustBeAddProductCategory = model.CategoryIdList.Except(recentProductCategory).ToList();
                addProductCategory(mustBeAddProductCategory, obj.Id);
                var mustBeRemoveProductCategory = recentProductCategory.Except(model.CategoryIdList).ToList();
                deleteProductCategory(mustBeRemoveProductCategory, obj.Id);
            }
            else
                deleteProductCategory(recentProductCategory, obj.Id);
        }

        private void deleteProductCategory(List<Guid> categoryIds, Guid productId)
        {
            if (categoryIds.Count() > 0)
            {
                foreach (var item in categoryIds)
                {
                    var productCategory = _productCategoryService.GetAll().Where(p => p.CategoryId == item && p.ProductId == productId).FirstOrDefault();
                    _productCategoryService.Delete(productCategory);
                }
            }
        }

        private void loadProductTag(ProductViewModel model, bool editMode)
        {
            var productTags = _tagService.GetAll().AsEnumerable();
            model.PlatformTagList = productTags.Where(c => c.TagType == TagType.Platform).Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
            model.LanguageTagList = productTags.Where(c => c.TagType == TagType.Language).Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
            model.AvailableOnTagList = productTags.Where(c => c.TagType == TagType.AvailableOn).Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();

            if (editMode)
            {
                var productTagList = _productTagService.GetAll().Include(t => t.Tag).Where(p => p.ProductId == model.Id).Select(t => t.Tag).ToList();
                model.PlatformTagId = productTagList.Where(a => a.TagType == TagType.Platform).Select(a => a.Id).FirstOrDefault();
                model.LanguageTagIdList.AddRange(Mapper.Map<List<Guid>>(productTagList.Where(t => t.TagType == TagType.Language).Select(t => t.Id)));
                model.AvailableOnTagIdList.AddRange(Mapper.Map<List<Guid>>(productTagList.Where(t => t.TagType == TagType.AvailableOn).Select(t => t.Id)));
            }
        }

        private void addPlatformTag(Guid platformTagId, Guid productId)
        {
            if (platformTagId != null && platformTagId != Guid.Empty)
            {
                var productTag = new ProductTag
                {
                    TagId = platformTagId,
                    ProductId = productId,
                    Id = Guid.NewGuid()
                };
                _productTagService.Add(productTag);
            }
        }

        private void addProductTag(List<Guid> tagIdList, Guid productId)
        {
            if (tagIdList.Count() > 0)
            {
                foreach (var languageIdItem in tagIdList)
                {
                    var productTag = new ProductTag
                    {
                        TagId = languageIdItem,
                        ProductId = productId,
                        Id = Guid.NewGuid()
                    };
                    _productTagService.Add(productTag);
                }
            }
        }

        private void addProductCountries(List<Guid> countryIdList, Guid productId)
        {
            if (countryIdList.Count() > 0)
            {
                foreach (var item in countryIdList)
                {
                    var productCountry = new ProductCountry
                    {
                        CountryId = item,
                        ProductId = productId,
                        Id = Guid.NewGuid()
                    };

                    _productCountryService.Add(productCountry);
                }
            }
        }

        private void updateProductTag(List<Guid> tagIdList, Guid productId, TagType tagType)
        {
            var recentProductTag = _productTagService.GetAll().Include(a => a.Tag).Where(p => p.ProductId == productId && p.Tag.TagType == tagType).Select(c => c.TagId).ToList();
            if (tagIdList != null)
            {
                var mustBeAddProductTag = tagIdList.Except(recentProductTag).ToList();
                addProductTag(mustBeAddProductTag, productId);
                var mustBeRemoveProductTag = recentProductTag.Except(tagIdList).ToList();
                deleteProductTag(mustBeRemoveProductTag, productId);
            }
            else
                deleteProductTag(recentProductTag, productId);
        }

        private void updateProductCountry(List<Guid> countryIdList, Guid productId)
        {
            var recentProductCountry = _productCountryService.GetAll().Where(p => p.ProductId == productId).Select(c => c.CountryId).ToList();
            if (countryIdList != null)
            {
                var mustBeAddProductCountry = countryIdList.Except(recentProductCountry).ToList();
                addProductCountries(mustBeAddProductCountry, productId);
                var mustBeRemoveProductCountry = recentProductCountry.Except(countryIdList).ToList();
                deleteProductCountry(mustBeRemoveProductCountry, productId);
            }
            else
                deleteProductCountry(recentProductCountry, productId);
        }

        private void updatePlatformTag(Guid platformId, Guid productId)
        {
            var recentPlatformTag = _productTagService.GetAll().Include(a => a.Tag).Where(p => p.ProductId == productId && p.Tag.TagType == TagType.Platform).Select(c => c.TagId).FirstOrDefault();
            if (recentPlatformTag != platformId)
            {
                addPlatformTag(platformId, productId);
                deletePlatformTag(recentPlatformTag, productId);
            }
        }

        private void deleteProductTag(List<Guid> tagIdList, Guid productId)
        {
            if (tagIdList.Count() > 0)
            {
                foreach (var item in tagIdList)
                {
                    var productTag = _productTagService.GetAll().Where(p => p.TagId == item && p.ProductId == productId).FirstOrDefault();
                    _productTagService.Delete(productTag);
                }
            }
        }

        private void deleteProductCountry(List<Guid> countryIdList, Guid productId)
        {
            if (countryIdList.Count() > 0)
            {
                foreach (var item in countryIdList)
                {
                    var productCountry = _productCountryService.GetAll().Where(p => p.CountryId == item && p.ProductId == productId).FirstOrDefault();
                    _productCountryService.Delete(productCountry);
                }
            }
        }

        private void deletePlatformTag(Guid platformId, Guid productId)
        {
            if (platformId != null)
            {
                var productTag = _productTagService.GetAll().Where(p => p.TagId == platformId && p.ProductId == productId).FirstOrDefault();
                if (productTag != null)
                    _productTagService.Delete(productTag);
            }
        }

        private async Task setProductCode(ProductViewModel model)
        {
            var existCode = _productService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _productService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _productService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _productService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 10001;
        }

        private void deleteAllProductDocuments(Guid id, int productCode)
        {
            var productDocuments = _documentService.GetAll().Where(a => a.RelatedId == id).AsEnumerable();
            if (productDocuments.Any())
            {
                foreach (var productDocumentItem in productDocuments)
                    deleteProductDocument(productDocumentItem);
            }
        }

        private void deleteAllProductCategory(Guid id)
        {
            var productCategory = _productCategoryService.GetAll().Where(a => a.ProductId == id).AsEnumerable();
            if (productCategory.Any())
            {
                foreach (var productCategoryItem in productCategory)
                    _productCategoryService.Delete(productCategoryItem);
            }
        }

        private void deleteAllProductCountry(Guid id)
        {
            var productCountry = _productCountryService.GetAll().Where(a => a.ProductId == id).AsEnumerable();
            if (productCountry.Any())
            {
                foreach (var productCountryItem in productCountry)
                    _productCountryService.Delete(productCountryItem);
            }
        }

        private void deleteAllProductTag(Guid id)
        {
            var productTag = _productTagService.GetAll().Where(a => a.ProductId == id).AsEnumerable();
            if (productTag.Any())
            {
                foreach (var productTagItem in productTag)
                    _productTagService.Delete(productTagItem);
            }
        }

        private void loadUserType(ProductViewModel model)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                model.UserType = user.UserType;
        }

        private void loadProductType(ProductViewModel model)
        {
            model.ProductTypeList = ListHelper.GetEnumItems<ProductType>(withSelecteItems: true);
        }

        private void sendCreateSellerProductNotification(ProductViewModel product)
        {
            string message = string.Empty;
            if (product.IsPrivate)
                message = "A request has been made by the seller to create a new private product. confirm or reject it by referring to the section related to products";
            else
                message = NotificationMessageResource.RequestToCreateaProductMessage;

            var adminUserList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            foreach (var adminUser in adminUserList)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = adminUser.Id,
                    Date = DateTime.UtcNow,
                    Title = String.Format(NotificationMessageResource.RequestToCreateProductTitle, product.EnglishTitle),
                    Message = message,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.ProductList,
                    RelatedId = product.Id,
                };
                _notificationsService.SendNotification(model);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Product");
            if (subAdminUser != null)
            {
                if (subAdminUser.Count() > 0)
                {
                    foreach (var subAdminUserItem in subAdminUser)
                    {
                        var model = new SendNotificationViewModel
                        {
                            Id = Guid.NewGuid(),
                            From = CurrentUser.UserId,
                            To = subAdminUserItem,
                            Date = DateTime.UtcNow,
                            Title = String.Format(NotificationMessageResource.RequestToCreateProductTitle, product.EnglishTitle),
                            Message = NotificationMessageResource.RequestToCreateaProductMessage,
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.ProductList,
                            RelatedId = product.Id,
                        };
                        _notificationsService.SendNotification(model);
                    }
                }
            }
        }

        private void sendAcceptProductNotification(Product product)
        {
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = product.UserId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.AcceptProductTitle, product.EnglishTitle),
                Message = NotificationMessageResource.AcceptProductProductMessage,
                NotificationType = NotificationType.AdminMessage,
                EntityType = EntityType.ProductList,
                RelatedId = product.Id,
            };
            _notificationsService.SendNotification(model);
        }

        private void sendRejectProductNotification(Product product)
        {
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = product.UserId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.RejectProductTitle, product.EnglishTitle),
                Message = NotificationMessageResource.RejectProductProductMessage,
                NotificationType = NotificationType.AdminMessage,
                EntityType = EntityType.ProductList,
                RelatedId = product.Id,
            };
            _notificationsService.SendNotification(model);
        }

        private void laodCountries(ProductViewModel model, bool isEdit)
        {
            var countries = _countryService.GetAll().OrderBy(a => a.Title).AsQueryable();
            model.CountryList = countries.Select(a => new { a.Id, a.Title }).ConvertForDropdown();

            if (isEdit)
            {
                var productCountryList = _productCountryService.GetAll().Where(p => p.ProductId == model.Id).ToList();
                model.CountryIdList = productCountryList.Select(a => a.CountryId).ToList();
            }
        }

        private void setYoutubeLink(ProductViewModel model)
        {
            if (!string.IsNullOrEmpty(model.YoutubeLink))
            {
                model.YoutubeLink = model.YoutubeLink.Replace("\r", string.Empty).Replace(" ", string.Empty);

                var links = model.YoutubeLink.Split("\n");
                var distinctLinks = links.Distinct().ToList();
                addYoutubeLink(distinctLinks, model.Id);
            }
        }

        private void addYoutubeLink(List<string> links, Guid productId)
        {
            if (links.Count() > 0)
            {
                foreach (var item in links)
                {
                    if (!string.IsNullOrEmpty(item) && item != string.Empty)
                    {
                        var youtubeLink = new YoutubeLink
                        {
                            Id = Guid.NewGuid(),
                            Link = item.Replace("\r", string.Empty),
                            RelatedId = productId,
                            LinkType = LinkType.Product,
                            CreatedDate = DateTime.Now
                        };

                        var link = Mapper.Map<YoutubeLink>(youtubeLink);
                        _youtubeLinkService.Add(link);
                    }
                }
            }
        }

        private void loadYoutubeLinkList(ProductViewModel model)
        {
            var youtubeLinkList = _youtubeLinkService.GetAll().Where(a => a.RelatedId == model.Id && a.LinkType == LinkType.Product);
            if (youtubeLinkList.Any())
            {
                foreach (var item in youtubeLinkList)
                    model.YoutubeLink += item.Link.Replace("\r", string.Empty) + "\n";
            }
        }

        private void updateYoutubeLink(ProductViewModel model)
        {
            if (!string.IsNullOrEmpty(model.YoutubeLink) && model.YoutubeLink != "\r\n")
            {
                model.YoutubeLink = model.YoutubeLink.Replace("\r", string.Empty).Replace(" ", string.Empty);

                var links = model.YoutubeLink.Split("\n");
                var distinctLinks = links.Distinct().ToList();

                var recentYoutubeLinkList = _youtubeLinkService.GetAll().Where(a => a.RelatedId == model.Id && a.LinkType == LinkType.Product).Select(a => a.Link).ToList();

                if (distinctLinks.Count() > 0)
                {
                    var mustBeAddYoutubeLink = distinctLinks.Except(recentYoutubeLinkList).ToList();
                    addYoutubeLink(mustBeAddYoutubeLink, model.Id);

                    var mustBeRemoveYoutubeLink = recentYoutubeLinkList.Except(distinctLinks).ToList();
                    deleteYoutubeLink(mustBeRemoveYoutubeLink, model.Id);
                }
                else
                    deleteAllProductYoutubeLink(model.Id);
            }
            else
                deleteAllProductYoutubeLink(model.Id);
        }

        private void deleteYoutubeLink(List<string> links, Guid productId)
        {
            if (links.Count() > 0)
            {
                foreach (var item in links)
                {
                    var youtubeLink = _youtubeLinkService.GetAll().Where(a => a.RelatedId == productId && a.LinkType == LinkType.Product && a.Link == item).FirstOrDefault();
                    _youtubeLinkService.Delete(youtubeLink);
                }
            }
        }

        private void deleteAllProductYoutubeLink(Guid productId)
        {
            var youtubeLinkList = _youtubeLinkService.GetAll().Where(p => p.RelatedId == productId && p.LinkType == LinkType.Product);

            foreach (var item in youtubeLinkList)
                _youtubeLinkService.Delete(item);
        }

        private void updateSiteMap()
        {
            _entityHelper.UpdateSiteMap(HttpContext);
            _entityHelper.UpdateSectionSiteMap();
            _entityHelper.UpdatePanelSearch();

            _userHub.UpdateSearchResult();
        }

        public IActionResult SetWithdrawalTime(Guid id)
        {
            var obj = _productService.GetById(id);
            if (obj != null)
            {
                var model = Mapper.Map<SetWithdrawalTimeViewModel>(obj);
                return View(model);
            }
            else
                return RedirectToAction("Index", "Management", new { Area = "Admin" });
        }

        [HttpPost]
        public IActionResult SetWithdrawalTime(SetWithdrawalTimeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _productService.GetById(model.Id);
                obj.WithdrawalTime = (int)model.WithdrawalTime;
                _uow.Save();
                return Json(new { success = true, message = ProductResource.ProductEditedSuccessfully });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });

        }

        [HttpPost]
        public async Task<IActionResult> ProductProfitRange(Guid id)
        {
            var product = _productService.GetById(id);
            if (product != null)
            {
                var productUserList = await _productUserService.GetAll().Where(a => a.ProductId == product.Id).FirstOrDefaultAsync();
                if (productUserList != null && productUserList.ProfitRangeId != null && productUserList.ProfitRangeId != Guid.Empty)
                {
                    var mainProfitRange = _profitRangeService.GetById((Guid)productUserList.ProfitRangeId);

                    return Json(new { success = true, id = mainProfitRange.Id });
                }
                else
                {

                    var profitRange = await _profitRangeService.GetAll().Where(a => a.ProductId == product.Id).OrderByDescending(a => a.CreatedDate).FirstOrDefaultAsync();

                    if (profitRange != null)
                        return Json(new { success = true, id = profitRange.Id });
                    else
                    {
                        var productCategoryList = _productCategoryService.GetAll().Where(a => a.ProductId == product.Id);

                        var profitRangeList = _profitRangeService.GetAll();

                        profitRangeList = profitRangeList.Join(productCategoryList, a => a.CategoryId, b => b.CategoryId, (first, second) => first);

                        if (profitRangeList.Any())
                        {
                            var currentProfitRane = await profitRangeList.OrderByDescending(a => a.CreatedDate).FirstOrDefaultAsync();

                            return Json(new { success = true, id = currentProfitRane.Id });
                        }
                        else
                        {
                            var defaultProfitRange = await _profitRangeService.GetAll().Where(a => (a.ProductId == null || a.ProductId == Guid.Empty) && (a.CategoryId == null || a.CategoryId == Guid.Empty)).FirstOrDefaultAsync();
                            if (defaultProfitRange != null)
                                return Json(new { success = true, id = defaultProfitRange.Id });
                            else
                                return RedirectToAction("Index", "Management", new { Area = "Admin" });
                        }
                    }
                }
            }
            else
                return RedirectToAction("Index", "Management", new { Area = "Admin" });
        }

        public string getProductProfitRange(Guid id)
        {
            var product = _productService.GetById(id);
            if (product != null)
            {
                var productUserList = _productUserService.GetAll().Where(a => a.ProductId == product.Id).FirstOrDefault();
                if (productUserList != null && productUserList.ProfitRangeId != null && productUserList.ProfitRangeId != Guid.Empty)
                {
                    var mainProfitRange = _profitRangeService.GetById((Guid)productUserList.ProfitRangeId);

                    if (mainProfitRange.IsPercentage)
                        return mainProfitRange.Rate.ToString() + "%";
                    else
                        return mainProfitRange.Rate.ToString() + " " + mainProfitRange.Currency.ToString();
                }
                else
                {

                    var profitRange = _profitRangeService.GetAll().Where(a => a.ProductId == product.Id).OrderByDescending(a => a.CreatedDate).FirstOrDefault();

                    if (profitRange != null)
                    {
                        if (profitRange.IsPercentage)
                            return profitRange.Rate.ToString() + "%";
                        else
                            return profitRange.Rate.ToString() + " " + profitRange.Currency.ToString();
                    }
                    else
                    {
                        var productCategoryList = _productCategoryService.GetAll().Where(a => a.ProductId == product.Id);

                        var profitRangeList = _profitRangeService.GetAll();

                        profitRangeList = profitRangeList.Join(productCategoryList, a => a.CategoryId, b => b.CategoryId, (first, second) => first);

                        if (profitRangeList.Any())
                        {
                            var currentProfitRane = profitRangeList.OrderByDescending(a => a.CreatedDate).FirstOrDefault();

                            if (currentProfitRane.IsPercentage)
                                return currentProfitRane.Rate.ToString() + "%";
                            else
                                return currentProfitRane.Rate.ToString() + " " + currentProfitRane.Currency.ToString();
                        }
                        else
                        {
                            var defaultProfitRange = _profitRangeService.GetAll().Where(a => (a.ProductId == null || a.ProductId == Guid.Empty) && (a.CategoryId == null || a.CategoryId == Guid.Empty)).FirstOrDefault();
                            if (defaultProfitRange != null)
                            {
                                if (defaultProfitRange.IsPercentage)
                                    return defaultProfitRange.Rate.ToString() + "%";
                                else
                                    return defaultProfitRange.Rate.ToString() + " " + defaultProfitRange.Currency.ToString();
                            }
                            else
                                return null;
                        }
                    }
                }
            }
            else
                return null;
        }

        private void deleteAllProductPaymentMethod(Guid id)
        {
            var productPaymentMethodList = _productPaymentMethodService.GetAll().Where(a => a.ProductId == id);
            if (productPaymentMethodList.Any())
            {
                foreach (var item in productPaymentMethodList)
                {
                    _productPaymentMethodService.Delete(item);
                }
            }
        }
        #endregion

        #region Filter
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult Filter()
        {
            var model = new AdminProductFilterViewModel();
            loadProductType(model);
            loadProductStatus(model);
            loadProductTag(model);
            loadProductCategory(model);
            return View(model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]
        public IActionResult Filter(AdminProductFilterViewModel model)
        {
            var result = JsonConvert.SerializeObject(model);
            return Json(new { result });
        }

        private void loadProductType(AdminProductFilterViewModel model)
        {
            model.ProductTypeList = ListHelper.GetEnumItems<ProductType>(withSelecteItems: true);
        }

        private void loadProductStatus(AdminProductFilterViewModel model)
        {
            model.StatusList = ListHelper.GetEnumItems<Status>(withSelecteItems: true);
        }

        private void loadProductTag(AdminProductFilterViewModel model)
        {
            var productTags = _tagService.GetAll().AsEnumerable();
            model.PlatformList = productTags.Where(c => c.TagType == TagType.Platform).Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
            model.LanguageList = productTags.Where(c => c.TagType == TagType.Language).Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
            model.AvailableOnList = productTags.Where(c => c.TagType == TagType.AvailableOn).Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
        }

        private void loadProductCategory(AdminProductFilterViewModel model)
        {
            var lastLevelCategory = _categoryHelper.GetLastLevelCategory();
            model.CategoryList = lastLevelCategory.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
        }
        #endregion

        #region Product Analysis
        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        public IActionResult ProductAnalysis()
        {
            var model = new ProductAnalysisViewModel();
            var user = _userService.GetById(CurrentUser.UserId);
            model.UserType = user.UserType;

            loadProductHistory(model);
            return View(model);
        }

        private void loadProductHistory(ProductAnalysisViewModel model)
        {
            var productUserList = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted);
            if (model.UserType == UserType.Seller)
                productUserList = productUserList.Where(a => a.UserId == CurrentUser.UserId);

            if (productUserList.Any())
            {
                var dateTimeNow = DateTime.Now;

                model.TotalProducts = productUserList.Count();

                model.DayAddProducts = productUserList.Where(a => a.CreatedDate.Date == dateTimeNow.Date).Count();

                model.MonthlyAddProducts = productUserList.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddMonths(-1)).Count();

                model.YearAddProducts = productUserList.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddYears(-1)).Count();
            }
        }

        public IActionResult TopProduct()
        {
            return View();
        }

        public async Task<ActionResult> TopProductList(int count, int pageNumber = 1, string filterParameters = null)
        {
            var productUserList = _productUserService.GetAll().Include(a => a.User).Include(a => a.Product).AsEnumerable();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user.UserType == UserType.Seller)
                productUserList = productUserList.Where(a => a.UserId == user.Id);

            var orderItemList = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson).AsEnumerable().GroupBy(a => a.ProductUserId);

            var topSellerList = orderItemList.Join(productUserList, a => a.Key, a => a.Id, (first, second) => new
            {
                NumberOfSales = first.Count(),
                Email = second.User.Email,
                EnglishTitle = second.Product.EnglishTitle,
            });

            var pagesCount = 1;

            topSellerList = topSellerList.OrderByDescending(c => c.NumberOfSales).Take(count > 0 ? count : 5);
            var result = Mapper.Map<List<TopProductViewModelList>>(topSellerList);
            var awroGridNuilder = new Agrin2GridBuilder<TopProductViewModelList>(result, count > 0 ? count : 5, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        [HttpPost]
        public IActionResult WeeklyAdded()
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var dayOfWeek = new List<string>();
            var dayOfWeekAdded = new List<int>();

            var productUserList = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted);
            if (user.UserType == UserType.Seller)
                productUserList = productUserList.Where(a => a.UserId == CurrentUser.UserId);

            var dateTimeNow = DateTime.Now;

            for (int i = 6; i >= 0; i--)
            {
                dayOfWeek.Add(dateTimeNow.AddDays(-i).ToString("ddd"));
                var dayAddedCount = productUserList.Where(a => a.CreatedDate.Date == dateTimeNow.AddDays(-i).Date).Count();
                dayOfWeekAdded.Add(dayAddedCount);
            }

            return Json(new { success = true, lables = dayOfWeek, dataset = dayOfWeekAdded });
        }

        [HttpPost]
        public IActionResult YearlyAdded()
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var monthOfYear = new List<string>();
            var monthOfYearRefund = new List<int>();

            var productUserList = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted);
            if (user.UserType == UserType.Seller)
                productUserList = productUserList.Where(a => a.UserId == CurrentUser.UserId);

            var dateTimeNow = DateTime.Now;

            for (int i = 11; i >= 0; i--)
            {
                monthOfYear.Add(dateTimeNow.AddMonths(-i).ToString("MMM", CultureInfo.InvariantCulture));
                var monthAddedCount = productUserList.Where(a => a.CreatedDate <= dateTimeNow.AddMonths(-i) && a.CreatedDate >= dateTimeNow.AddMonths(-(i + 1))).Count();
                monthOfYearRefund.Add(monthAddedCount);
            }

            return Json(new { success = true, lables = monthOfYear, dataset = monthOfYearRefund });
        }
        #endregion
    }
}