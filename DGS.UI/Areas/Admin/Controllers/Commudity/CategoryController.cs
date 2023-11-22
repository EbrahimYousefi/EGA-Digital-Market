using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.CategoryHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Commudity
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class CategoryController : BaseController
    {
        private ICategoryService _categoryService;
        private IProductCategoryService _productCategoryService;
        private IUserService _userService;
        private ICategoryHelper _categoryHelper;
        private IEntityHelper _entityHelper;
        private IUserHub _userHub;
        private IUnitOfWork _uow;
        public CategoryController(
            ICategoryService categoryService,
            IProductCategoryService productCategoryService,
            IUserService userService,
            ICategoryHelper categoryHelper,
            IEntityHelper entityHelper,
            IUserHub userHub,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _categoryService = categoryService;
            _productCategoryService = productCategoryService;
            _userService = userService;
            _categoryHelper = categoryHelper;
            _entityHelper = entityHelper;
            _userHub = userHub;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var categoryList = _categoryService.GetAll();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                categoryList = categoryFilter(filterParameters, categoryList);
            }
            var pagesCount = await getPagesCount(categoryList);
            categoryList = categoryList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.EnglishTitle);
            var result = Mapper.Map<List<CategoryViewModelList>>(categoryList);
            var awroGridNuilder = new Agrin2GridBuilder<CategoryViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Category> categoryFilter(string filterParameters, IQueryable<Category> categoryList)
        {
            categoryList = categoryList.Where(c => c.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.KurdishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.ArabicTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.RussianTitle.ToLower().Contains(filterParameters.ToLower()));
            return categoryList;
        }

        private async Task<int> getPagesCount(IQueryable<Category> categoryList)
        {
            var tagsCount = await categoryList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        #endregion

        #region Create/Edit
        public async Task<IActionResult> Create()
        {
            var model = new CategoryViewModel();
            await setCategoryCode(model);
            return View(model);
        }

        [HttpPost]     
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Code == 0)
                    await setCategoryCode(model);

                var obj = Mapper.Map<Category>(model);

                _categoryService.Add(obj);
                _uow.Save();
                updateSiteMap();
                return Json(new { success = true, message = CategoryResource.CategorySavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _categoryService.GetById(id);
            var model = Mapper.Map<CategoryViewModel>(obj);
            return View("Create", model);
        }

        [HttpPost]
        
        public IActionResult Edit(CategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _categoryService.GetById(model.Id);
                if (model.Code == 0)
                    model.Code = obj.Code;
                Mapper.Map(model, obj);
                _uow.Save();
                updateSiteMap();
                return Json(new { success = true, message = CategoryResource.CategoryEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private async Task setCategoryCode(CategoryViewModel model)
        {
            var existCode = _categoryService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _categoryService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _categoryService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _categoryService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 1001;
        }

        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _categoryService.GetById(id);
            if (obj != null)
            {
                var parentNode = _categoryService.GetAll().Where(a => a.ParentId == obj.Id).FirstOrDefault();
                if (parentNode == null)
                {
                    var categoryProduct = _productCategoryService.GetAll().Where(a => a.CategoryId == obj.Id).FirstOrDefault();
                    if (categoryProduct == null)
                    {
                        _categoryService.Delete(obj);
                        _uow.Save();
                        updateSiteMap();
                        return Json(new { success = true, message = CategoryResource.CategoryDeletedSuccessfully });
                    }
                    else
                    {
                        return Json(new { success = false, message = CategoryResource.YouCanNotDeleteThisitem });
                    }

                }
                else
                {
                    return Json(new { success = false, message = CategoryResource.YouCanNotDeleteThisitem });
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
        public ActionResult GetCategoryTreeView()
        {
            string parentNodeIcon = Url.Content("~/image/jstree/arrow1.png");
            string childNodeIcon = Url.Content("~/image/jstree/more.png");
            var treeList = _categoryHelper.GetAllCategories(parentNodeIcon, childNodeIcon);

            return Json(treeList);
        }

        [HttpPost]
        public ActionResult CheckExistCategory(Guid categoryId)
        {
            var category = _categoryService.GetById(categoryId);
            if (category != null)
                return Json(new { success = true });
            else
                return Json(new { success = false });
        }

        public ActionResult CheckExistParentNode(Guid categoryId)
        {
            var category = _categoryService.GetById(categoryId);
            if (category.ParentId != null && category.ParentId != Guid.Empty)
                return Json(new { success = true });
            else
                return Json(new { success = false });
        }
        #endregion

        #region Other Function
        [HttpPost]
        public IActionResult CheckUserRole()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                if (user.UserType == UserType.Admin)
                    return Json(new { success = true });
                else
                {
                    var userRoles = _entityHelper.GetUserRoles(user.Id);
                    if (userRoles.Contains("/Admin/Product/Index"))
                        return Json(new { success = true });
                    else
                        return Json(new { success = false });
                }
            }
            else
                return Json(new { success = false });
        }

        private void updateSiteMap()
        {
            _entityHelper.UpdateCategorySiteMap();
            _entityHelper.UpdateSiteMap(HttpContext);
            _userHub.UpdateSearchResult();
        }
        #endregion
    }
}
