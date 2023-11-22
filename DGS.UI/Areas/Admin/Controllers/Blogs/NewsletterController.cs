using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.List;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin.Blogs;
using DGS.UI.Areas.Admin.ViewModels.Blogs;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Blogs
{
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    [Area("Admin")]
    public class NewsletterController : BaseController
    {
        private IUserService _userService;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        private IDocumentHelper _documentHelper;

        private IUnitOfWork _uow;
        public NewsletterController(
            IUserService userService,
            IEmailSender emailSender,
            IViewRenderServices viewRenderServices,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment,
            IDocumentHelper documentHelper,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _emailSender = emailSender;
            _viewRenderServices = viewRenderServices;
            _settings = settings;
            _environment = environment;
            _documentHelper = documentHelper;
            _uow = uow;
        }

        public IActionResult Create()
        {
            var model = new NewsletterViewModel();
            loadUsersEmail(model, UserType.Customer);
            loadUsersEmail(model, UserType.Seller);
            loadNewsletterEmailType(model);
            return View(model);
        }

        [HttpPost]
        
        public IActionResult Create(NewsletterViewModel model)
        {
            if (ModelState.IsValid)
            {
                string emailUploadsRootFolder = setEmailFileUploadPath();

                var fileNameList = new List<string>();

                if (model.Attachments != null && model.Attachments.ItemsList != null)
                {
                    foreach (var item in model.Attachments.ItemsList)
                    {
                        var fileName = uplaodEmailAttachments(Convert.FromBase64String(item.Base64Content.Split(',')[1]), item.FileName, emailUploadsRootFolder);
                        fileNameList.Add(fileName);
                    }
                }

                setNewsletterEmail(model, fileNameList);

                if (fileNameList.Count() > 0)
                {
                    foreach (var item in fileNameList)
                    {
                        var filePath = $"{emailUploadsRootFolder}\\{item}";
                        _documentHelper.DeleteFile(filePath);
                    }
                }

                return Json(new { success = true, message = BlogResource.NewsletterSentSuccessfully });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private string uplaodEmailAttachments(byte[] fileContent, string fileName, string emailUploadsRootFolder)
        {
            var extension = Path.GetExtension(fileName);

            var newFileName = Guid.NewGuid().ToString() + extension;
            FileStream fileStream = System.IO.File.Create($"{emailUploadsRootFolder}\\{newFileName}");
            fileStream.Write(fileContent, 0, fileContent.Length);
            fileStream.Close();
            return newFileName;
        }

        private void setNewsletterEmail(NewsletterViewModel model, List<string> fileNameList)
        {
            if (model.EmailsList.Count() == 0)
            {
                var allUserEmails = _userService.GetAll();

                if (model.NewsletterEmailType != null)
                {
                    if (model.NewsletterEmailType == NewsletterEmailType.AllUser)
                        allUserEmails = allUserEmails.Where(a => a.UserType == UserType.Customer || a.UserType == UserType.Seller);
                    else if (model.NewsletterEmailType == NewsletterEmailType.AllSeller)
                        allUserEmails = allUserEmails.Where(a => a.UserType == UserType.Seller);
                    else if (model.NewsletterEmailType == NewsletterEmailType.AllCustomer)
                        allUserEmails = allUserEmails.Where(a => a.UserType == UserType.Customer);
                }

                if (allUserEmails.Any())
                {
                    foreach (var emailItem in allUserEmails.Select(a => a.Email))
                    {
                        var emailModel = new NewsletterEmailViewModel
                        {
                            Email = emailItem,
                            EmailBody = model.EmailBody,
                            EmailTitle = model.EmailTitle
                        };

                        sendNewsletterEmail(emailModel, fileNameList);
                    }
                }
            }
            else
            {
                foreach (var emailItem in model.EmailsList)
                {
                    var emailModel = new NewsletterEmailViewModel
                    {
                        Email = emailItem,
                        EmailBody = model.EmailBody,
                        EmailTitle = model.EmailTitle
                    };

                    sendNewsletterEmail(emailModel, fileNameList);
                }
            }
        }

        private void sendNewsletterEmail(NewsletterEmailViewModel model, List<string> fileNameList)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("NewsletterEmail", model);
            _emailSender.SendEmailAsync(model.Email, model.EmailTitle, viewHtml.Result, fileNameList, "newsletter");
        }

        private string setEmailFileUploadPath()
        {
            var emailPhysicalRootPath = _settings.Value.Document.EmailPhysicalRootPath;
            var emailUploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{emailPhysicalRootPath}");
            if (!Directory.Exists(emailUploadsRootFolder))
                Directory.CreateDirectory(emailUploadsRootFolder);
            return emailUploadsRootFolder;
        }

        private void loadUsersEmail(NewsletterViewModel model, UserType userType)
        {
            var userList = _userService.GetAll().Where(a => a.UserType == userType).AsEnumerable();

            if (userType == UserType.Customer)
                model.CustomerEmailList = userList.Select(c => new { Id = c.Email, Title = c.Email }).ConvertForDropdown();
            else if (userType == UserType.Seller)
                model.SellerEmailList = userList.Select(c => new { Id = c.Email, Title = c.Email }).ConvertForDropdown();
        }

        private void loadNewsletterEmailType(NewsletterViewModel model)
        {
            model.NewsletterEmailTypeList = ListHelper.GetEnumItems<NewsletterEmailType>(withSelecteItems: true);
        }
    }
}
