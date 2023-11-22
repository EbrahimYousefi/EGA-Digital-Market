using Agrin2.Data;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Setting
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class ReplyContactController : BaseController
    {
        private IReplyContactService _replyContactService;
        private IUnitOfWork _uow;
        public ReplyContactController(
            IReplyContactService replyContactService,
            IUnitOfWork uow)
        {
            _replyContactService = replyContactService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index(Guid? contactsUsId)
        {
            return View(model: contactsUsId);
        }

        public async Task<IActionResult> List(Guid? contactsUsId, int pageNumber = 1, string filterParameters = null)
        {
            var replyContactsList = _replyContactService.GetAll().Include(a => a.ContactsUs).AsQueryable();
            if (contactsUsId != null && contactsUsId != Guid.Empty)
                replyContactsList = replyContactsList.Where(a => a.ContactsUsId == contactsUsId);

            if (!string.IsNullOrEmpty(filterParameters))
            {
                replyContactsList = replyContactFilter(filterParameters, replyContactsList);
            }

            var pagesCount = await getPagesCount(replyContactsList);
            replyContactsList = replyContactsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<ReplyContactViewModelList>>(replyContactsList);
            var awroGridNuilder = new Agrin2GridBuilder<ReplyContactViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<ReplyContact> replyContactFilter(string filterParameters, IQueryable<ReplyContact> replyContactsList)
        {
            replyContactsList = replyContactsList.Where(c => c.ContactsUs.Email.ToLower().Contains(filterParameters.ToLower())
                                          || c.ContactsUs.Subject.ToLower().Contains(filterParameters.ToLower())
                                          || c.Message.ToLower().Contains(filterParameters.ToLower())
                                          || c.ContactsUs.Code.ToString().ToLower().Contains(filterParameters.ToLower()));
            return replyContactsList;
        }

        private async Task<int> getPagesCount(IQueryable<ReplyContact> rolesList)
        {
            var tagsCount = await rolesList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Detali
        public IActionResult Detail(Guid id)
        {
            var replyContacts = _replyContactService.GetAll().Include(a => a.ContactsUs).Where(a => a.Id == id).FirstOrDefault();
            var model = Mapper.Map<ReplyContactViewModel>(replyContacts);
            return View(model);
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _replyContactService.GetById(id);
            if (obj != null)
            {
                try
                {
                    _replyContactService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = CompanyResource.ContactsDeletedSuccessfully });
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
