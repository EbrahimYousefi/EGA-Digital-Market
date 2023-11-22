using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.Grid;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin.Commudity.AdminProductUser;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Commudity.Product;
using DGS.Resource.Resource.Admin.Commudity.ProductUserDetail;
using DGS.Resource.Resource.Admin.Commudity.SellerProductUser;
using DGS.Resource.Resource.EndUser;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.CategoryHelper;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Commudity
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    public class ProductUserController : BaseController
    {
        private IProductUserService _productUserService;
        private ICategoryHelper _categoryHelper;
        private IProductService _productService;
        private IProfitRangeService _profitRangeService;
        private IProductCategoryService _productCategoryService;
        private IProductUserHistoryService _productUserHistoryService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private IProductKeyService _productKeyService;
        private IPriceDiscountService _priceDiscountService;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private IUserService _userService;
        private INotificationsService _notificationsService;
        private IEntityHelper _entityHelper;
        private IViewRenderServices _viewRenderServices;
        private IEmailSender _emailSender;
        private IOrderItemService _orderItemService;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        private IHtmlHelper _htmlHelper;
        private IUnitOfWork _uow;
        public ProductUserController(
            IProductUserService productUserService,
            ICategoryHelper categoryHelper,
            IProductKeyService productKeyService,
            IProfitRangeService profitRangeService,
            IProductCategoryService productCategoryService,
            IPriceDiscountService priceDiscountService,
            IProductService productService,
            IProductUserHistoryService productUserHistoryService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IUserService userService,
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            IHttpContextAccessor httpContextAccessor,
            INotificationsService notificationsService,
            IEntityHelper entityHelper,
            IViewRenderServices viewRenderServices,
            IEmailSender emailSender,
            IOrderItemService orderItemService,
            IHtmlHelper htmlHelper,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _productUserService = productUserService;
            _categoryHelper = categoryHelper;
            _productCategoryService = productCategoryService;
            _profitRangeService = profitRangeService;
            _productUserHistoryService = productUserHistoryService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _productKeyService = productKeyService;
            _priceDiscountService = priceDiscountService;
            _userService = userService;
            _productService = productService;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _notificationsService = notificationsService;
            _entityHelper = entityHelper;
            _viewRenderServices = viewRenderServices;
            _emailSender = emailSender;
            _orderItemService = orderItemService;
            _htmlHelper = htmlHelper;
            _settings = settings;
            _environment = environment;
            _uow = uow;
        }

        #region Admin
        #region Index
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult AdminIndex()
        {
            return View();
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public async Task<ActionResult> AdminList(int pageNumber = 1, string filterParameters = null, string textSearch = null)
        {
            var productsUserList = _productUserService.GetAll().Include(p => p.Product).Include(u => u.User).OrderByDescending(a => a.CreatedDate).AsQueryable();

            if (!string.IsNullOrEmpty(textSearch))
            {
                productsUserList = adminProductTextFilter(textSearch, productsUserList);
            }

            if (!string.IsNullOrEmpty(filterParameters))
            {
                productsUserList = adminProductUserFilter(filterParameters, productsUserList);
            }
            var pagesCount = await getPagesCount(productsUserList);
            productsUserList = productsUserList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<AdminProductUserViewModelList>>(productsUserList);

            result = result.OrderByDescending(a => a.CreatedDate).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<AdminProductUserViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private IQueryable<ProductUser> adminProductUserFilter(string filterParameters, IQueryable<ProductUser> result)
        {
            var filterModel = JsonConvert.DeserializeObject<ProductUserFilterViewModel>(filterParameters);
            if (filterModel != null)
            {
                if (!string.IsNullOrEmpty(filterModel.Title))
                    result = result.Where(c => c.Product.EnglishTitle.ToLower().Contains(filterModel.Title.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.Email))
                    result = result.Where(a => a.User.Email == filterModel.Email);
                if (filterModel.FromPrice != null && filterModel.ToPrice == null)
                    result = result.Where(c => c.Price >= filterModel.FromPrice);
                if (filterModel.ToPrice != null && filterModel.FromPrice == null)
                    result = result.Where(c => c.Price <= filterModel.ToPrice);
                if (filterModel.ToPrice != null && filterModel.FromPrice != null)
                    result = result.Where(c => c.Price <= filterModel.ToPrice && c.Price >= filterModel.FromPrice);
                if (!filterModel.Currency.Equals(null))
                    result = result.Where(c => c.Currency == filterModel.Currency);
                if (filterModel.FromCreateDate != null && filterModel.ToCreateDate == null)
                    result = result.Where(c => c.CreatedDate >= filterModel.FromCreateDate);
                if (filterModel.ToCreateDate != null && filterModel.FromCreateDate == null)
                    result = result.Where(c => c.CreatedDate <= filterModel.ToCreateDate);
                if (filterModel.ToCreateDate != null && filterModel.FromCreateDate != null)
                    result = result.Where(c => c.CreatedDate <= filterModel.ToCreateDate && c.CreatedDate >= filterModel.FromCreateDate);
                if (!filterModel.Status.Equals(null))
                    result = result.Where(a => a.CurrentStatus == filterModel.Status);
                if (filterModel.CategoryId != null && filterModel.CategoryId != Guid.Empty)
                {
                    var productCategory = _productCategoryService.GetAll().Where(c => c.CategoryId == filterModel.CategoryId);
                    result = result.Join(productCategory, p => p.ProductId, c => c.ProductId, (first, second) => first);
                }
            }
            return result;
        }

        private static IQueryable<ProductUser> adminProductTextFilter(string textSearch, IQueryable<ProductUser> productsUserList)
        {
            productsUserList = productsUserList.Where(c => c.Title.ToLower().Contains(textSearch.ToLower())
                                          || c.Product.EnglishTitle.ToLower().Contains(textSearch.ToLower())
                                          || c.Product.ArabicTitle.ToLower().Contains(textSearch.ToLower())
                                          || c.Product.KurdishTitle.ToLower().Contains(textSearch.ToLower())
                                          || c.User.Email.ToLower().Contains(textSearch.ToLower()));
            return productsUserList;
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult AdminProductUserFilter()
        {
            var model = new ProductUserFilterViewModel();
            loadCurrencyType(model);
            loadStatusType(model);
            loadProductCategory(model);
            return View(model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]
        public IActionResult AdminProductUserFilter(ProductUserFilterViewModel model)
        {
            var result = JsonConvert.SerializeObject(model);
            return Json(new { success = true, result });
        }
        #endregion

        #region Edit
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult AdminEdit(Guid id)
        {
            var obj = _productUserService.GetById(id);
            var model = Mapper.Map<AdminProductUserViewModel>(obj);
            model.IsEdit = true;
            loadProductUserProfitRange(model);
            loadProductTitle(model);
            loadCurrencyType(model);
            loadProductType(model);
            loadProductUserDocumentByAdmin(model, true);
            checkProductUserOrder(model);
            checkProductUserHasKey(model);
            loaditemUnitList(model);

            model.Price = _entityHelper.ConvertFloatValueToTwoDigit(model.Price);

            if (model.ProductUserType == ProductUserType.FixedPriceUniqueFile)
                loadProductUserKeyFiles(model);

            if (obj.ProductUserType == ProductUserType.VariablePriceProduct && obj.HasParameters)
                loadProductUserParameters(model, obj.ParametersValue);

            return View("AdminCreate", model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]
        public IActionResult AdminEdit(AdminProductUserViewModel model)
        {
            if (model.CurrentStatus != Status.Rejected)
            {
                if (ModelState.IsValid)
                {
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

                    var obj = _productUserService.GetById(model.Id);
                    updateProductUserProfitRange(model);
                    adminEditProductUserPrice(model, obj);
                    model.Price = _entityHelper.ConvertFloatValueToTwoDigit(model.Price);
                    Mapper.Map(model, obj);
                    _uow.Save();
                    return Json(new { success = true, message = AdminProductUserResource.ProductEditedSuccessfully });
                }
                else
                    return Json(new { success = false, message = ModelState.GetErrors() });
            }
            else return Json(new { success = false, message = AdminProductUserResource.NotPermission });
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]
        public IActionResult EditSellerEndEditTime(AdminProductUserViewModel model)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == model.Id).FirstOrDefault();
            if (productUser.EndEditTime == null || productUser.EndEditTime < model.EndEditTime || model.EndEditTime == null)
            {
                productUser.EndEditTime = model.EndEditTime;
                sendAddEditTimeProductUserNotification(productUser);
                _uow.Save();
                return Json(new { success = true, message = AdminProductUserResource.ProductEditedSuccessfully });
            }
            else return Json(new { success = false, message = AdminProductUserResource.EndEditTimeError });
        }
        #endregion

        #region Detail
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult AdminProductUserDetail(Guid id)
        {
            var model = new ProductUserDetailViewModel();
            var productUser = _productUserService.GetById(id);
            if (productUser != null)
            {
                model.SellerProductUser = Mapper.Map<SellerProductUserViewModel>(productUser);
                model.SellerProductUser.EnglishTitle = _productService.GetById(model.SellerProductUser.ProductId).EnglishTitle;

                var seller = _userService.GetById(productUser.UserId);
                model.SellerEmail = seller.Email;

                loadProductUserDetailHistory(id, model);
                loadProductUserDetailKey(id, model);
                loadProductUserDetailPriceDiscount(id, model);
                loadCurrentUserInformation(model);
            }
            return View(model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]

        public IActionResult AcceptProdutUserHistory(ProductUserHistoryViewModel model)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == model.ProductUserId).FirstOrDefault();
            productUser.CurrentStatus = Status.Accepted;
            var productUserHistory = new ProductUserHistory
            {
                Id = Guid.NewGuid(),
                ProductUserId = model.ProductUserId,
                Message = model.Message,
                ConfirmDate = DateTime.Now,
                CreatedDate = DateTime.Now,
                Status = Status.Accepted
            };
            _productUserHistoryService.Add(productUserHistory);
            setProductEmail(productUser, Status.Accepted);
            sendAcceptProductUserNotification(productUser, model.Message);
            _uow.Save();
            return Json(new { success = true, message = ProductUserDetailResource.AcceptedProduct });
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]

        public IActionResult RejectProdutUserHistory(ProductUserHistoryViewModel model)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == model.ProductUserId).FirstOrDefault();
            productUser.CurrentStatus = Status.Rejected;
            var productUserHistory = new ProductUserHistory
            {
                Id = Guid.NewGuid(),
                ProductUserId = model.ProductUserId,
                Message = model.Message,
                ConfirmDate = DateTime.Now,
                CreatedDate = DateTime.Now,
                Status = Status.Rejected
            };
            _productUserHistoryService.Add(productUserHistory);
            setProductEmail(productUser, Status.Rejected);
            sendRejectProductUserNotification(productUser, model.Message);
            _uow.Save();
            return Json(new { success = true, message = ProductUserDetailResource.RejecteProduct });
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]

        public IActionResult SuspendProdutUserHistory(ProductUserHistoryViewModel model)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == model.ProductUserId).FirstOrDefault();
            productUser.CurrentStatus = Status.Suspended;
            var productUserHistory = new ProductUserHistory
            {
                Id = Guid.NewGuid(),
                ProductUserId = model.ProductUserId,
                Message = model.Message,
                ConfirmDate = DateTime.Now,
                CreatedDate = DateTime.Now,
                Status = Status.Suspended
            };
            _productUserHistoryService.Add(productUserHistory);
            setProductEmail(productUser, Status.Suspended);
            sendSuspendProductUserNotification(productUser, model.Message);
            _uow.Save();
            return Json(new { success = true, message = ProductUserDetailResource.SuspendProduct });
        }

        private void setProductEmail(ProductUser productUser, Status status)
        {
            var user = _userService.GetById(productUser.UserId);
            var model = new ProductEmailViewModel
            {
                Email = user.Email,
                Name = user.EnglishName,
                ProductTitle = productUser.Product.EnglishTitle,
            };

            if (status == Status.Accepted)
                sendProductEmail(model, "AcceptProductEmail", "Your product has been accepted");

            else if (status == Status.Rejected)
                sendProductEmail(model, "RejectProductEmail", "Your product has been rejected");

            else if (status == Status.Suspended)
                sendProductEmail(model, "SuspendProductEmail", "Your product has been suspended");
        }

        private void sendProductEmail(ProductEmailViewModel model, string viewName, string emailTitle)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync(viewName, model);
            _emailSender.SendEmailAsync(model.Email, emailTitle, viewHtml.Result, null);
        }
        #endregion
        #endregion

        #region Seller
        #region Index
        [Authorization(Type = AuthorizationType.SellerUser)]
        public IActionResult SellerIndex()
        {
            return View();
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        public async Task<ActionResult> SellerList(int pageNumber = 1, string filterParameters = null)
        {
            var productsUserList = _productUserService.GetAll().Include(a => a.Product).Where(u => u.UserId == CurrentUser.UserId).OrderByDescending(a => a.CreatedDate).AsQueryable();

            if (!string.IsNullOrEmpty(filterParameters))
            {
                productsUserList = sellerProductFilter(filterParameters, productsUserList);
            }
            var pagesCount = await getPagesCount(productsUserList);
            productsUserList = productsUserList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<SellerProductUserViewModelList>>(productsUserList);
            var awroGridNuilder = new Agrin2GridBuilder<SellerProductUserViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        private static IQueryable<ProductUser> sellerProductFilter(string filterParameters, IQueryable<ProductUser> productsUserList)
        {
            productsUserList = productsUserList.Where(c => c.Title.ToLower().Contains(filterParameters.ToLower())
                                          || c.Product.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.Product.ArabicTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.Product.KurdishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.Price.ToString().Equals(filterParameters.ToLower()));
            return productsUserList;
        }
        #endregion

        #region Create/Edit
        [Authorization(Type = AuthorizationType.SellerUser)]
        public async Task<IActionResult> SellerCreate()
        {
            var model = new SellerProductUserViewModel();
            loadCurrencyType(model);
            await setProductUserCode(model);
            loadProductList(model);
            loadProductUserDocument(model, false);
            loaditemUnitList(model);
            return View(model);
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        [HttpPost]
        public async Task<IActionResult> SellerCreate(SellerProductUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                await setProductUserCode(model);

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

                var isPreOrder = checkIsPreOrderProduct(model.ProductId);

                var productUser = _productUserService.GetAll().Where(a => a.UserId == CurrentUser.UserId && (a.CurrentStatus != Status.Rejected) && a.IsDeleted == false && a.ProductId == model.ProductId).FirstOrDefault();
                if (productUser != null)
                    return Json(new { success = false, message = DGS.Resource.Resource.BaseResource.AnErrorOccurred });

                model.UserId = CurrentUser.UserId;
                model.CurrentStatus = Status.Waiting;

                if (!string.IsNullOrEmpty(model.ParametersValue) && model.ParametersValue != "[]" && model.ParametersValue != "[null]" && model.ProductUserType == ProductUserType.VariablePriceProduct && isPreOrder == false)
                {
                    model.HasParameters = true;
                    settingProductUserParametersValue(model);
                }
                else
                    model.HasParameters = false;

                float difrencePrice = 0;

                if (model.IsOnSale)
                    difrencePrice = (float)(model.Price - model.OnSalePrice);

                findProductUserProfitRange(model);

                if (model.ProductUserType == ProductUserType.FixedPriceUniqueText && isPreOrder == false)
                {
                    addProductKey(model, null);

                    if (!string.IsNullOrEmpty(model.KeyFromClipboard))
                        uploadKeyFromClipboard(model);

                    if (model.ProductKeyFileList != null && !string.IsNullOrEmpty(model.ProductKeyFileList.Base64Content))
                        uploadKeyFromFile(model);

                    if (model.Stock <= 0 && (model.ProductKeyFileList != null && !string.IsNullOrEmpty(model.ProductKeyFileList.Base64Content) || !string.IsNullOrEmpty(model.KeyFromClipboard) || model.ProductsKeyList != null))
                        return Json(new { success = false, message = Resource.Resource.BaseResource.ProductUserCheckKeyErrorMessage });
                }
                else if (model.ProductUserType == ProductUserType.FixedPriceUniqueFile && isPreOrder == false)
                {
                    if (model.ProductKeyFiles != null && model.ProductKeyFiles.ItemsList != null)
                        addProductUserKeyFiles(model);

                    if (model.Stock <= 0 && (model.ProductKeyFiles == null || model.ProductKeyFiles.ItemsList == null))
                        return Json(new { success = false, message = Resource.Resource.BaseResource.ProductUserCheckKeyErrorMessage });
                }
                else if (model.ProductUserType == ProductUserType.VariablePriceProduct && isPreOrder == false)
                {
                    if ((bool)model.IsUnlimited)
                        model.Stock = int.MaxValue;
                }

                var obj = Mapper.Map<ProductUser>(model);
                obj.CreatedDate = DateTime.Now;
                obj.EndEditTime = DateTime.Now.AddYears(10);
                obj.IsCanEdit = true;

                addProductUserHistory(obj.Id);
                uploadProductUserDocument(model, obj);
                addProductUserPriceHistory(model);

                if (model.IsOnSale)
                {
                    if (model.OnSalePrice >= obj.Price)
                        return Json(new { success = false, message = SellerProductUserResource.InvalidDiscountPrice });
                    else
                    {
                        model.OnSalePrice = obj.Price - difrencePrice;
                        addProductPriceDiscount(model, obj.Price);
                    }
                }

                obj.Price = _entityHelper.ConvertFloatValueToTwoDigit(obj.Price);

                try
                {
                    sendCreateSellerProductUserNotification(_productService.GetById(model.ProductId).EnglishTitle, model.Id);
                }
                catch (Exception)
                {
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
                }

                _productUserService.Add(obj);

                try
                {
                    _uow.Save();
                }
                catch (Exception)
                {
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
                }

                return Json(new { success = true, message = SellerProductUserResource.ProductSavedSuccessfully });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        public IActionResult SellerEdit(Guid id)
        {
            var obj = _productUserService.GetById(id);
            var model = Mapper.Map<SellerProductUserViewModel>(obj);
            model.IsEdit = true;
            loadProductPriceDiscount(model);
            loadProductUserProfitRange(model);

            if (model.IsOnSale)
                model.OnSalePrice = model.Price - model.OnSalePrice;

            if ((DateTime.Now < obj.EndEditTime) || (obj.EndEditTime == null))
                model.IsCanEdit = true;
            else
                model.IsCanEdit = false;

            loadCurrencyType(model);
            loadProductList(model);
            loadProductUserDocument(model, true);
            checkProductUserOrder(model);
            checkProductUserHasKey(model);
            loaditemUnitList(model);

            if (obj.ProductUserType == ProductUserType.FixedPriceUniqueFile && model.HasProductUserKeys)
                loadProductUserKeyFiles(model);

            if (obj.ProductUserType == ProductUserType.VariablePriceProduct && obj.HasParameters)
                loadProductUserParameters(model);

            model.Price = _entityHelper.ConvertFloatValueToTwoDigit(model.Price);

            if (model.OnSalePrice != null)
                model.OnSalePrice = _entityHelper.ConvertFloatValueToTwoDigit((float)model.OnSalePrice);

            model.IsPreOrderProduct = _productService.GetById(model.ProductId).IsPreorder;

            if (model.IsPreOrderProduct && (model.ProductUserType == ProductUserType.FixedPriceUniqueFile || model.ProductUserType == ProductUserType.FixedPriceUniqueText))
                checkNumOfKeyMustBeAdded(model);

            return View("SellerCreate", model);
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        [HttpPost]
        public IActionResult SellerEdit(SellerProductUserViewModel model)
        {
            if (model.CurrentStatus != Status.Rejected)
            {
                if (ModelState.IsValid)
                {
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

                    var isPreOrder = checkIsPreOrderProduct(model.ProductId);

                    if (!string.IsNullOrEmpty(model.ParametersValue) && model.ParametersValue != "[]" && model.ParametersValue != "[null]" && model.ProductUserType == ProductUserType.VariablePriceProduct && isPreOrder == false)
                    {
                        model.HasParameters = true;
                        settingProductUserParametersValue(model);
                    }
                    else
                        model.HasParameters = false;

                    float difrencePrice = 0;
                    if (model.IsOnSale)
                        difrencePrice = (float)(model.Price - model.OnSalePrice);

                    updateProductUserProfitRange(model);

                    var obj = _productUserService.GetById(model.Id);
                    obj.EndEditTime = DateTime.Now.AddYears(10);

                    if (obj.Price != model.Price || obj.Currency != model.Currency)
                        addProductUserPriceHistory(model);

                    if (model.CurrentStatus == Status.Suspended)
                    {
                        model.CurrentStatus = Status.Waiting;
                        addProductUserHistory(obj.Id);

                        try
                        {
                            sendEditSellerProductUserNotification(_productService.GetById(model.ProductId).EnglishTitle, model.Id);
                        }
                        catch (Exception)
                        {
                            return Json(new { success = false, message = BaseResource.AnErrorOccurred });
                        }
                    }

                    bool sellerCanEditProductFile = updateProductUserDocument(model, obj);

                    model.Price = _entityHelper.ConvertFloatValueToTwoDigit(model.Price);

                    if (!sellerCanEditProductFile) return Json(new { success = false, message = SellerProductUserResource.DownloadaleEditTimeExpired });

                    if (model.ProductUserType == ProductUserType.FixedPriceUniqueFile && isPreOrder == false)
                    {
                        bool canEditKeyFiles = updateProductUserKeyFiles(model, obj);
                        if (!canEditKeyFiles) return Json(new { success = false, message = SellerProductUserResource.DigitalCodeEditTimeExpired });

                        if (model.Stock <= 0 && (model.ProductKeyFiles == null || model.ProductKeyFiles.ItemsList == null))
                            return Json(new { success = false, message = Resource.Resource.BaseResource.ProductUserCheckKeyErrorMessage });
                    }
                    else if (model.ProductUserType == ProductUserType.FixedPriceUniqueText && isPreOrder == false)
                    {
                        bool sellerCanEditProductKey = addProductKey(model, obj.EndEditTime);
                        if (!sellerCanEditProductKey) return Json(new { success = false, message = SellerProductUserResource.DigitalCodeEditTimeExpired });

                        if (!string.IsNullOrEmpty(model.KeyFromClipboard))
                            uploadKeyFromClipboard(model);

                        if (model.ProductKeyFileList != null && !string.IsNullOrEmpty(model.ProductKeyFileList.Base64Content))
                            uploadKeyFromFile(model);

                        if (model.Stock <= 0 && (model.ProductKeyFileList != null && !string.IsNullOrEmpty(model.ProductKeyFileList.Base64Content)
                            || !string.IsNullOrEmpty(model.KeyFromClipboard) || model.ProductsKeyList != null))
                            return Json(new { success = false, message = Resource.Resource.BaseResource.ProductUserCheckKeyErrorMessage });

                        if (model.Stock < model.NumOfKeyMustBeAdded)
                            return Json(new { success = false, message = String.Format(DGS.Resource.Resource.BaseResource.ForceUploadKeyMessage, model.NumOfKeyMustBeAdded) });
                    }
                    else if (model.ProductUserType == ProductUserType.VariablePriceProduct && isPreOrder == false)
                    {
                        if ((bool)model.IsUnlimited)
                            model.Stock = int.MaxValue;
                    }

                    Mapper.Map(model, obj);

                    if ((DateTime.Now < obj.EndEditTime) || (obj.EndEditTime == null))
                        obj.IsCanEdit = true;
                    else
                        obj.IsCanEdit = false;

                    if (model.IsOnSale)
                    {
                        if (model.OnSalePrice >= obj.Price)
                            return Json(new { success = false, message = SellerProductUserResource.InvalidDiscountPrice });
                        else
                        {
                            model.OnSalePrice = obj.Price - difrencePrice;
                            updateProductPriceDiscount(model, obj.Price);
                        }
                    }
                    else
                        removeProductPriceDiscount(model);

                    try
                    {
                        _uow.Save();

                        if (model.NumOfKeyMustBeAdded > 0)
                        {
                            var isValid = setOrderItemKey(obj);

                            if (!isValid)
                                return Json(new { success = false, message = DGS.Resource.Resource.BaseResource.AnErrorOccurred });
                            else
                                _uow.Save();
                        }

                    }
                    catch (Exception e)
                    {
                        return Json(new { success = false, message = e.Message });
                    }

                    return Json(new { success = true, message = SellerProductUserResource.ProductEditedSuccessfully });
                }
                else
                    return Json(new { success = false, message = ModelState.GetErrors() });
            }
            else
                return Json(new { success = false, message = SellerProductUserResource.RejectNotPermission });
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        [HttpPost]
        public IActionResult RequestAddEditTime(Guid productUserId)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == productUserId).FirstOrDefault();
            sendRequestAddEditTimeProductUserNotification(productUser.Product.EnglishTitle, productUserId);
            _uow.Save();
            return Json(new { success = true, message = SellerProductUserResource.AddEditTimeMessage });
        }

        public JsonResult GetProfitRange(Guid productId)
        {
            string result = "";
            var profitRange = _profitRangeService.GetAll().Where(a => a.ProductId == productId).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
            if (profitRange != null)
            {
                result = setProfitRangeResult(profitRange);
            }
            else
            {
                var category = _productCategoryService.GetAll().Where(a => a.ProductId == productId);
                var categoryProfitRange = _profitRangeService.GetAll().Where(a => a.CategoryId != null && a.CategoryId != Guid.Empty);
                categoryProfitRange = categoryProfitRange.Join(category, a => a.CategoryId, b => b.CategoryId, (first, second) => first);
                if (categoryProfitRange.Any())
                {
                    var currentCategoryProfitRange = categoryProfitRange.OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                    result = setProfitRangeResult(currentCategoryProfitRange);
                }
                else
                {
                    var allProfitRange = _profitRangeService.GetAll().Where(a => (a.ProductId == null || a.ProductId == Guid.Empty) && (a.CategoryId == null || a.CategoryId == Guid.Empty)).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                    if (allProfitRange != null)
                    {
                        result = setProfitRangeResult(allProfitRange);
                    }
                }
            }
            var product = _productService.GetById(productId);
            string withdrawalTime = string.Format(ProductResource.WithdrawalTimeMessage, product.WithdrawalTime);
            return Json(new { success = true, result, withdrawalTime });
        }

        private static string setProfitRangeResult(ProfitRange profitRange)
        {
            string result;
            if (profitRange.ProfitRangeType == ProfitRangeType.SellerPrice)
            {
                if (profitRange.IsPercentage)
                    result = String.Format(SellerProductUserResource.ProfitRangeSellerPricePercentage, profitRange.Rate);
                else
                    result = String.Format(SellerProductUserResource.ProfitRangeSellerPriceSum, profitRange.Rate);
            }
            else
            {
                if (profitRange.IsPercentage)
                    result = String.Format(SellerProductUserResource.ProfitRangeAdditionalAmountPercentage, profitRange.Rate);
                else
                    result = String.Format(SellerProductUserResource.ProfitRangeAdditionalAmountSum, profitRange.Rate);
            }

            return result;
        }
        #endregion

        #region Delete
        [Authorization(Type = AuthorizationType.SellerUser)]
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _productUserService.GetById(id);
            if (obj != null)
            {
                try
                {
                    deleteAllProductKey(id);
                    deleteAllProductUserHistory(id);
                    deleteProductPriceDiscount(id);
                    _productUserService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = SellerProductUserResource.ProductDeletedSuccessfully });
                }
                catch
                {
                    return Json(new { success = false, message = CategoryResource.YouCanNotDeleteThisitem });
                }
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }
        #endregion

        #region Detail
        [Authorization(Type = AuthorizationType.SellerUser)]
        public IActionResult SellerProductUserDetail(Guid id)
        {
            var model = new ProductUserDetailViewModel();
            var productUser = _productUserService.GetById(id);
            if (productUser != null)
            {
                model.SellerProductUser = Mapper.Map<SellerProductUserViewModel>(productUser);
                model.SellerProductUser.EnglishTitle = _productService.GetById(model.SellerProductUser.ProductId).EnglishTitle;
                loadProductUserDetailHistory(id, model);
                loadProductUserDetailKey(id, model);
                loadProductUserDetailPriceDiscount(id, model);
            }
            return View(model);
        }
        #endregion
        #endregion

        #region Other Function
        [HttpPost]
        public IActionResult GetProductType(Guid productId)
        {
            var product = _productService.GetById(productId);

            var isPreOrder = false;

            if (product.ReleaseDate >= DateTime.Now && product.IsPreorder == true)
                isPreOrder = true;

            return Json(new { success = true, productType = product.ProductType, isPrivate = product.IsPrivate, isPreOrder });
        }

        [HttpPost]
        public IActionResult AddClipboardKeys(Guid productUserId, string keys)
        {
            var productUser = _productUserService.GetById(productUserId);
            if (productUser != null)
            {
                if (!string.IsNullOrEmpty(keys))
                {
                    var newKeys = keys.Split("\n");
                    var distinctKeys = newKeys.Distinct().ToArray();
                    foreach (var item in distinctKeys)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            var key = Encrypt(item);
                            var productKeyItem = new ProductKey
                            {
                                Id = Guid.NewGuid(),
                                Key = key,
                                ProductUserId = productUser.Id,
                                ProductKeyType = ProductKeyType.TextKey
                            };
                            var productKey = Mapper.Map<ProductKey>(productKeyItem);
                            _productKeyService.Add(productKey);
                            productUser.Stock = productUser.Stock + 1;
                        }
                    }

                    _uow.Save();
                    return Json(new { success = true, message = Resource.Resource.Admin.BaseResource.KeysAddedSuccessfully });
                }
                else
                    return Json(new { success = false, message = Resource.Resource.BaseResource.AnErrorOccurred });
            }
            else
                return Json(new { success = false, message = Resource.Resource.BaseResource.AnErrorOccurred });
        }

        [HttpPost]
        public IActionResult DeleteAllKeys(Guid productUserId)
        {
            var productUser = _productUserService.GetById(productUserId);
            if (productUser != null)
            {
                var productKey = _productKeyService.GetAll().Where(p => p.ProductUserId == productUser.Id && p.IsExpired == false);
                foreach (var item in productKey)
                {
                    _productKeyService.Delete(item);

                    if (item.ProductKeyType == ProductKeyType.FileKey)
                    {
                        var fileName = Decrypt(item.Key, false);
                        var deletedItem = _documentService.GetAll().Where(a => a.RelatedId == productUser.Id && a.DocumentType == DocumentType.ProductUserKeyFiles && a.FileName == fileName).FirstOrDefault();
                        if (deletedItem != null)
                        {
                            _documentHelper.DeleteFile("ProductUser", productUser.Code, deletedItem.FileName, "Orginal");
                            deleteProductDocument(deletedItem);
                        }
                    }
                }

                productUser.Stock = 0;
                _uow.Save();
                return Json(new { success = true, message = Resource.Resource.Admin.BaseResource.AllKeysSuccessfullyRemoved });
            }
            else
                return Json(new { success = false, message = Resource.Resource.BaseResource.AnErrorOccurred });
        }

        [HttpPost]
        public IActionResult ExportAllKeys(Guid productUserId)
        {
            var productUser = _productUserService.GetById(productUserId);
            if (productUser != null)
            {
                string keyUploadsRootFolder = setKeyFileUploadPath();

                var fileName = productUser.Id.ToString() + ".txt";
                FileStream fileStream = System.IO.File.Create($"{keyUploadsRootFolder}\\{fileName}");

                Byte[] newLine = new UTF8Encoding(true).GetBytes("\n");

                fileStream.Write(newLine, 0, newLine.Length);
                fileStream.Write(newLine, 0, newLine.Length);

                Byte[] unSold = new UTF8Encoding(true).GetBytes("UNSOLD KEYS:");
                fileStream.Write(unSold, 0, unSold.Length);
                fileStream.Write(newLine, 0, newLine.Length);
                fileStream.Write(newLine, 0, newLine.Length);

                var unSoldKey = _productKeyService.GetAll().Where(p => p.ProductUserId == productUserId && p.IsExpired == false);
                if (unSoldKey.Any())
                {
                    foreach (var item in unSoldKey)
                    {
                        var key = Decrypt(item.Key, true);
                        Byte[] title = new UTF8Encoding(true).GetBytes(key);
                        fileStream.Write(title, 0, title.Length);
                        fileStream.Write(newLine, 0, newLine.Length);
                    }
                }

                var orderItemList = _orderItemService.GetAll().Include(a => a.Order.User).Where(a => a.ProductUserId == productUserId && a.ProductKeyId != null && a.ProductKeyId != Guid.Empty && a.OrderStatus == OrderStatus.Paid);
                if (orderItemList.Any())
                {
                    var productKeyList = _productKeyService.GetAll().Where(p => p.ProductUserId == productUserId && p.IsExpired == true);

                    var productKeyOrderItem = productKeyList.Join(orderItemList, a => a.Id, b => b.ProductKeyId, (first, second) => new
                    {
                        Key = Decrypt(first.Key, true),
                        Email = second.Order.User.Email,
                    });

                    if (productKeyOrderItem.Any())
                    {
                        fileStream.Write(newLine, 0, newLine.Length);
                        fileStream.Write(newLine, 0, newLine.Length);
                        fileStream.Write(newLine, 0, newLine.Length);

                        Byte[] sold = new UTF8Encoding(true).GetBytes("SOLD KEYS:");
                        fileStream.Write(sold, 0, sold.Length);
                        fileStream.Write(newLine, 0, newLine.Length);
                        fileStream.Write(newLine, 0, newLine.Length);

                        foreach (var item in productKeyOrderItem)
                        {

                            Byte[] title = new UTF8Encoding(true).GetBytes(item.Key + " purchased by: " + item.Email);
                            fileStream.Write(title, 0, title.Length);
                            fileStream.Write(newLine, 0, newLine.Length);
                        }
                    }
                }

                fileStream.Close();
                return Json(new { success = true, fileName = fileName });
            }
            else
                return Json(new { success = false, message = Resource.Resource.BaseResource.AnErrorOccurred });
        }

        public IActionResult SoldOtherProductList(Guid productUserId, string filterParameters)
        {
            var orderItemList = _orderItemService.GetAll().Include(a => a.Order.User).Where(a => a.ProductUserId == productUserId && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson)).Select(a => new
            {
                Email = a.Order.User.Email,
                Quantity = a.Quantity,
                CreatedDate = a.CreatedDate
            });

            var result = Mapper.Map<List<SoldOtherProductUserViewModel>>(orderItemList);

            result = result.OrderByDescending(a => a.CreatedDate).ToList();

            return new Agrin2JGrid2Builder<SoldOtherProductUserViewModel>(result);
        }

        public IActionResult SoldOtherWaitingForPayment(Guid productUserId)
        {
            var orderItemList = _orderItemService.GetAll().Include(a => a.Order.User).Where(a => a.ProductUserId == productUserId && a.OrderStatus == OrderStatus.Waiting).Select(a => new
            {
                a.Order.User.Email,
                a.Quantity,
                a.CreatedDate,
                Time = (a.CreatedDate.AddMinutes(60) - DateTime.UtcNow).Minutes
            });

            var models = Mapper.Map<List<WaitingForPaymentOthetProductViewModel>>(orderItemList);

            models = models.OrderByDescending(a => a.CreatedDate).ToList();

            return View(models);
        }

        public IActionResult WaitingForPaymentKey(Guid productUserId)
        {
            var productUser = _productUserService.GetById(productUserId);

            var orderItemList = _orderItemService.GetAll().Include(a => a.Order.User).Where(a => a.ProductUserId == productUserId && a.ProductKeyId != null && a.ProductKeyId != Guid.Empty && a.OrderStatus == OrderStatus.Waiting);
            var productKeyList = _productKeyService.GetAll().Where(p => p.ProductUserId == productUserId && p.IsExpired == true);
            var productKeyOrderItem = productKeyList.Join(orderItemList, a => a.Id, b => b.ProductKeyId, (first, second) => new
            {
                Key = first.ProductKeyType == ProductKeyType.TextKey ? $"<span><i class='fa fa-key mr-5' aria-hidden='true' style = 'color: #1BC5BD;'></i>{Decrypt(first.Key, true)}</span>" : "<a onclick = downloadFile(\"" + productUser.Code + "\",\"" + "ProductUser" + "\",\"" + Decrypt(first.Key, true) + "\") style = 'cursor: pointer'><i style = 'color: #1BC5BD;' class='fa fa-arrow-alt-circle-down mr-5'></i>'" + Resource.Resource.BaseResource.DownloadLink + "'</a>",
                second.Order.User.Email,
                second.CreatedDate,
                Time = (second.CreatedDate.AddMinutes(60) - DateTime.UtcNow).Minutes
            }).AsEnumerable();

            var models = Mapper.Map<List<WaitingForPaymentProductKeyViewModel>>(productKeyOrderItem);

            models = models.OrderByDescending(a => a.CreatedDate).ToList();

            return View(models);
        }

        public IActionResult OutOfStock()
        {
            return View();
        }

        public async Task<IActionResult> OutOfStockList(int pageNumber = 1, string filterParameters = null)
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var productUserList = _productUserService.GetAll().Include(a => a.User).Include(a => a.Product).Where(a => a.Stock == 0).AsQueryable();

            if (user.UserType == UserType.Seller)
                productUserList = productUserList.Where(a => a.UserId == CurrentUser.UserId).AsQueryable();

            productUserList = productUserList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);

            var pagesCount = await getPagesCount(productUserList);

            var result = Mapper.Map<List<OutOfStockProductUserViewModelList>>(productUserList);
            var awroGridNuilder = new Agrin2GridBuilder<OutOfStockProductUserViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        [HttpPost]
        public IActionResult DeleteKeyFile(string fileName)
        {
            string keyUploadsRootFolder = setKeyFileUploadPath();
            var filePath = $"{keyUploadsRootFolder}\\{fileName}";
            _documentHelper.DeleteFile(filePath);
            return Json(new { success = true, message = Resource.Resource.Admin.BaseResource.AllKeysSuccessfullyRemoved });
        }

        private string setKeyFileUploadPath()
        {
            var emailPhysicalRootPath = _settings.Value.Document.KeyPhysicalRootPath;
            var emailUploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{emailPhysicalRootPath}");
            if (!Directory.Exists(emailUploadsRootFolder))
                Directory.CreateDirectory(emailUploadsRootFolder);

            return emailUploadsRootFolder;
        }

        private async Task<int> getPagesCount(IQueryable<ProductUser> productsList)
        {
            var tagsCount = await productsList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        private async Task setProductUserCode(SellerProductUserViewModel model)
        {
            var existCode = _productUserService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _productUserService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _productUserService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _productUserService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 100001;
        }

        private void loadCurrencyType(AdminProductUserViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }

        private void loadCurrencyType(ProductUserFilterViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }

        private void loadStatusType(ProductUserFilterViewModel model)
        {
            model.StatusList = ListHelper.GetEnumItems<Status>(withSelecteItems: true);
        }

        private void loadProductCategory(ProductUserFilterViewModel model)
        {
            var lastLevelCategory = _categoryHelper.GetLastLevelCategory();
            model.CategoryList = lastLevelCategory.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
        }

        private void loadCurrencyType(SellerProductUserViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }

        private void loadProductList(SellerProductUserViewModel model)
        {
            if (model.IsEdit)
                model.ProductsList = _productService.GetAll().Where(a => a.Id == model.ProductId && a.Status == Status.Accepted && a.IsDeleted == false && (a.IsPrivate == false || a.UserId == CurrentUser.UserId)).Select(a => new { a.Id, Title = a.EnglishTitle }).ConvertForDropdown();
            else
            {
                var productUserList = _productUserService.GetAll().Include(a => a.Product).Where(a => a.UserId == CurrentUser.UserId && (a.CurrentStatus != Status.Rejected) && a.IsDeleted == false).Select(a => a.Product).AsEnumerable();
                var productList = _productService.GetAll().Where(a => a.Status == Status.Accepted && a.IsDeleted == false && (a.IsPrivate == false || a.UserId == CurrentUser.UserId)).AsEnumerable();
                if (productUserList.Any())
                    productList = productList.Except(productUserList);

                productList = productList.OrderByDescending(a => a.CreatedDate);

                model.ProductsList = productList.Select(a => new { a.Id, Title = a.EnglishTitle }).ConvertForDropdown();
            }
        }

        private bool addProductKey(SellerProductUserViewModel model, DateTime? endEditTime)
        {
            if (model.ProductsKeyList != null)
            {
                foreach (var productKeyItem in model.ProductsKeyList)
                {
                    if (productKeyItem.IsDeleted && !(productKeyItem.IsNew))
                    {
                        if (endEditTime == null || DateTime.Now < endEditTime)
                        {
                            var obj = _productKeyService.GetById(productKeyItem.Id);
                            _productKeyService.Delete(obj);
                            if (model.Stock > 0)
                                model.Stock = model.Stock - 1;
                        }
                        else return false;
                    }
                    else if (!(productKeyItem.IsDeleted) && productKeyItem.IsNew)
                    {
                        if (endEditTime == null || DateTime.Now < endEditTime)
                        {
                            var key = Encrypt(productKeyItem.Key);

                            if (key != null && key != productKeyItem.Key)
                            {
                                var productKeyNewItem = new ProductKey
                                {
                                    Id = Guid.NewGuid(),
                                    Key = key,
                                    ProductUserId = model.Id,
                                    ProductKeyType = ProductKeyType.TextKey
                                };

                                var productKey = Mapper.Map<ProductKey>(productKeyNewItem);
                                _productKeyService.Add(productKey);
                                model.Stock = model.Stock + 1;
                            }
                            else
                                return false;
                        }
                        else return false;
                    }
                    else if (!(productKeyItem.IsDeleted) && productKeyItem.IsEdited)
                    {
                        if (endEditTime == null || DateTime.Now < endEditTime)
                        {
                            productKeyItem.Key = Encrypt(productKeyItem.Key);

                            var obj = _productKeyService.GetById(productKeyItem.Id);
                            Mapper.Map(productKeyItem, obj);
                        }
                        else return false;
                    }
                }
            }
            return true;
        }

        private void deleteAllProductKey(Guid productUserId)
        {
            var productKey = _productKeyService.GetAll().Where(a => a.ProductUserId == productUserId).AsEnumerable();
            if (productKey.Any())
            {
                foreach (var productKeyItem in productKey)
                    _productKeyService.Delete(productKeyItem);
            }
        }

        private void deleteAllProductUserHistory(Guid productUserId)
        {
            var productUserHistory = _productUserHistoryService.GetAll().Where(a => a.ProductUserId == productUserId).AsEnumerable();
            if (productUserHistory.Any())
            {
                foreach (var productUserHistoryItem in productUserHistory)
                    _productUserHistoryService.Delete(productUserHistoryItem);
            }
        }

        private void addProductPriceDiscount(SellerProductUserViewModel model, float price)
        {
            float difference = (float)(price - model.OnSalePrice);
            float percentageDecrease = (difference / price) * 100;
            var priceDiscount = new PriceDiscount
            {
                Id = Guid.NewGuid(),
                ProductUserId = model.Id,
                Rate = percentageDecrease,
                FromDate = DateTime.Now,
                ToDate = model.ExpireDate,
                CreatedDate = DateTime.Now
            };
            _priceDiscountService.Add(priceDiscount);
        }

        private void loadProductPriceDiscount(SellerProductUserViewModel model)
        {
            var priceDiscount = _priceDiscountService.GetAll().Where(a => a.ProductUserId == model.Id && (a.ToDate > DateTime.Now || a.ToDate == null)).OrderByDescending(a => a.FromDate).FirstOrDefault();
            if (priceDiscount != null)
            {
                model.IsOnSale = true;
                model.OnSalePrice = model.Price - (model.Price - (model.Price * priceDiscount.Rate) / 100);
                if (priceDiscount.ToDate != null)
                    model.ExpireDate = (DateTime)priceDiscount.ToDate;
            }
        }

        private void updateProductPriceDiscount(SellerProductUserViewModel model, float price)
        {
            float difference = (float)(price - model.OnSalePrice);
            float percentageDecrease = (difference / price) * 100;

            var obj = _priceDiscountService.GetAll().Where(a => a.ProductUserId == model.Id && (a.ToDate > DateTime.Now || a.ToDate == null)).OrderByDescending(a => a.FromDate).FirstOrDefault();
            if (obj != null)
            {
                if (obj.Rate != percentageDecrease)
                {
                    var usedOrderItem = _orderItemService.GetAll().Where(a => a.PriceDiscountId == obj.Id);
                    if (usedOrderItem.Any())
                        addProductPriceDiscount(model, price);
                    else
                    {
                        obj.FromDate = DateTime.Now;
                        obj.ToDate = model.ExpireDate;
                        obj.Rate = percentageDecrease;
                        _priceDiscountService.Edit(obj);
                    }
                }
            }
            else
                addProductPriceDiscount(model, price);
        }

        private void removeProductPriceDiscount(SellerProductUserViewModel model)
        {
            var priceDiscounts = _priceDiscountService.GetAll().Where(a => a.ProductUserId == model.Id);
            if (priceDiscounts.Any())
                foreach (var obj in priceDiscounts)
                    obj.ToDate = DateTime.Now.AddDays(-1);
        }

        private void deleteProductPriceDiscount(Guid productUserId)
        {
            var obj = _priceDiscountService.GetAll().Where(a => a.ProductUserId == productUserId).FirstOrDefault();
            if (obj != null)
                _priceDiscountService.Delete(obj);
        }

        private void addProductUserHistory(Guid productUserId)
        {
            var productUserHistory = new ProductUserHistory
            {
                Id = Guid.NewGuid(),
                CreatedDate = DateTime.Now,
                ProductUserId = productUserId,
                Status = Status.Waiting
            };
            _productUserHistoryService.Add(productUserHistory);
        }

        private void loadProductUserDetailPriceDiscount(Guid id, ProductUserDetailViewModel model)
        {
            var productUserPriceDiscount = _priceDiscountService.GetAll().Where(a => a.ProductUserId == id && (a.ToDate > DateTime.Now || a.ToDate == null)).OrderByDescending(a => a.FromDate).FirstOrDefault();
            if (productUserPriceDiscount != null)
                model.ProductUserPriceDiscount = Mapper.Map<ProductUserPriceDiscountViewModel>(productUserPriceDiscount);
        }

        private void loadProductUserDetailKey(Guid id, ProductUserDetailViewModel model)
        {
            var productUserKey = _productKeyService.GetAll().Where(a => a.ProductUserId == id);
            if (productUserKey.Any())
                model.ProductUserKeys = Mapper.Map<List<ProductUserKeyViewModel>>(productUserKey);
        }

        private void loadProductUserDetailHistory(Guid id, ProductUserDetailViewModel model)
        {
            var productUserHistory = _productUserHistoryService.GetAll().Where(a => a.ProductUserId == id).OrderBy(a => a.CreatedDate);
            if (productUserHistory.Any())
                model.ProductUserHistories = Mapper.Map<List<ProductUserHistoryViewModel>>(productUserHistory);
        }

        private void loadProductUserDocument(SellerProductUserViewModel model, bool editMode)
        {
            if (editMode)
            {
                var documentsList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductUserFiles).AsEnumerable();
                if (documentsList.Any())
                {
                    model.Attachments = new MultiFileUploadViewModel(documentsList.AsEnumerable());
                    foreach (var item in model.Attachments.ItemsList)
                    {
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                    }
                }
                else
                    model.Attachments = new MultiFileUploadViewModel();
            }
            else
                model.Attachments = new MultiFileUploadViewModel();
        }

        private void uploadProductUserDocument(SellerProductUserViewModel model, ProductUser obj)
        {
            if (model.Attachments != null && model.Attachments.ItemsList != null)
            {
                foreach (var item in model.Attachments.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.ProductUserFiles;
                    document = _documentHelper.UploadFile(document, item, model.Code, "ProductUser", document.DocumentType);
                    setDocumentValue(model, document);
                    addProductDocument(document);
                }
            }
        }

        private void setDocumentValue(SellerProductUserViewModel model, DocumentViewModel document)
        {
            document.EntityName = "ProductUser";
            document.RelatedId = model.Id;
        }

        private void addProductDocument(DocumentViewModel document)
        {
            var obj = Mapper.Map<Document>(document);
            _documentService.Add(obj);
        }

        private bool updateProductUserDocument(SellerProductUserViewModel model, ProductUser obj)
        {
            var oldProductUserDocuments = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductUserFiles).AsEnumerable();
            if (model.Attachments != null && model.Attachments.ItemsList != null)
            {
                var existItems = model.Attachments.ItemsList.Join(oldProductUserDocuments, c => c.Id, c => c.Id, (first, second) => second);
                var notExistItems = oldProductUserDocuments.Except(existItems);
                if (notExistItems.Count() > 0)
                {
                    if (DateTime.Now < obj.EndEditTime || obj.EndEditTime == null)
                    {
                        foreach (var deletedItem in notExistItems)
                        {
                            var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == DocumentType.ProductUserFiles).FirstOrDefault();
                            _documentHelper.DeleteFile("ProductUser", obj.Code, deleteChosenFile.FileName, "Orginal");
                            deleteProductDocument(deletedItem);
                        }
                    }
                    else return false;
                }
                var sharedList = model.Attachments.ItemsList.Join(oldProductUserDocuments, c => c.Id, c => c.Id, (first, second) => first);
                var mustBeAddedList = model.Attachments.ItemsList.Except(sharedList);
                if (mustBeAddedList.Count() > 0)
                {
                    if (DateTime.Now < obj.EndEditTime || obj.EndEditTime == null)
                    {
                        foreach (var addedItem in mustBeAddedList)
                        {
                            var document = new DocumentViewModel();
                            document.DocumentType = DocumentType.ProductUserFiles;
                            document = _documentHelper.UploadFile(document, addedItem, model.Code, "ProductUser", document.DocumentType);
                            setDocumentValue(model, document);
                            addProductDocument(document);
                        }
                    }
                    else return false;
                }
            }
            else
            {
                if (DateTime.Now < obj.EndEditTime || obj.EndEditTime == null)
                {
                    foreach (var deletedItem in oldProductUserDocuments)
                    {
                        var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == DocumentType.ProductUserFiles).FirstOrDefault();
                        _documentHelper.DeleteFile("ProductUser", obj.Code, deleteChosenFile.FileName, "Orginal");
                        deleteProductDocument(deletedItem);
                    }
                }
                else
                    return false;
            }
            return true;
        }

        private bool updateProductUserKeyFiles(SellerProductUserViewModel model, ProductUser obj)
        {
            var oldProductUserDocuments = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductUserKeyFiles).AsEnumerable();
            if (model.ProductKeyFiles != null && model.ProductKeyFiles.ItemsList != null)
            {
                var existItems = model.ProductKeyFiles.ItemsList.Join(oldProductUserDocuments, c => c.Id, c => c.Id, (first, second) => second);
                var notExistItems = oldProductUserDocuments.Except(existItems);
                if (notExistItems.Count() > 0)
                {
                    if (DateTime.Now < obj.EndEditTime || obj.EndEditTime == null)
                    {
                        foreach (var deletedItem in notExistItems)
                        {
                            var productKey = _productKeyService.GetAll().Where(a => a.Key == Encrypt(deletedItem.FileName) && a.ProductUserId == model.Id && a.ProductKeyType == ProductKeyType.FileKey && a.IsExpired == false).FirstOrDefault();

                            if (productKey != null)
                            {
                                var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == DocumentType.ProductUserKeyFiles).FirstOrDefault();
                                _documentHelper.DeleteFile("ProductUser", obj.Code, deleteChosenFile.FileName, "Orginal");
                                deleteProductDocument(deletedItem);

                                _productKeyService.Delete(productKey);
                                if (model.Stock > 0)
                                    model.Stock = model.Stock - 1;
                            }
                        }
                    }
                    else return false;
                }
                var sharedList = model.ProductKeyFiles.ItemsList.Join(oldProductUserDocuments, c => c.Id, c => c.Id, (first, second) => first);
                var mustBeAddedList = model.ProductKeyFiles.ItemsList.Except(sharedList);
                if (mustBeAddedList.Count() > 0)
                {
                    if (DateTime.Now < obj.EndEditTime || obj.EndEditTime == null)
                    {
                        foreach (var addedItem in mustBeAddedList)
                        {
                            var newFileName = Guid.NewGuid().ToString();
                            addedItem.FileName = newFileName + "-" + addedItem.FileName;

                            var document = new DocumentViewModel();
                            document.DocumentType = DocumentType.ProductUserKeyFiles;
                            document = _documentHelper.UploadFile(document, addedItem, model.Code, "ProductUser", document.DocumentType);
                            setDocumentValue(model, document);
                            addProductDocument(document);
                            addProductUserKey(model, document.FileName, ProductKeyType.FileKey);
                        }
                    }
                    else return false;
                }
            }
            else
            {
                if (DateTime.Now < obj.EndEditTime || obj.EndEditTime == null)
                {
                    foreach (var deletedItem in oldProductUserDocuments)
                    {
                        var productKey = _productKeyService.GetAll().Where(a => a.Key == Encrypt(deletedItem.FileName) && a.ProductUserId == model.Id && a.ProductKeyType == ProductKeyType.FileKey && a.IsExpired == false).FirstOrDefault();

                        if (productKey != null)
                        {
                            var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == DocumentType.ProductUserKeyFiles).FirstOrDefault();
                            _documentHelper.DeleteFile("ProductUser", obj.Code, deleteChosenFile.FileName, "Orginal");
                            deleteProductDocument(deletedItem);

                            _productKeyService.Delete(productKey);
                            if (model.Stock > 0)
                                model.Stock = model.Stock - 1;
                        }
                    }
                }
                else
                    return false;
            }

            return true;
        }

        private void deleteProductDocument(Document deletedItem)
        {
            var document = _documentService.GetById(deletedItem.Id);
            if (document != null)
                _documentService.Delete(document);
        }

        private void loadProductTitle(AdminProductUserViewModel model)
        {
            model.ProductEnglishTitle = _productService.GetById(model.ProductId).EnglishTitle;
        }

        private void loadProductType(AdminProductUserViewModel model)
        {
            model.ProductType = _productService.GetById(model.ProductId).ProductType;
        }

        private void loadProductUserDocumentByAdmin(AdminProductUserViewModel model, bool editMode)
        {
            if (editMode)
            {
                var documentsList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductUserFiles).AsEnumerable();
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

        private void adminEditProductUserPrice(AdminProductUserViewModel model, ProductUser obj)
        {
            if (obj.Price != model.Price || obj.Currency != model.Currency)
            {
                var productUserPriceHistory = new ProductUserPriceHistory
                {
                    Id = Guid.NewGuid(),
                    ProductUserId = model.Id,
                    Price = model.Price,
                    CreatedDate = DateTime.Now,
                    Currency = model.Currency

                };
                _productUserPriceHistoryService.Add(productUserPriceHistory);
            }
        }

        private void addProductUserPriceHistory(SellerProductUserViewModel model)
        {
            var productUserPriceHistory = new ProductUserPriceHistory
            {
                Id = Guid.NewGuid(),
                ProductUserId = model.Id,
                Price = model.Price,
                CreatedDate = DateTime.Now,
                Currency = (Currency)model.Currency
            };
            _productUserPriceHistoryService.Add(productUserPriceHistory);
        }

        private void sendAcceptProductUserNotification(ProductUser productUser, string message)
        {
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = productUser.UserId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.AcceptProductUserTitle, productUser.Product.EnglishTitle),
                Message = message,
                NotificationType = NotificationType.AdminMessage,
                EntityType = EntityType.AcceptProductUserList,
                RelatedId = productUser.Id,
            };
            _notificationsService.SendNotification(model);
        }

        private void sendRejectProductUserNotification(ProductUser productUser, string message)
        {
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = productUser.UserId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.RejectProductTitle, productUser.Product.EnglishTitle),
                Message = message,
                NotificationType = NotificationType.AdminMessage,
                EntityType = EntityType.AcceptProductUserList,
                RelatedId = productUser.Id,
            };
            _notificationsService.SendNotification(model);
        }

        private void sendSuspendProductUserNotification(ProductUser productUser, string message)
        {
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = productUser.UserId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.SuspendProductTitle, productUser.Product.EnglishTitle),
                Message = message,
                NotificationType = NotificationType.AdminMessage,
                EntityType = EntityType.AcceptProductUserList,
                RelatedId = productUser.Id,
            };
            _notificationsService.SendNotification(model);
        }

        private void sendCreateSellerProductUserNotification(string productTitle, Guid productUserId)
        {
            var userList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            foreach (var adminUser in userList)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = adminUser.Id,
                    Date = DateTime.UtcNow,
                    Title = String.Format(NotificationMessageResource.RequestToCreateaProductUserTitle, productTitle),
                    Message = NotificationMessageResource.RequestToCreateaProductUserMessage,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.AcceptProductUserList,
                    RelatedId = productUserId,
                };
                _notificationsService.SendNotification(model);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Seller's Product");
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
                            Title = String.Format(NotificationMessageResource.RequestToCreateaProductUserTitle, productTitle),
                            Message = NotificationMessageResource.RequestToCreateaProductUserMessage,
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.AcceptProductUserList,
                            RelatedId = productUserId,
                        };
                        _notificationsService.SendNotification(model);
                    }
                }
            }
        }

        private void sendEditSellerProductUserNotification(string productTitle, Guid productUserId)
        {
            var userList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            foreach (var adminUser in userList)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = adminUser.Id,
                    Date = DateTime.UtcNow,
                    Title = String.Format(NotificationMessageResource.RequestToEditProductUserTitle, productTitle),
                    Message = NotificationMessageResource.RequestToEditProductUserMessage,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.AcceptProductUserList,
                    RelatedId = productUserId,
                };
                _notificationsService.SendNotification(model);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Seller's Product");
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
                            Title = String.Format(NotificationMessageResource.RequestToEditProductUserTitle, productTitle),
                            Message = NotificationMessageResource.RequestToEditProductUserMessage,
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.AcceptProductUserList,
                            RelatedId = productUserId,
                        };
                        _notificationsService.SendNotification(model);
                    }
                }
            }
        }

        private void sendRequestAddEditTimeProductUserNotification(string productTitle, Guid productUserId)
        {
            var userList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            foreach (var adminUser in userList)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = adminUser.Id,
                    Date = DateTime.UtcNow,
                    Title = String.Format(NotificationMessageResource.RequestToAddEditTimeProductUserTitle, productTitle),
                    Message = NotificationMessageResource.RequestToAddEditTimeProductUserMessage,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.EditProductUserList,
                    RelatedId = productUserId,
                };
                _notificationsService.SendNotification(model);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Seller's Product");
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
                            Title = String.Format(NotificationMessageResource.RequestToAddEditTimeProductUserTitle, productTitle),
                            Message = NotificationMessageResource.RequestToAddEditTimeProductUserMessage,
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.EditProductUserList,
                            RelatedId = productUserId,
                        };
                        _notificationsService.SendNotification(model);
                    }
                }
            }
        }

        private void sendAddEditTimeProductUserNotification(ProductUser productUser)
        {
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = productUser.UserId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.AddEditTimeProductUserTitle, productUser.Product.EnglishTitle),
                Message = NotificationMessageResource.AddEditTimeProductUserMessage,
                NotificationType = NotificationType.AdminMessage,
                EntityType = EntityType.EditProductUserList,
                RelatedId = productUser.Id,
            };
            _notificationsService.SendNotification(model);
        }

        private void findProductUserProfitRange(SellerProductUserViewModel model)
        {
            var profitRange = _profitRangeService.GetAll().Where(a => a.ProductId == model.ProductId).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
            if (profitRange != null)
            {
                addProductUserPriceByProfitRange(model, profitRange);
                model.ProfitRangeId = profitRange.Id;
            }
            else
            {
                var category = _productCategoryService.GetAll().Where(a => a.ProductId == model.ProductId);
                var categoryProfitRange = _profitRangeService.GetAll().Where(a => a.CategoryId != null && a.CategoryId != Guid.Empty);
                categoryProfitRange = categoryProfitRange.Join(category, a => a.CategoryId, b => b.CategoryId, (first, second) => first);
                if (categoryProfitRange.Any())
                {
                    var currentCategoryProfitRange = categoryProfitRange.OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                    addProductUserPriceByProfitRange(model, currentCategoryProfitRange);
                    model.ProfitRangeId = currentCategoryProfitRange.Id;
                }
                else
                {
                    var allProfitRange = _profitRangeService.GetAll().Where(a => (a.ProductId == null || a.ProductId == Guid.Empty) && (a.CategoryId == null || a.CategoryId == Guid.Empty)).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                    if (allProfitRange != null)
                    {
                        addProductUserPriceByProfitRange(model, allProfitRange);
                        model.ProfitRangeId = allProfitRange.Id;
                    }
                }
            }
        }

        private void loadProductUserProfitRange(SellerProductUserViewModel model)
        {
            if (model.ProfitRangeId != null && model.ProfitRangeId != Guid.Empty)
            {
                var profitRange = _profitRangeService.GetById((Guid)model.ProfitRangeId);
                if (profitRange != null)
                    reduceProductUserPriceByProfitRange(model, profitRange);
            }
        }

        private void loadProductUserProfitRange(AdminProductUserViewModel model)
        {
            if (model.ProfitRangeId != null && model.ProfitRangeId != Guid.Empty)
            {
                var profitRange = _profitRangeService.GetById((Guid)model.ProfitRangeId);
                if (profitRange != null)
                    reduceProductUserPriceByProfitRange(model, profitRange);
            }
        }

        private void updateProductUserProfitRange(SellerProductUserViewModel model)
        {
            if (model.ProfitRangeId != null && model.ProfitRangeId != Guid.Empty)
            {
                var profitRange = _profitRangeService.GetById((Guid)model.ProfitRangeId);
                if (profitRange != null)
                    addProductUserPriceByProfitRange(model, profitRange);
            }
        }

        private void updateProductUserProfitRange(AdminProductUserViewModel model)
        {
            if (model.ProfitRangeId != null && model.ProfitRangeId != Guid.Empty)
            {
                var profitRange = _profitRangeService.GetById((Guid)model.ProfitRangeId);
                if (profitRange != null)
                    addProductUserPriceByProfitRange(model, profitRange);
            }
        }

        private void addProductUserPriceByProfitRange(SellerProductUserViewModel model, ProfitRange profitRange)
        {
            if (profitRange.ProfitRangeType == ProfitRangeType.AdditionalAmount)
            {
                if (profitRange.IsSum)
                {

                    if (profitRange.Currency != model.Currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(profitRange.Currency, (Currency)model.Currency);
                        if (currencyExchange != null)
                            model.Price = model.Price + (profitRange.Rate * currencyExchange.Rate);
                    }
                    else
                        model.Price = model.Price + profitRange.Rate;
                }
                else
                    model.Price = model.Price + (model.Price * profitRange.Rate) / 100;
            }
        }

        private void addProductUserPriceByProfitRange(AdminProductUserViewModel model, ProfitRange profitRange)
        {
            if (profitRange.ProfitRangeType == ProfitRangeType.AdditionalAmount)
            {
                if (profitRange.IsSum)
                {

                    if (profitRange.Currency != model.Currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(profitRange.Currency, (Currency)model.Currency);
                        if (currencyExchange != null)
                            model.Price = model.Price + (profitRange.Rate * currencyExchange.Rate);
                    }
                    else
                        model.Price = model.Price + profitRange.Rate;
                }
                else
                    model.Price = model.Price + (model.Price * profitRange.Rate) / 100;
            }
        }

        private void reduceProductUserPriceByProfitRange(SellerProductUserViewModel model, ProfitRange profitRange)
        {
            if (profitRange.ProfitRangeType == ProfitRangeType.AdditionalAmount)
            {
                if (profitRange.IsSum)
                {
                    if (profitRange.Currency != model.Currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(profitRange.Currency, (Currency)model.Currency);
                        if (currencyExchange != null)
                            model.Price = model.Price - (profitRange.Rate * currencyExchange.Rate);
                    }
                    else
                        model.Price = model.Price - profitRange.Rate;
                }
                else
                {

                    float orginalPrice = (model.Price * 100) / (100 + profitRange.Rate);
                    model.Price = orginalPrice;
                }
            }
        }

        private void reduceProductUserPriceByProfitRange(AdminProductUserViewModel model, ProfitRange profitRange)
        {
            if (profitRange.ProfitRangeType == ProfitRangeType.AdditionalAmount)
            {
                if (profitRange.IsSum)
                {

                    if (profitRange.Currency != model.Currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(profitRange.Currency, (Currency)model.Currency);
                        if (currencyExchange != null)
                            model.Price = model.Price - (profitRange.Rate * currencyExchange.Rate);
                    }
                    else
                        model.Price = model.Price - profitRange.Rate;
                }
                else
                {
                    float orginalPrice = (model.Price * 100) / (100 + profitRange.Rate);
                    model.Price = orginalPrice;
                }
            }
        }

        private void loadCurrentUserInformation(ProductUserDetailViewModel model)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                model.UserType = user.UserType;
                if (user.UserType == UserType.SubAdmin)
                    model.UserRoles = _entityHelper.GetUserRoles(user.Id);
            }
        }

        private void uploadKeyFromClipboard(SellerProductUserViewModel model)
        {
            var keys = model.KeyFromClipboard.Split("\n");
            var distinctKeys = keys.Distinct().ToArray();
            foreach (var item in distinctKeys)
            {
                if (!string.IsNullOrEmpty(item))
                {
                    addProductUserKey(model, item, ProductKeyType.TextKey);
                }
            }
        }

        private void uploadKeyFromFile(SellerProductUserViewModel model)
        {
            if (model.ProductKeyFileList != null && !string.IsNullOrEmpty(model.ProductKeyFileList.Base64Content))
            {
                string line;
                var keys = new List<string>();

                string convert = model.ProductKeyFileList.Base64Content.Replace("data:text/plain;base64,", String.Empty);

                byte[] keyBytes = Convert.FromBase64String(convert);

                var file = new StreamReader(new MemoryStream(keyBytes));

                while ((line = file.ReadLine()) != null)
                {
                    if (!string.IsNullOrEmpty(line))
                        keys.Add(line);
                }

                var distinctKeys = keys.Distinct().ToArray();

                foreach (var item in distinctKeys)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        addProductUserKey(model, item, ProductKeyType.TextKey);
                    }
                }

                file.Close();
            }
        }

        private void checkProductUserOrder(AdminProductUserViewModel model)
        {
            var orderItems = _orderItemService.GetAll().Where(a => a.ProductUserId == model.Id).FirstOrDefault();
            if (orderItems != null)
                model.HasOrder = true;
        }

        private void checkProductUserOrder(SellerProductUserViewModel model)
        {
            var orderItems = _orderItemService.GetAll().Where(a => a.ProductUserId == model.Id).FirstOrDefault();
            if (orderItems != null)
                model.HasOrder = true;
        }

        private void checkProductUserHasKey(SellerProductUserViewModel model)
        {
            var productKeys = _productKeyService.GetAll().Where(a => a.ProductUserId == model.Id);

            if (productKeys.Any())
                model.HasKey = true;

            var hasProductUserKeys = productKeys.Where(a => a.IsExpired == false);

            if (hasProductUserKeys.Any())
                model.HasProductUserKeys = true;
        }

        private void checkProductUserHasKey(AdminProductUserViewModel model)
        {
            var productKeys = _productKeyService.GetAll().Where(a => a.ProductUserId == model.Id);

            if (productKeys.Any())
                model.HasKey = true;
        }

        private void addProductUserKeyFiles(SellerProductUserViewModel model)
        {
            if (model.ProductKeyFiles != null && model.ProductKeyFiles.ItemsList != null)
            {
                foreach (var item in model.ProductKeyFiles.ItemsList)
                {
                    var newFileName = Guid.NewGuid().ToString();
                    item.FileName = newFileName + "-" + item.FileName;

                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.ProductUserKeyFiles;
                    document = _documentHelper.UploadFile(document, item, model.Code, "ProductUser", document.DocumentType);
                    setDocumentValue(model, document);
                    addProductDocument(document);
                    addProductUserKey(model, document.FileName, ProductKeyType.FileKey);
                }
            }
        }

        private void addProductUserKey(SellerProductUserViewModel model, string key, ProductKeyType productKeyType)
        {
            var encryptedKey = Encrypt(key);

            if (encryptedKey != null && encryptedKey != key)
            {
                var productKeyItem = new ProductKey
                {
                    Id = Guid.NewGuid(),
                    Key = encryptedKey,
                    ProductUserId = model.Id,
                    ProductKeyType = productKeyType
                };

                var productKey = Mapper.Map<ProductKey>(productKeyItem);
                _productKeyService.Add(productKey);
                model.Stock = model.Stock + 1;
            }
        }

        private void loadProductUserKeyFiles(SellerProductUserViewModel model)
        {
            var documentsList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductUserKeyFiles).AsEnumerable();
            if (documentsList.Any())
            {
                var fileProductKeyList = _productKeyService.GetAll().Where(a => a.IsExpired == false && a.ProductUserId == model.Id && a.ProductKeyType == ProductKeyType.FileKey).AsEnumerable();
                if (fileProductKeyList.Any())
                {
                    documentsList = fileProductKeyList.Join(documentsList, a => Decrypt(a.Key, true), b => b.FileName, (first, second) => second).AsEnumerable();

                    var newDocumentsList = documentsList.GroupBy(g => g.Id).Select(g => g.First()).ToList();

                    model.ProductKeyFiles = new MultiFileUploadViewModel(newDocumentsList.AsEnumerable());
                    foreach (var item in model.ProductKeyFiles.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.ProductKeyFiles = new MultiFileUploadViewModel();
            }
            else
                model.ProductKeyFiles = new MultiFileUploadViewModel();
        }

        private void loadProductUserKeyFiles(AdminProductUserViewModel model)
        {
            var documentsList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductUserKeyFiles).AsEnumerable();
            if (documentsList.Any())
            {
                var fileProductKeyList = _productKeyService.GetAll().Where(a => a.IsExpired == false && a.ProductUserId == model.Id && a.ProductKeyType == ProductKeyType.FileKey).AsEnumerable();
                if (fileProductKeyList.Any())
                {
                    documentsList = fileProductKeyList.Join(documentsList, a => Decrypt(a.Key, true), b => b.FileName, (first, second) => second).AsEnumerable();

                    var newDocumentsList = documentsList.GroupBy(g => g.Id).Select(g => g.First()).ToList();

                    model.ProductKeyFiles = new MultiFileUploadViewModel(newDocumentsList.AsEnumerable());
                    foreach (var item in model.ProductKeyFiles.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.ProductKeyFiles = new MultiFileUploadViewModel();
            }
            else
                model.ProductKeyFiles = new MultiFileUploadViewModel();
        }

        private void loaditemUnitList(SellerProductUserViewModel model)
        {
            var itemUnitList = new List<SelectListItem>();
            itemUnitList.Add(new SelectListItem("1 ", "1"));
            itemUnitList.Add(new SelectListItem("10 ", "10"));
            itemUnitList.Add(new SelectListItem("100 ", "100"));
            itemUnitList.Add(new SelectListItem("1'000 (1 thousand) ", "1000"));
            itemUnitList.Add(new SelectListItem("10'000 (10 thousand) ", "10000"));
            itemUnitList.Add(new SelectListItem("100'000 (100 thousand) ", "100000"));
            itemUnitList.Add(new SelectListItem("1'000'000 (1 million)", "1000000"));
            itemUnitList.Add(new SelectListItem("10'000'000 (10 million)", "10000000"));
            itemUnitList.Add(new SelectListItem("100'000'000 (100 million", "100000000"));
            itemUnitList.Add(new SelectListItem("1'000'000'000 (1 billion)", "1000000000"));

            model.ItemUnitList = itemUnitList;
        }

        private void loaditemUnitList(AdminProductUserViewModel model)
        {
            var itemUnitList = new List<SelectListItem>();
            itemUnitList.Add(new SelectListItem("1 ", "1"));
            itemUnitList.Add(new SelectListItem("10 ", "10"));
            itemUnitList.Add(new SelectListItem("100 ", "100"));
            itemUnitList.Add(new SelectListItem("1'000 (1 thousand) ", "1000"));
            itemUnitList.Add(new SelectListItem("10'000 (10 thousand) ", "10000"));
            itemUnitList.Add(new SelectListItem("100'000 (100 thousand) ", "100000"));
            itemUnitList.Add(new SelectListItem("1'000'000 (1 million)", "1000000"));
            itemUnitList.Add(new SelectListItem("10'000'000 (10 million)", "10000000"));
            itemUnitList.Add(new SelectListItem("100'000'000 (100 million", "100000000"));
            itemUnitList.Add(new SelectListItem("1'000'000'000 (1 billion)", "1000000000"));

            model.ItemUnitList = itemUnitList;
        }

        private void loadProductUserParameters(SellerProductUserViewModel model)
        {
            model.ProductUserParameters = JsonConvert.DeserializeObject<List<ProductUserParametersViewModel>>(model.ParametersValue);

            model.ProductUserParameters.RemoveAll(item => item == null);

            foreach (var item in model.ProductUserParameters)
            {
                item.Items.RemoveAll(a => a == null);
            }

            model.ProductUserParameters = model.ProductUserParameters.OrderBy(a => a.Index).ToList();
        }

        private void loadProductUserParameters(AdminProductUserViewModel model, string parametersValue)
        {
            model.ProductUserParameters = JsonConvert.DeserializeObject<List<ProductUserParametersViewModel>>(parametersValue);

            model.ProductUserParameters.RemoveAll(item => item == null);

            foreach (var item in model.ProductUserParameters)
            {
                item.Items.RemoveAll(a => a == null);
            }

            model.ProductUserParameters = model.ProductUserParameters.OrderBy(a => a.Index).ToList();
        }

        private void settingProductUserParametersValue(SellerProductUserViewModel model)
        {
            model.ProductUserParameters = JsonConvert.DeserializeObject<List<ProductUserParametersViewModel>>(model.ParametersValue);

            model.ProductUserParameters.RemoveAll(item => item == null);

            foreach (var item in model.ProductUserParameters)
            {
                item.Items.RemoveAll(a => a == null);
            }

            model.ProductUserParameters = model.ProductUserParameters.OrderBy(a => a.Index).ToList();

            model.ParametersValue = JsonConvert.SerializeObject(model.ProductUserParameters);
        }

        private bool checkIsPreOrderProduct(Guid productId)
        {
            var product = _productService.GetById(productId);

            var isPreOrder = false;

            if (product.ReleaseDate >= DateTime.Now && product.IsPreorder == true)
                isPreOrder = true;

            return isPreOrder;
        }

        private void checkNumOfKeyMustBeAdded(SellerProductUserViewModel model)
        {
            var orderItemList = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.Paid && a.ProductUserId == model.Id && (a.ProductKeyId == null || a.ProductKeyId == Guid.Empty));

            if (orderItemList.Any())
                model.NumOfKeyMustBeAdded = orderItemList.Count() + model.Stock;
            else
            {
                var productKeyList = _productKeyService.GetAll().Where(a => a.ProductUserId == model.Id);

                if (productKeyList.Count() == 0)
                    model.NumOfKeyMustBeAdded = model.Stock;
            }
        }

        private bool setOrderItemKey(ProductUser model)
        {
            var isValid = true;

            var orderItemList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.ProductUserId == model.Id && a.OrderStatus == OrderStatus.Paid && (a.ProductKeyId == null || a.ProductKeyId == Guid.Empty));

            var previousProductKey = new List<ProductKey>();

            if (orderItemList.Any())
            {
                foreach (var orderItem in orderItemList)
                {
                    var productKey = _productKeyService.GetAll().Where(a => a.ProductUserId == model.Id && a.IsExpired == false).ToList();

                    if (previousProductKey.Count() > 0)
                        productKey = productKey.Except(previousProductKey).ToList();

                    if (productKey.Any())
                    {
                        var currentProductKey = productKey.FirstOrDefault();

                        orderItem.ProductKeyId = currentProductKey.Id;
                        currentProductKey.IsExpired = true;
                        previousProductKey.Add(currentProductKey);

                        model.Stock = model.Stock - 1;

                        var user = _userService.GetById(orderItem.Order.UserId);

                        if (user != null && user.IsSuspended == false)
                            setPurchaseReleasePreOrderProductEmail(model.ProductId, user, Decrypt(currentProductKey.Key, true));
                    }
                    else
                        isValid = false;
                }
            }

            var currentProductKeyList = _productKeyService.GetAll().Where(a => a.ProductUserId == model.Id && a.IsExpired == false).ToList();

            if (previousProductKey.Count() > 0)
                currentProductKeyList = currentProductKeyList.Except(previousProductKey).ToList();

            model.Stock = currentProductKeyList.Count();

            return isValid;
        }

        private void setPurchaseReleasePreOrderProductEmail(Guid productId, User user, string key)
        {
            var callBackUrl = Url.Action("Index", "Order", values: new { Area = "Customer" }, protocol: Request.Scheme);

            var model = new OutOfStockEmailViewModel
            {
                SellerEmail = user.Email,
                SellerName = user.EnglishName,
                PageLink = callBackUrl,
            };

            var product = _productService.GetById(productId);

            var productModel = new GeneralOrderViewModel
            {
                Title = product.EnglishTitle,
                VariablePriceProductContent = key
            };

            model.ProductList.Add(productModel);

            sendPurchaseReleasePreOrderProductEmail(model);
        }

        private void sendPurchaseReleasePreOrderProductEmail(OutOfStockEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("PurchaseReleasePreOrderProductEmail", model);
            _emailSender.SendEmailAsync(model.SellerEmail, "Receipt of your purchase", viewHtml.Result, null);
        }
        #endregion
    }
}