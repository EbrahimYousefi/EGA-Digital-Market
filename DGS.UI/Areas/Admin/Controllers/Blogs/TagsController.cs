using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Blogs;
using DGS.Core.Services.Blogs;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Commudity.Tag;
using DGS.UI.Areas.Admin.ViewModels.Blogs;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Blogs
{
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    [Area("Admin")]
    public class TagsController : BaseController
    {
        private IUserService _userService;
        private ITagsService _tagsService;
        private IUnitOfWork _uow;
        public TagsController(
            IUserService userService,
            ITagsService tagsService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _tagsService = tagsService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var tagsList = _tagsService.GetAll();

            if (!string.IsNullOrEmpty(filterParameters))
                tagsList = tagFilter(filterParameters, tagsList);

            var pagesCount = await getPagesCount(tagsList);
            tagsList = tagsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<TagsViewModelList>>(tagsList);
            var awroGridNuilder = new Agrin2GridBuilder<TagsViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Tags> tagFilter(string filterParameters, IQueryable<Tags> tagsList)
        {
            tagsList = tagsList.Where(c => c.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.KurdishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.ArabicTitle.ToLower().Contains(filterParameters.ToLower()));
            return tagsList;
        }

        private async Task<int> getPagesCount(IQueryable<Tags> tagsList)
        {
            var tagsCount = await tagsList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new TagsViewModel();
            return View(model);
        }

        [HttpPost]
        
        public IActionResult Create(TagsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = Mapper.Map<Tags>(model);
                _tagsService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = TagResource.TagSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _tagsService.GetById(id);
            var model = Mapper.Map<TagsViewModel>(obj);
            return View("Create", model);
        }

        [HttpPost]
        
        public IActionResult Edit(TagsViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _tagsService.GetById(model.Id);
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
            var obj = _tagsService.GetById(id);
            if (obj != null)
            {
                try
                {
                    _tagsService.Delete(obj);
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
    }
}