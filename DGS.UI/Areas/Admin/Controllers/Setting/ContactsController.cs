using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.ViewHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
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
    public class ContactsController : BaseController
    {
        private IUserService _userService;
        private IContactsUsService _contactsUsService;
        private IReplyContactService _replyContactService;
        private IDocumentService _documentService;
        private IDocumentHelper _documentHelper;
        private IViewRenderServices _viewRenderService;
        private IEmailSender _emailSender;
        private IUnitOfWork _uow;
        public ContactsController(
            IUserService userService,
            IContactsUsService contactsUsService,
            IDocumentService documentService,
            IDocumentHelper documentHelper,
            IViewRenderServices viewRenderService,
            IReplyContactService replyContactService,
            IEmailSender emailSender,
            IUnitOfWork uow)
        {
            _userService = userService;
            _contactsUsService = contactsUsService;
            _documentService = documentService;
            _documentHelper = documentHelper;
            _viewRenderService = viewRenderService;
            _replyContactService = replyContactService;
            _emailSender = emailSender;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var contactsList = _contactsUsService.GetAll();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                contactsList = contactFilter(filterParameters, contactsList);
            }
            var pagesCount = await getPagesCount(contactsList);
            contactsList = contactsList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<ContactsViewModelList>>(contactsList);
            var awroGridNuilder = new Agrin2GridBuilder<ContactsViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<ContactsUs> contactFilter(string filterParameters, IQueryable<ContactsUs> contactsList)
        {
            contactsList = contactsList.Where(c => c.Email.ToLower().Contains(filterParameters.ToLower())
                                          || c.Subject.ToLower().Contains(filterParameters.ToLower())
                                          || c.Name.ToLower().Contains(filterParameters.ToLower())
                                          || c.OrderNumber.ToString().ToLower().Contains(filterParameters.ToLower()));
            return contactsList;
        }

        private async Task<int> getPagesCount(IQueryable<ContactsUs> rolesList)
        {
            var tagsCount = await rolesList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Detali
        public IActionResult Detail(Guid id)
        {
            var contacts = _contactsUsService.GetById(id);
            var model = Mapper.Map<ContactsViewModel>(contacts);
            loadContactsDocument(model);
            return View(model);
        }

        public IActionResult ReplayContacts(Guid id)
        {
            var contact = _contactsUsService.GetById(id);
            var model = new ReplayContactEmailViewModel();
            model.Name = contact.Name;
            model.EmailTo = contact.Email;
            return View(model);
        }

        [HttpPost]
        public IActionResult ReplayContacts(ReplayContactEmailViewModel model)
        {
            if (ModelState.IsValid)
            {
                addReplyContact(model);
                var viewHtml = _viewRenderService.RenderToStringAsync("ReplayContactsEmail", model);
                SendContactReplayEmail(viewHtml.Result, model.EmailTo);
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.EmailSentSuccessfully });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void addReplyContact(ReplayContactEmailViewModel model)
        {
            var replayContact = new ReplyContact
            {
                Id = Guid.NewGuid(),
                ContactsUsId = model.Id,
                CreatedDate = DateTime.Now,
                ReplyDate = DateTime.Now,
                Message = model.EmailBody
            };
            _replyContactService.Add(replayContact);
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _contactsUsService.GetById(id);
            if (obj != null)
            {
                try
                {
                    deleteContactDocument(obj);
                    _contactsUsService.Delete(obj);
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

        #region Other Function
        private void loadContactsDocument(ContactsViewModel model)
        {
            var document = _documentService.GetAll().Where(a => a.RelatedId == model.Id && a.DocumentType == DocumentType.Contacts).FirstOrDefault();
            if (document != null)
                model.Attachment = Mapper.Map<DocumentViewModel>(document);
        }

        private void deleteContactDocument(ContactsUs contacts)
        {
            var document = _documentService.GetAll().Where(a => a.RelatedId == contacts.Id && a.DocumentType == DocumentType.Contacts).FirstOrDefault();
            if (document != null)
            {
                _documentService.Delete(document);
                _documentHelper.DeleteFile("Contacts", contacts.Code, document.FileName, "Orginal");
            }
        }

        private void SendContactReplayEmail(string emailBody, string emailTo)
        {
            _emailSender.SendEmailAsync(emailTo, "Replay Your Contact", emailBody, null);
        }
        #endregion
    }
}
