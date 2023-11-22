using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EntityHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Setting
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class HomeSectionController : BaseController
    {
        private IHomeSectionService _homeSectionService;
        private IHomeSectionCategoryService _homeSectionCategoryService;
        private ICategoryService _categoryService;
        private IEntityHelper _entityHelper;
        private IUnitOfWork _uow;
        public HomeSectionController(
            IHomeSectionService homeSectionService,
            IHomeSectionCategoryService homeSectionCategoryService,
            ICategoryService categoryService,
            IEntityHelper entityHelper,
            IUnitOfWork uow)
        {
            _homeSectionService = homeSectionService;
            _homeSectionCategoryService = homeSectionCategoryService;
            _categoryService = categoryService;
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
            var homeSectionList = _homeSectionService.GetAll();
            if (!string.IsNullOrEmpty(filterParameters))
                homeSectionList = homeSectionFilter(filterParameters, homeSectionList);

            var pagesCount = await getPagesCount(homeSectionList);
            homeSectionList = homeSectionList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.ViewOrder);
            var result = Mapper.Map<List<HomeSectionViewModelList>>(homeSectionList);
            var awroGridNuilder = new Agrin2GridBuilder<HomeSectionViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<HomeSection> homeSectionFilter(string filterParameters, IQueryable<HomeSection> homeSectionList)
        {
            homeSectionList = homeSectionList.Where(c => c.Title.ToString().Equals(filterParameters.ToLower()));
            return homeSectionList;
        }

        private async Task<int> getPagesCount(IQueryable<HomeSection> homeSectionList)
        {
            var homeSectionCount = await homeSectionList.CountAsync();
            var pagesCount = homeSectionCount / ElementsCountPerPage + (homeSectionCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new HomeSectionViewModel();
            loadCategory(model, false);
            loadSectionDesign(model);
            loadViewOrderList(model, false);
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(HomeSectionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = Mapper.Map<HomeSection>(model);
                updateViewOrder(model, false, 0);
                setHomeSectionCategory(model, false);
                obj.CreatedDate = DateTime.Now;
                _homeSectionService.Add(obj);
                _uow.Save();
                updateSiteMap();
                return Json(new { success = true, message = CompanyResource.SectionAddedSuccessfully });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _homeSectionService.GetById(id);
            var model = Mapper.Map<HomeSectionViewModel>(obj);
            loadCategory(model, true);
            loadSectionDesign(model);
            loadViewOrderList(model, true);
            model.IsEdit = true;
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(HomeSectionViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _homeSectionService.GetById(model.Id);
                updateViewOrder(model, true, obj.ViewOrder);
                setHomeSectionCategory(model, true);
                Mapper.Map(model, obj);
                _uow.Save();
                updateSiteMap();
                return Json(new { success = true, message = CompanyResource.SectionEditedSuccessfully });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _homeSectionService.GetById(id);
            if (obj != null)
            {
                try
                {
                    deleteSectionCategory(obj);
                    updateViewOrderAfterDelete(obj);
                    _homeSectionService.Delete(obj);
                    _uow.Save();
                    updateSiteMap();
                    return Json(new { success = true, message = CompanyResource.SectionDeletedSuccessfully });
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
        [HttpPost]
        public IActionResult GetCategory(List<Guid> model)
        {
            var categoryList = _categoryService.GetAll().AsEnumerable();

            categoryList = categoryList.Join(model, a => a.ParentId, b => b, (first, second) => first).AsEnumerable();
            if (categoryList.Any())
            {
                var categories = categoryList.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();
                return Json(new { success = true, categories });
            }
            else
                return Json(new { success = false });
        }

        private void loadCategory(HomeSectionViewModel model, bool editMode)
        {
            var categoryLevelOne = _categoryService.GetAll().Where(a => a.ParentId == null || a.ParentId == Guid.Empty);
            if (categoryLevelOne.Any())
                model.CategoryLevelOneList = categoryLevelOne.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();

            if (editMode)
            {
                var categories = _categoryService.GetAll();

                var categoryLevelThreeList = _homeSectionCategoryService.GetAll().Include(a => a.Category).Where(a => a.HomeSectionId == model.Id).Select(a => a.Category).AsEnumerable();
                if (categoryLevelThreeList.Count() > 0)
                {
                    model.CategoryIdLevelThresList = categoryLevelThreeList.Select(a => a.Id).ToList();

                    var categoryLevelTwoList = categories.Join(categoryLevelThreeList, a => a.Id, b => b.ParentId, (first, second) => first).AsEnumerable();
                    if (categoryLevelTwoList.Any())
                    {
                        var levelTwoDistinctList = categoryLevelTwoList.Select(a => a.Id).ToList();
                        levelTwoDistinctList = levelTwoDistinctList.Distinct().ToList();

                        model.CategoryIdLevelTwoList = levelTwoDistinctList;

                        var categoryLevelOneList = categories.Join(categoryLevelTwoList, a => a.Id, b => b.ParentId, (first, second) => first).AsEnumerable();
                        if (categoryLevelOneList.Any())
                        {
                            var levelOneDistinctList = categoryLevelOneList.Select(a => a.Id).ToList();
                            levelOneDistinctList = levelOneDistinctList.Distinct().ToList();
                            model.CategoryIdLevelOneList = levelOneDistinctList;
                        }
                    }
                }
            }
        }

        private void loadSectionDesign(HomeSectionViewModel model)
        {
            model.SectionDesignList = ListHelper.GetEnumIntItems<SectionDesign>(withSelectedItems: true);
        }

        private void loadViewOrderList(HomeSectionViewModel model, bool isEdit)
        {
            var homeSectionCount = _homeSectionService.GetAll().Count();
            if (homeSectionCount > 0)
            {
                var viewOrderList = new List<SelectListItem>();

                if (isEdit)
                    for (int i = 1; i <= homeSectionCount; i++)
                        viewOrderList.Add(new SelectListItem("Order " + i.ToString(), i.ToString()));
                else
                    for (int i = 1; i <= homeSectionCount + 1; i++)
                        viewOrderList.Add(new SelectListItem("Order " + i.ToString(), i.ToString()));

                model.ViewOrderList = viewOrderList;
            }
            else
            {
                var viewOrderList = new List<SelectListItem>
                {
                    new SelectListItem("Order 1", "1")
                };

                model.ViewOrderList = viewOrderList;
            }
        }

        private void updateViewOrder(HomeSectionViewModel model, bool isEdit, int currentViewOrder)
        {
            var homeSection = _homeSectionService.GetAll().Where(a => a.ViewOrder == model.ViewOrder && a.Id != model.Id).FirstOrDefault();
            if (homeSection != null)
            {
                if (!isEdit)
                {
                    var homeSectionCount = _homeSectionService.GetAll().Count();

                    homeSection.ViewOrder = homeSectionCount + 1;
                }
                else
                    homeSection.ViewOrder = currentViewOrder;
            }
        }

        private void setHomeSectionCategory(HomeSectionViewModel model, bool isEdit)
        {
            if (model.CategoryIdLevelThresList != null)
            {
                if (model.CategoryIdLevelThresList.Count() > 0)
                    if (isEdit)
                        updateHomeSectionCategory(model.CategoryIdLevelThresList, model.Id);
                    else
                        addHomeSectionCategory(model.CategoryIdLevelThresList, model.Id);
                else
                {
                    var categories = _categoryService.GetAll().AsEnumerable();

                    var categoryLevelThree = categories.Join(model.CategoryIdLevelTwoList, a => a.ParentId, b => b, (first, second) => first).Select(a => a.Id).ToList();
                    if (categoryLevelThree.Any())
                        if (isEdit)
                            updateHomeSectionCategory(categoryLevelThree, model.Id);
                        else
                            addHomeSectionCategory(categoryLevelThree, model.Id);
                }
            }
            else
            {
                var categories = _categoryService.GetAll().AsEnumerable();

                var categoryLevelThree = categories.Join(model.CategoryIdLevelTwoList, a => a.ParentId, b => b, (first, second) => first).Select(a => a.Id).ToList();
                if (categoryLevelThree.Any())
                    if (isEdit)
                        updateHomeSectionCategory(categoryLevelThree, model.Id);
                    else
                        addHomeSectionCategory(categoryLevelThree, model.Id);
            }
        }

        private void addHomeSectionCategory(List<Guid> categoryLevelThreeIdList, Guid sectionId)
        {
            foreach (var item in categoryLevelThreeIdList)
            {
                var homeSectionCategory = new HomeSectionCategory
                {
                    Id = Guid.NewGuid(),
                    CategoryId = item,
                    HomeSectionId = sectionId,
                    CreatedDate = DateTime.Now
                };

                _homeSectionCategoryService.Add(homeSectionCategory);
            }
        }

        private void updateHomeSectionCategory(List<Guid> categoryLevelThreeIdList, Guid sectionId)
        {
            var recentHomeSectionCategory = _homeSectionCategoryService.GetAll().Where(p => p.HomeSectionId == sectionId).Select(c => c.CategoryId).ToList();
            if (categoryLevelThreeIdList != null)
            {
                if (categoryLevelThreeIdList.Count() > 0)
                {
                    var mustBeAddHomeSectionCategory = categoryLevelThreeIdList.Except(recentHomeSectionCategory).ToList();
                    addHomeSectionCategory(mustBeAddHomeSectionCategory, sectionId);
                    var mustBeRemoveHomeSectionCategory = recentHomeSectionCategory.Except(categoryLevelThreeIdList).ToList();
                    deleteHomeSectionCategory(mustBeRemoveHomeSectionCategory, sectionId);
                }
                else
                    deleteHomeSectionCategory(recentHomeSectionCategory, sectionId);
            }
            else
                deleteHomeSectionCategory(recentHomeSectionCategory, sectionId);
        }

        private void deleteHomeSectionCategory(List<Guid> categoryLevelThreeIdList, Guid sectionId)
        {
            if (categoryLevelThreeIdList != null)
            {
                if (categoryLevelThreeIdList.Count() > 0)
                {
                    foreach (var item in categoryLevelThreeIdList)
                    {
                        var homeSection = _homeSectionCategoryService.GetAll().Where(a => a.HomeSectionId == sectionId && a.CategoryId == item).FirstOrDefault();
                        if (homeSection != null)
                            _homeSectionCategoryService.Delete(homeSection);
                    }
                }
            }
        }

        private void deleteSectionCategory(HomeSection obj)
        {
            var sectionCategoryList = _homeSectionCategoryService.GetAll().Where(a => a.HomeSectionId == obj.Id);
            if (sectionCategoryList.Any())
            {
                foreach (var item in sectionCategoryList)
                    _homeSectionCategoryService.Delete(item);
            }
        }

        private void updateViewOrderAfterDelete(HomeSection obj)
        {
            var homeSectionCount = _homeSectionService.GetAll().Count();
            if (obj.ViewOrder < homeSectionCount)
            {
                var lastHomeSectionOrder = _homeSectionService.GetAll().Where(a => a.ViewOrder == homeSectionCount).FirstOrDefault();
                if (lastHomeSectionOrder != null)
                    lastHomeSectionOrder.ViewOrder = obj.ViewOrder;
            }
        }

        private void updateSiteMap()
        {
            _entityHelper.UpdateSectionSiteMap();
        }
        #endregion
    }
}
