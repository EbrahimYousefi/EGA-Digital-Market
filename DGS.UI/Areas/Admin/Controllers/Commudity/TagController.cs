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
using DGS.Resource.Resource.Admin.Commudity.Tag;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Commudity
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class TagController : BaseController
    {
        private ITagService _tagService;
        private IDocumentService _documentService;
        private IDocumentHelper _documentHelper;
        private IUnitOfWork _uow;
        public TagController(
            ITagService tagService,
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            IUnitOfWork uow)
        {
            _tagService = tagService;
            _documentService = documentService;
            _documentHelper = documentHelper;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var tagsList = _tagService.GetAll();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                tagsList = tagFilter(filterParameters, tagsList);
            }
            var pagesCount = await getPagesCount(tagsList);
            tagsList = tagsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<TagViewModelList>>(tagsList);
            var awroGridNuilder = new Agrin2GridBuilder<TagViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Tag> tagFilter(string filterParameters, IQueryable<Tag> tagsList)
        {
            tagsList = tagsList.Where(c => c.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.KurdishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.ArabicTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.RussianTitle.ToLower().Contains(filterParameters.ToLower()));
            return tagsList;
        }

        private async Task<int> getPagesCount(IQueryable<Tag> tagsList)
        {
            var tagsCount = await tagsList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public async Task<IActionResult> Create()
        {
            var model = new TagViewModel();
            loadTagType(model);
            await setTagCode(model);
            return View(model);
        }

        [HttpPost]     
        public async Task<IActionResult> Create(TagViewModel model)
        {
            if (ModelState.IsValid)
            {
                await setTagCode(model);

                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                var obj = Mapper.Map<Tag>(model);
                _tagService.Add(obj);
                uploadTagDocument(model);
                _uow.Save();
                return Json(new { success = true, message = TagResource.TagSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _tagService.GetById(id);
            var model = Mapper.Map<TagViewModel>(obj);
            loadTagType(model);
            loadTagDocument(model);
            return View("Create", model);
        }

        [HttpPost]      
        public IActionResult Edit(TagViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                var obj = _tagService.GetById(model.Id);
                updateTagDocument(model);
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = TagResource.TagEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _tagService.GetById(id);
            if (obj != null)
            {
                try
                {
                    var model = Mapper.Map<TagViewModel>(obj);
                    deleteTagDocument(model);
                    _tagService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = TagResource.TagDeletedSuccessfully });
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
        private static void loadTagType(TagViewModel model)
        {
            model.TagTypeList = ListHelper.GetEnumItems<TagType>(withSelecteItems: true);
        }

        private void uploadTagDocument(TagViewModel model)
        {
            if (model.PlatformIcon != null && model.PlatformIcon.Base64Content != null)
            {
                var document = new DocumentViewModel();
                document.DocumentType = DocumentType.Icon;
                document = _documentHelper.UploadFile(document, model.PlatformIcon, model.Code, "Tag", document.DocumentType);
                setDocumentValue(model, document);
                addTagDocument(document);
            }
        }

        private void addTagDocument(DocumentViewModel documents)
        {
            var document = Mapper.Map<Document>(documents);
            _documentService.Add(document);
        }

        private void updateTagDocument(TagViewModel model)
        {
            if (model.PlatformIcon.Base64Content != string.Empty)
            {
                var document = _documentService.GetById(model.PlatformIcon.Id);
                if (document == null)
                {
                    deleteTagDocument(model);
                    uploadTagDocument(model);
                }
            }
        }

        private void deleteTagDocument(TagViewModel model)
        {
            _documentHelper.DeleteFolder("Tag", model.Code);
            var existDocumentInDB = _documentService.GetAll().Where(a => a.RelatedId == model.Id).FirstOrDefault();
            if (existDocumentInDB != null)
                _documentService.Delete(existDocumentInDB);
        }

        protected void loadTagDocument(TagViewModel model)
        {
            var document = _documentService.GetAll().Where(c => c.RelatedId == model.Id).FirstOrDefault();
            if (document != null)
            {
                model.PlatformIcon = new FileUploadViewModel(document);
                model.PlatformIcon.Base64Content = _documentHelper.ReadBase64Content(model.Code, model.PlatformIcon.EntityName, model.PlatformIcon.FileName, "Orginal");
            }
            else
                model.PlatformIcon = new FileUploadViewModel();
        }

        private static void setDocumentValue(TagViewModel model, DocumentViewModel document)
        {
            document.FileName = model.PlatformIcon.FileName;
            document.EntityName = "Tag";
            document.RelatedId = model.Id;
        }

        private async Task setTagCode(TagViewModel model)
        {
            var existCode = _tagService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _tagService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _tagService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _tagService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 101;
        }
        #endregion
    }
}
