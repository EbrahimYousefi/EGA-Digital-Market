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
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Setting
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class SliderController : BaseController
    {
        private ISliderService _sliderService;
        private IProductService _productService;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private IUnitOfWork _uow;
        public SliderController(
            ISliderService sliderService,
            IProductService productService,
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            IUnitOfWork uow)
        {
            _sliderService = sliderService;
            _productService = productService;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var sliderList = _sliderService.GetAll().Include(a => a.Product).AsQueryable();
            if (!string.IsNullOrEmpty(filterParameters))
                sliderList = sliderFilter(filterParameters, sliderList);

            var pagesCount = await getPagesCount(sliderList);
            sliderList = sliderList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<SliderViewModelList>>(sliderList);
            var awroGridNuilder = new Agrin2GridBuilder<SliderViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Slider> sliderFilter(string filterParameters, IQueryable<Slider> sliderList)
        {
            sliderList = sliderList.Where(c => c.EnglishTitle.ToString().Equals(filterParameters.ToLower())
                                            || c.ArabicTitle.ToString().Equals(filterParameters.ToLower())
                                            || c.KurdishTitle.ToString().Equals(filterParameters.ToLower())
                                            || c.RussianTitle.ToString().Equals(filterParameters.ToLower()));
            return sliderList;
        }

        private async Task<int> getPagesCount(IQueryable<Slider> sliderList)
        {
            var sliderCount = await sliderList.CountAsync();
            var pagesCount = sliderCount / ElementsCountPerPage + (sliderCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public async Task<IActionResult> Create()
        {
            var model = new SliderViewModel();
            await setSliderCode(model);
            loadProductList(model, false);
            loadProductDocument(model, false);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SliderViewModel model)
        {
            if (ModelState.IsValid)
            {
                await setSliderCode(model);

                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                if (!string.IsNullOrEmpty(model.Link) && model.ProductId != null && model.ProductId != Guid.Empty)
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.SliderErrorMessageOne });

                if (string.IsNullOrEmpty(model.Link) && model.ProductId == null || model.ProductId == Guid.Empty)
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.SliderErrorMessageTwo });

                if ((model.MobileViewImage != null && model.MobileViewImage.ItemsList.Count() > 1) || (model.WebViewImage != null && model.WebViewImage.ItemsList.Count() > 1))
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.SliderErrorMessageThree });

                if (model.WebViewImage != null && model.WebViewImage.ItemsList.Count() > 0 && model.MobileViewImage != null && model.MobileViewImage.ItemsList.Count() > 0)
                {
                    uploadSliderDocument(model.WebViewImage, model.Id, model.Code, DocumentType.SliderWebViewImage);
                    uploadSliderDocument(model.MobileViewImage, model.Id, model.Code, DocumentType.SliderMobileViewImage);
                }
                else
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.SliderErrorMessageFour });

                var obj = Mapper.Map<Slider>(model);
                obj.CreatedDate = DateTime.Now;
                _sliderService.Add(obj);
                _uow.Save();

                return Json(new { success = true, message = CompanyResource.SliderAddedSuccessfully });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _sliderService.GetById(id);
            var model = Mapper.Map<SliderViewModel>(obj);
            loadProductList(model, true);
            loadProductDocument(model, true);
            model.IsEdit = true;
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(SliderViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                if (!string.IsNullOrEmpty(model.Link) && model.ProductId != null && model.ProductId != Guid.Empty)
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.SliderErrorMessageOne});

                if (string.IsNullOrEmpty(model.Link) && model.ProductId == null || model.ProductId == Guid.Empty)
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.SliderErrorMessageTwo });

                if ((model.MobileViewImage != null && model.MobileViewImage.ItemsList.Count() > 1) || (model.WebViewImage != null && model.WebViewImage.ItemsList.Count() > 1))
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.SliderErrorMessageThree });

                if (model.WebViewImage != null && model.WebViewImage.ItemsList.Count() > 0 && model.MobileViewImage != null && model.MobileViewImage.ItemsList.Count() > 0)
                {
                    updateSliderDocument(model.WebViewImage, model.Id, model.Code, DocumentType.SliderWebViewImage);
                    updateSliderDocument(model.MobileViewImage, model.Id, model.Code, DocumentType.SliderMobileViewImage);
                }
                else
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.SliderErrorMessageFour });

                var obj = _sliderService.GetById(model.Id);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.SliderEditedSuccessfully });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _sliderService.GetById(id);
            if (obj != null)
            {
                try
                {
                    deleteAllSliderDocuments(obj.Id, obj.Code);
                    _sliderService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = CompanyResource.SliderDeletedSuccessfully });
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
        private async Task setSliderCode(SliderViewModel model)
        {
            var existCode = _sliderService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _sliderService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _sliderService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _sliderService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 100001;
        }

        private void loadProductList(SliderViewModel model, bool isEdit)
        {
            var productList = _productService.GetAll().Where(a => a.Status == Status.Accepted && a.IsDeleted == false);
            if (productList.Any())
                model.ProductList = productList.Select(a => new { a.Id, Title = a.EnglishTitle }).ConvertForDropdown();

            if (isEdit && model.ProductId != null && model.ProductId != Guid.Empty)
                model.ProductId = _productService.GetById((Guid)model.ProductId).Id;
        }

        protected void loadProductDocument(SliderViewModel model, bool isEdit)
        {
            if (isEdit)
            {
                var webViewImage = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.SliderWebViewImage).AsEnumerable();
                if (webViewImage.Any())
                {
                    model.WebViewImage = new MultiFileUploadViewModel(webViewImage.AsEnumerable());
                    foreach (var item in model.WebViewImage.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.WebViewImage = new MultiFileUploadViewModel();

                var moblieViewImage = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.SliderMobileViewImage).AsEnumerable();
                if (moblieViewImage.Any())
                {
                    model.MobileViewImage = new MultiFileUploadViewModel(moblieViewImage.AsEnumerable());
                    foreach (var item in model.MobileViewImage.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.MobileViewImage = new MultiFileUploadViewModel();
            }
            else
            {
                model.WebViewImage = new MultiFileUploadViewModel();
                model.MobileViewImage = new MultiFileUploadViewModel();
            }
        }

        private void deleteAllSliderDocuments(Guid id, int sliderCode)
        {
            var sliderDocuments = _documentService.GetAll().Where(a => a.RelatedId == id).AsEnumerable();
            if (sliderDocuments.Any())
            {
                _documentHelper.DeleteFolder("Slider", sliderCode);
                foreach (var sliderDocumentItem in sliderDocuments)
                    deleteSliderDocument(sliderDocumentItem);
            }
        }

        private void deleteSliderDocument(Document deletedItem)
        {
            var document = _documentService.GetById(deletedItem.Id);
            if (document != null)
                _documentService.Delete(document);
        }

        private void uploadSliderDocument(MultiFileUploadViewModel documents, Guid sliderId, int sliderCode, DocumentType documentType)
        {
            if (documents != null && documents.ItemsList != null)
            {
                foreach (var item in documents.ItemsList)
                {
                    var document = new DocumentViewModel();
                    document.DocumentType = documentType;
                    document = _documentHelper.UploadFile(document, item, sliderCode, "Slider", document.DocumentType);
                    setDocumentValue(sliderId, document);
                    addSliderDocument(document);
                }
            }
        }

        private void setDocumentValue(Guid id, DocumentViewModel document)
        {
            document.EntityName = "Slider";
            document.RelatedId = id;
        }

        private void addSliderDocument(DocumentViewModel document)
        {
            var obj = Mapper.Map<Document>(document);
            _documentService.Add(obj);
        }

        private void updateSliderDocument(MultiFileUploadViewModel documents, Guid sliderId, int sliderCode, DocumentType documentType)
        {
            var oldSliderDocuments = _documentService.GetAll().Where(c => c.RelatedId == sliderId && c.DocumentType == documentType).AsEnumerable();
            if (documents != null && documents.ItemsList != null)
            {
                var existItems = documents.ItemsList.Join(oldSliderDocuments, c => c.Id, c => c.Id, (first, second) => second);
                var notExistItems = oldSliderDocuments.Except(existItems);
                if (notExistItems.Count() > 0)
                {
                    foreach (var deletedItem in notExistItems)
                    {
                        var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == documentType).FirstOrDefault();
                        _documentHelper.DeleteFile("Slider", sliderCode, deleteChosenFile.FileName, "Orginal");
                        deleteSliderDocument(deletedItem);
                    }
                }

                var sharedList = documents.ItemsList.Join(oldSliderDocuments, c => c.Id, c => c.Id, (first, second) => first);
                var mustBeAddedList = documents.ItemsList.Except(sharedList);
                if (mustBeAddedList.Count() > 0)
                {
                    foreach (var addedItem in mustBeAddedList)
                    {
                        var document = new DocumentViewModel();
                        document.DocumentType = documentType;
                        document = _documentHelper.UploadFile(document, addedItem, sliderCode, "Slider", document.DocumentType);
                        setDocumentValue(sliderId, document);
                        addSliderDocument(document);
                    }
                }
            }
            else
            {
                foreach (var deletedItem in oldSliderDocuments)
                {
                    var deleteChosenFile = _documentService.GetAll().Where(a => a.Id == deletedItem.Id && a.DocumentType == documentType).FirstOrDefault();
                    _documentHelper.DeleteFile("Slider", sliderCode, deleteChosenFile.FileName, "Orginal");
                    deleteSliderDocument(deletedItem);
                }
            }
        }
        #endregion
    }
}
