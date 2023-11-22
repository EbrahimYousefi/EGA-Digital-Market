using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SupportHubHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Setting
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class SupportHubController : BaseController
    {
        private ISupportHubService _supportHubService;
        private ISupportHubHelper _supportHubHelper;
        private IEntityHelper _entityHelper;
        private IUnitOfWork _uow;
        public SupportHubController(
            ISupportHubService supportHubService,
            ISupportHubHelper supportHubHelper,
            IEntityHelper entityHelper,
            IUnitOfWork uow)
        {
            _supportHubService = supportHubService;
            _supportHubHelper = supportHubHelper;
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
            var supportHubList = _supportHubService.GetAll();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                supportHubList = supportHubFilter(filterParameters, supportHubList);
            }
            var pagesCount = await getPagesCount(supportHubList);
            supportHubList = supportHubList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.EnglishTitle);
            var result = Mapper.Map<List<SupportHubViewModelList>>(supportHubList);
            var awroGridNuilder = new Agrin2GridBuilder<SupportHubViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<SupportHub> supportHubFilter(string filterParameters, IQueryable<SupportHub> supportHubList)
        {
            supportHubList = supportHubList.Where(c => c.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.KurdishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.ArabicTitle.ToLower().Contains(filterParameters.ToLower()));
            return supportHubList;
        }

        private async Task<int> getPagesCount(IQueryable<SupportHub> supportHubList)
        {
            var tagsCount = await supportHubList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public async Task<IActionResult> Create()
        {
            var model = new SupportHubViewModel();
            await setSupportHubCode(model);
            laodSupportHubType(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupportHubViewModel model)
        {
            if (model.SupportHubType == null && model.Code != 0)
                return Json(new { success = false, message = CompanyResource.PleaseSelectSupportType });

            if (ModelState.IsValid)
            {
                if (model.Code == 0)
                    await setSupportHubCode(model);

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

                var obj = Mapper.Map<SupportHub>(model);
                obj.CreatedDate = DateTime.Now;
                _supportHubService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.SupportHubSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _supportHubService.GetById(id);
            var model = Mapper.Map<SupportHubViewModel>(obj);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(SupportHubViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _supportHubService.GetById(model.Id);
                if (model.Code == 0)
                    model.Code = obj.Code;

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

                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.SupportHubEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult AddPageContent(Guid id)
        {
            var supportHub = _supportHubService.GetById(id);
            var model = Mapper.Map<SupportHubViewModel>(supportHub);
            return View(model);
        }

        [HttpPost]
        public IActionResult AddPageContent(SupportHubViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _supportHubService.GetById(model.Id);
                if (model.Code == 0)
                    model.Code = obj.Code;
                Mapper.Map(model, obj);
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.SupportHubEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private async Task setSupportHubCode(SupportHubViewModel model)
        {
            var existCode = _supportHubService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _supportHubService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _supportHubService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _supportHubService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 1001;
        }

        private void laodSupportHubType(SupportHubViewModel model)
        {
            model.SupportHubTypeList = ListHelper.GetEnumItems<SupportHubType>(withSelecteItems: true);
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _supportHubService.GetById(id);
            if (obj != null)
            {
                var parentNode = _supportHubService.GetAll().Where(a => a.ParentId == obj.Id).FirstOrDefault();
                if (parentNode == null)
                {
                    try
                    {
                        _supportHubService.Delete(obj);
                        _uow.Save();
                        return Json(new { success = true, message = CompanyResource.SupportHubDeletedSuccessfully });
                    }
                    catch
                    {
                        return Json(new { success = false, message = CategoryResource.YouCanNotDeleteThisitem });
                    }
                }
                else
                {
                    return Json(new { success = false, message = CompanyResource.YouCanNotDeleteThisItem });
                }
            }
            else
            {
                return Json(new { success = false, message = CategoryResource.YouCanNotDeleteThisitem });
            }

        }
        #endregion

        #region Category JsTreeView
        [HttpPost]
        public ActionResult GetSupportHubTreeView()
        {
            string parentNodeIcon = Url.Content("~/image/jstree/arrow1.png");
            string childNodeIcon = Url.Content("~/image/jstree/more.png");
            var treeList = _supportHubHelper.getAllCategories(parentNodeIcon, childNodeIcon);
            return Json(treeList);
        }

        [HttpPost]
        public ActionResult CheckExistSupportHub(Guid supportHuId)
        {
            var category = _supportHubService.GetById(supportHuId);
            if (category != null)
                return Json(new { success = true });
            else
                return Json(new { success = false });
        }

        public ActionResult CheckExistParentNode(Guid supportHuId)
        {
            var category = _supportHubService.GetById(supportHuId);
            if (category.ParentId != null && category.ParentId != Guid.Empty)
                return Json(new { success = true });
            else
                return Json(new { success = false });
        }
        #endregion
    }
}
