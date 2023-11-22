using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Sale.ProfitRange;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.CategoryHelper;
using DGS.UI.Helper.EntityHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Sale
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class ProfitRangeController : BaseController
    {
        private IProfitRangeService _profitRangeService;
        private IProfitRangeHistoryService _profitRangeHistoryService;
        private IProductService _productService;
        private IProductUserService _productUserService;
        private IProductCategoryService _productCategoryService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private ICategoryHelper _categoryHelper;
        private IEntityHelper _entityHelper;
        private IUnitOfWork _uow;
        public ProfitRangeController(
            IProfitRangeService profitRangeService,
            IProfitRangeHistoryService profitRangeHistoryService,
            IProductService productService,
            IProductUserService productUserService,
            IProductCategoryService productCategoryService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            ICategoryHelper categoryHelper,
            IEntityHelper entityHelper,
            IUnitOfWork uow)
        {
            _profitRangeService = profitRangeService;
            _profitRangeHistoryService = profitRangeHistoryService;
            _productService = productService;
            _productUserService = productUserService;
            _productCategoryService = productCategoryService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _categoryHelper = categoryHelper;
            _entityHelper = entityHelper;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var profitRangesList = _profitRangeService.GetAll().Include(a => a.Product).Include(a => a.Category).OrderByDescending(a => a.CreatedDate).AsQueryable();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                profitRangesList = profitRangeFilter(filterParameters, profitRangesList);
            }
            var pagesCount = await getPagesCount(profitRangesList);
            profitRangesList = profitRangesList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<ProfitRangeViewModelList>>(profitRangesList);
            var awroGridNuilder = new Agrin2GridBuilder<ProfitRangeViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<ProfitRange> profitRangeFilter(string filterParameters, IQueryable<ProfitRange> profitRangesList)
        {
            if (filterParameters.ToLower().Equals("private"))
                profitRangesList = profitRangesList.Where(a => a.Product.IsPrivate == true);
            else
            {
                profitRangesList = profitRangesList.Where(c => c.Rate.Equals(filterParameters.ToLower())
                                                            || c.Product.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                                            || c.Category.EnglishTitle.ToLower().Contains(filterParameters.ToLower()));
            }

            return profitRangesList;
        }

        private async Task<int> getPagesCount(IQueryable<ProfitRange> profitRangesList)
        {
            var tagsCount = await profitRangesList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new ProfitRangeViewModel();
            loadProduct(model);
            loadCategory(model);
            loadCurrency(model);
            loadApplyTo(model);

            model.ProfitRangeType = ProfitRangeType.AdditionalAmount;

            return View(model);
        }

        [HttpPost]
        
        public IActionResult Create(ProfitRangeViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.ProfitRangeType = ProfitRangeType.AdditionalAmount;

                if (model.ApplyTo == ApplyTo.SpecificProduct)
                {
                    var existProductProfitRange = _profitRangeService.GetAll().Where(a => a.ProductId == model.ProductId).FirstOrDefault();
                    if (existProductProfitRange != null)
                        return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.ProfitRangeDefinedProduct });
                }
                else if (model.ApplyTo == ApplyTo.SpecificCategory)
                {
                    var existCategoryProfitRange = _profitRangeService.GetAll().Where(a => a.CategoryId == model.CategoryId).FirstOrDefault();
                    if (existCategoryProfitRange != null)
                        return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.ProfitRangeDefinedCategory });
                }

                checkApplyTo(model);
                applyProfitRange(model);
                var obj = Mapper.Map<ProfitRange>(model);
                obj.CreatedDate = DateTime.Now;
                addProfitRangeHistory(model);
                _profitRangeService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = ProfitRangeResource.ProfitRangeSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _profitRangeService.GetById(id);
            var model = Mapper.Map<ProfitRangeViewModel>(obj);
            if (model.ProductId != null && model.ProductId != Guid.Empty)
                model.ApplyTo = ApplyTo.SpecificProduct;
            else if (model.CategoryId != null && model.CategoryId != Guid.Empty)
                model.ApplyTo = ApplyTo.SpecificCategory;
            else
                model.ApplyTo = ApplyTo.AllProduct;

            loadProduct(model);
            loadCategory(model);
            loadCurrency(model);
            loadApplyTo(model);

            model.IsEdit = true;
            return View("Create", model);
        }

        [HttpPost]  
        public IActionResult Edit(ProfitRangeViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.ProfitRangeType = ProfitRangeType.AdditionalAmount;

                checkApplyTo(model);
                var obj = _profitRangeService.GetById(model.Id);

                if (model.ApplyTo == ApplyTo.AllProduct)
                {
                    if (model.Currency != obj.Currency)
                        return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.YouNotAllowedEditSection });
                }
                else if (model.ApplyTo == ApplyTo.SpecificCategory)
                {
                    if (model.Currency != obj.Currency || model.CategoryId != obj.CategoryId)
                        return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.YouNotAllowedEditSection });
                }
                else if (model.ApplyTo == ApplyTo.SpecificProduct)
                {
                    if (model.Currency != obj.Currency || model.ProductId != obj.ProductId)
                        return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.YouNotAllowedEditSection });
                }

                if (model.Rate != obj.Rate)
                    addProfitRangeHistory(model);

                bool isChange = checkProfitRangeChange(model, obj);
                if (isChange)
                    applyProfitRange(model);

                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = ProfitRangeResource.ProfitRangeEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _profitRangeService.GetById(id);
            if (obj != null)
            {
                try
                {
                    _profitRangeService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = ProfitRangeResource.ProfitRangeDeletedSuccessfully });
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

        #region Other Function
        private void loadProduct(ProfitRangeViewModel model)
        {
            var publicProduct = _productService.GetAll().Where(a => a.Status == Status.Accepted && a.IsPrivate == false).ToList();
            var privateProduct = _productService.GetAll().Where(a => a.Status == Status.Accepted && a.IsPrivate == true).ToList();
            privateProduct = privateProduct.Select(c => { c.EnglishTitle = c.EnglishTitle + " - Private"; return c; }).ToList();

            var allProduct = new List<Product>();
            allProduct.AddRange(publicProduct);
            allProduct.AddRange(privateProduct);

            model.ProductList = allProduct.Select(a => new { a.Id, Title = a.EnglishTitle }).ConvertForDropdown();
        }

        private void loadCategory(ProfitRangeViewModel model)
        {
            var lastLevelCategory = _categoryHelper.GetLastLevelCategory();
            model.CategoryList = lastLevelCategory.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
        }

        private void loadCurrency(ProfitRangeViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }

        private void loadApplyTo(ProfitRangeViewModel model)
        {
            model.ApplyToList = ListHelper.GetEnumItems<ApplyTo>(withSelecteItems: true);
        }

        private void checkApplyTo(ProfitRangeViewModel model)
        {
            if (model.ApplyTo == ApplyTo.AllProduct)
            {
                model.CategoryId = null;
                model.ProductId = null;
            }
            else if (model.ApplyTo == ApplyTo.SpecificProduct)
                model.CategoryId = null;
            else if (model.ApplyTo == ApplyTo.SpecificCategory)
                model.ProductId = null;
        }

        private void applyProfitRange(ProfitRangeViewModel model)
        {
            if (model.ApplyTo == ApplyTo.AllProduct)
            {
                var productUserList = _productUserService.GetAll();
                if (productUserList.Any())
                {
                    foreach (var productUserItem in productUserList)
                    {
                        if (productUserItem.ProfitRangeId == null || productUserItem.ProfitRangeId == Guid.Empty)
                        {
                            addProductUserPriceByProfitRange(productUserItem, model);
                            productUserItem.ProfitRangeId = model.Id;
                        }
                        else
                        {
                            var profitRange = _profitRangeService.GetById((Guid)productUserItem.ProfitRangeId);
                            if (profitRange != null)
                            {
                                if ((profitRange.CategoryId == null || profitRange.CategoryId == Guid.Empty) && (profitRange.ProductId == null || profitRange.ProductId == Guid.Empty))
                                {
                                    reduceProductUserPriceByProfitRange(productUserItem, profitRange);
                                    addProductUserPriceByProfitRange(productUserItem, model);
                                    productUserItem.ProfitRangeId = model.Id;
                                }
                            }
                        }
                    }
                }
            }
            else if (model.ApplyTo == ApplyTo.SpecificCategory)
            {
                var productCategoryList = _productCategoryService.GetAll().Where(a => a.CategoryId == model.CategoryId);
                if (productCategoryList.Any())
                {
                    var productUserList = _productUserService.GetAll();
                    productUserList = productUserList.Join(productCategoryList, a => a.ProductId, b => b.ProductId, (first, second) => first);
                    if (productUserList.Any())
                    {
                        foreach (var productUserItem in productUserList)
                        {
                            if (productUserItem.ProfitRangeId == null || productUserItem.ProfitRangeId == Guid.Empty)
                            {
                                addProductUserPriceByProfitRange(productUserItem, model);
                                productUserItem.ProfitRangeId = model.Id;
                            }
                            else
                            {
                                var profitRange = _profitRangeService.GetById((Guid)productUserItem.ProfitRangeId);
                                if (profitRange != null)
                                {
                                    if (profitRange.ProductId == null || profitRange.ProductId == Guid.Empty)
                                    {
                                        reduceProductUserPriceByProfitRange(productUserItem, profitRange);
                                        addProductUserPriceByProfitRange(productUserItem, model);
                                        productUserItem.ProfitRangeId = model.Id;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else if (model.ApplyTo == ApplyTo.SpecificProduct)
            {
                var productUserList = _productUserService.GetAll().Where(a => a.ProductId == model.ProductId);
                if (productUserList.Any())
                {
                    foreach (var productUserItem in productUserList)
                    {
                        if (productUserItem.ProfitRangeId == null || productUserItem.ProfitRangeId == Guid.Empty)
                        {
                            addProductUserPriceByProfitRange(productUserItem, model);
                            productUserItem.ProfitRangeId = model.Id;
                        }
                        else
                        {
                            var profitRange = _profitRangeService.GetById((Guid)productUserItem.ProfitRangeId);
                            if (profitRange != null)
                            {
                                reduceProductUserPriceByProfitRange(productUserItem, profitRange);
                                addProductUserPriceByProfitRange(productUserItem, model);
                                productUserItem.ProfitRangeId = model.Id;
                            }
                        }
                    }
                }
            }
        }

        private void addProductUserPriceByProfitRange(ProductUser productUser, ProfitRangeViewModel profitRange)
        {
            if (profitRange.ProfitRangeType == ProfitRangeType.AdditionalAmount)
            {
                if (profitRange.IsSum)
                {
                    if (profitRange.Currency != productUser.Currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(profitRange.Currency, productUser.Currency);
                        if (currencyExchange != null)
                            productUser.Price = productUser.Price + (profitRange.Rate * currencyExchange.Rate);
                    }
                    else
                        productUser.Price = productUser.Price + profitRange.Rate;
                }
                else
                    productUser.Price = productUser.Price + (productUser.Price * profitRange.Rate) / 100;

                addProductUserPriceHistory(productUser);
            }
        }

        private void reduceProductUserPriceByProfitRange(ProductUser productUser, ProfitRange profitRange)
        {
            if (profitRange.ProfitRangeType == ProfitRangeType.AdditionalAmount)
            {
                if (profitRange.IsSum)
                {

                    if (profitRange.Currency != productUser.Currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(profitRange.Currency, productUser.Currency);
                        if (currencyExchange != null)
                            productUser.Price = productUser.Price - (profitRange.Rate * currencyExchange.Rate);
                    }
                    else
                        productUser.Price = productUser.Price - profitRange.Rate;
                }
                else
                {
                    float orginalPrice = (productUser.Price * 100) / (100 + profitRange.Rate);
                    productUser.Price = orginalPrice;
                }
            }
        }

        private void addProductUserPriceHistory(ProductUser productUser)
        {
            var productUserPriceHistory = new ProductUserPriceHistory
            {
                Id = Guid.NewGuid(),
                ProductUserId = productUser.Id,
                Price = productUser.Price,
                CreatedDate = DateTime.Now,
                Currency = productUser.Currency
            };
            _productUserPriceHistoryService.Add(productUserPriceHistory);
        }

        private bool checkProfitRangeChange(ProfitRangeViewModel model, ProfitRange profitRange)
        {
            if (model.IsPercentage != profitRange.IsPercentage || model.IsSum != profitRange.IsSum
                || model.ProductId != profitRange.ProductId || model.CategoryId != profitRange.CategoryId
                || model.Currency != profitRange.Currency || model.ProfitRangeType != profitRange.ProfitRangeType
                || model.Rate != profitRange.Rate)
                return true;
            else
                return false;
        }

        private void addProfitRangeHistory(ProfitRangeViewModel obj)
        {
            var profitRangeHistory = new ProfitRangeHistory
            {
                Id = Guid.NewGuid(),
                CreatedDate = DateTime.Now,
                ProfitRangeId = obj.Id,
                Rate = obj.Rate
            };

            _profitRangeHistoryService.Add(profitRangeHistory);
        }
        #endregion
    }
}
