using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using DGS.Resource.Resource.EndUser;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Attributes;
using static DGS.UI.Attributes.AuthorizationAttribute;
using Microsoft.AspNetCore.Http;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.Core.DomainModels.Communication;
using DGS.UI.Helper.EntityHelper;
using Microsoft.EntityFrameworkCore;

namespace DGS.UI.Controllers.Setting
{
    [SiteSetting]
    [SetLanguage]
    public class ContactsController : BaseController
    {
        private IUserService _userService;
        private IContactsUsService _contactUsService;
        private readonly IOptions<AppSettings> _settings;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private ICompanyService _companyService;
        private INotificationsService _notificationsService;
        private IEntityHelper _entityHelper;
        private IUnitOfWork _uow;
        public ContactsController(
            IUserService userService,
            IContactsUsService contactUsService,
            IOptions<AppSettings> settings,
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            ICompanyService companyService,
            INotificationsService notificationsService,
            IEntityHelper entityHelper,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _contactUsService = contactUsService;
            _settings = settings;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _companyService = companyService;
            _notificationsService = notificationsService;
            _entityHelper = entityHelper;
            _uow = uow;
        }

        [Route("/contacts")]
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> NewContacts()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var model = new NewContactViewModel();
            if (user != null)
            {
                model.Email = user.Email;
                model.UserId = user.Id;
            }
            await setContactCode(model);
            string reCaptchClientKey = _settings.Value.GoogleReCaptchaKey.ClientKey;
            model.GoogleRecaptchaResponse = reCaptchClientKey;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> NewContacts(NewContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                await setContactCode(model);

                var obj = Mapper.Map<ContactsUs>(model);
                addContactAttachment(model);
                sendContactNotification(model);
                obj.CreatedDate = DateTime.Now;
                _contactUsService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = BaseResource.ContactSavedSuccessfully });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void addContactAttachment(NewContactViewModel model)
        {
            if (model.Attachment != null && model.Attachment.Base64Content != null)
            {
                var document = new DocumentViewModel();
                document.DocumentType = DocumentType.Contacts;
                document = _documentHelper.UploadFile(document, model.Attachment, model.Code, "Contacts", document.DocumentType);
                setDocumentValue(model, document);
                addTagDocument(document);
            }
        }

        private static void setDocumentValue(NewContactViewModel model, DocumentViewModel document)
        {
            document.FileName = model.Attachment.FileName;
            document.EntityName = "Contacts";
            document.RelatedId = model.Id;
        }

        private void addTagDocument(DocumentViewModel documents)
        {
            var document = Mapper.Map<Document>(documents);
            _documentService.Add(document);
        }

        private async Task setContactCode(NewContactViewModel model)
        {
            var existCode = _contactUsService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _contactUsService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _contactUsService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _contactUsService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 101;
        }

        private void sendContactNotification(NewContactViewModel model)
        {
            var userList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            foreach (var adminUser in userList)
            {
                var contactNotification = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = adminUser.Id,
                    Date = DateTime.UtcNow,
                    Title = NotificationMessageResource.ContactTitle,
                    Message = model.Message,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.Contacts,
                    RelatedId = model.Id,
                };
                _notificationsService.SendNotification(contactNotification);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Contacts List");
            if (subAdminUser != null)
            {
                if (subAdminUser.Count() > 0)
                {
                    foreach (var subAdminUserItem in subAdminUser)
                    {
                        var contactNotification = new SendNotificationViewModel
                        {
                            Id = Guid.NewGuid(),
                            From = CurrentUser.UserId,
                            To = subAdminUserItem,
                            Date = DateTime.UtcNow,
                            Title = NotificationMessageResource.ContactTitle,
                            Message = model.Message,
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.Contacts,
                            RelatedId = model.Id,
                        };
                        _notificationsService.SendNotification(contactNotification);
                    }
                }
            }
        }

        public IActionResult GetSiteInformation()
        {
            var model = new SiteInformationViewModel();
            var company = _companyService.GetAll().FirstOrDefault();
            if (company != null)
                model = Mapper.Map<SiteInformationViewModel>(company);

            return View(model);
        }
    }
}
