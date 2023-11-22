using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Setting.Roles;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Setting
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.DoNotShow)]
    public class RoleController : BaseController
    {
        private IRolesService _rolesService;
        private IUnitOfWork _uow;
        public RoleController(
            IRolesService rolesService,
            IUnitOfWork uow)
        {
            _rolesService = rolesService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var rolesList = _rolesService.GetAll();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                rolesList = roleFilter(filterParameters, rolesList);
            }
            var pagesCount = await getPagesCount(rolesList);
            rolesList = rolesList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.Title);
            var result = Mapper.Map<List<RolesViewModelList>>(rolesList);
            var awroGridNuilder = new Agrin2GridBuilder<RolesViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Roles> roleFilter(string filterParameters, IQueryable<Roles> rolesList)
        {
            rolesList = rolesList.Where(c => c.Title.ToLower().Contains(filterParameters.ToLower())
                                          || c.Code.ToString().ToLower().Contains(filterParameters.ToLower()));
            return rolesList;
        }

        private async Task<int> getPagesCount(IQueryable<Roles> rolesList)
        {
            var tagsCount = await rolesList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var model = new RolesViewModel();
            setRoleCode(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Create(RolesViewModel model)
        {
            if (ModelState.IsValid)
            {
                setRoleCode(model);

                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                var obj = Mapper.Map<Roles>(model);
                var roleExist = _rolesService.GetAll().Where(a => a.Title == model.Title).SingleOrDefault();
                if (roleExist != null)
                    return Json(new { success = false, message = RolesResource.DuplicateRole });
                _rolesService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = RolesResource.RoleSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _rolesService.GetById(id);
            var model = Mapper.Map<RolesViewModel>(obj);
            model.CurrentTitle = obj.Title;
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(RolesViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _rolesService.GetById(model.Id);
                Mapper.Map(model, obj);
                var roleExist = _rolesService.GetAll().Where(a => a.Title == model.Title).SingleOrDefault();
                if (roleExist != null && roleExist.Title != model.CurrentTitle)
                    return Json(new { success = false, message = RolesResource.DuplicateRole });
                _uow.Save();
                return Json(new { success = true, message = RolesResource.RoleEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void setRoleCode(RolesViewModel model)
        {
            var existCode = _rolesService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
                model.Code = _rolesService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
            else
                model.Code = 1;
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _rolesService.GetById(id);
            _rolesService.Delete(obj);
            _uow.Save();
            return Json(new { success = true, message = RolesResource.RoleDeletedSuccessfully });
        }
        #endregion
    }
}
