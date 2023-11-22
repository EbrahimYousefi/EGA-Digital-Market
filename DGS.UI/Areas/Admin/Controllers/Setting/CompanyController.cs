using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin.Setting.Company;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Setting
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class CompanyController : BaseController
    {
        private IUserService _userService;
        private ICompanyService _componyService;
        private IHomeSectionService _homeSectionService;
        private IDocumentService _documentService;
        private IDocumentHelper _documentHelper;
        private IUserHub _userHub;
        private IUnitOfWork _uow;
        public CompanyController(
            IUserService userService,
            ICompanyService componyService,
            IHomeSectionService homeSectionService,
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            IHttpContextAccessor httpContextAccessor,
            IUserHub userHub,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _componyService = componyService;
            _homeSectionService = homeSectionService;
            _documentService = documentService;
            _documentHelper = documentHelper;
            _userHub = userHub;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }
        #endregion

        #region Create/Edit
        public IActionResult Create()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var model = new CompanyViewModel();
            model.UserType = user.UserType;

            var companyInfo = _componyService.GetAll().FirstOrDefault();
            if (companyInfo != null)
            {
                model = Mapper.Map<CompanyViewModel>(companyInfo);
                loadSiteLogo(model);
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult Create(CompanyViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existObj = _componyService.GetById(model.Id);
                uploadSiteLogo(model);
                if (existObj != null)
                    Mapper.Map(model, existObj);
                else
                {
                    var obj = Mapper.Map<Company>(model);
                    _componyService.Add(obj);
                }
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.InformationSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveSiteLogo(Guid logoId)
        {
            var logo = await _documentService.GetAll().Where(a => a.Id == logoId && a.DocumentType == DocumentType.Logo).FirstOrDefaultAsync();
            if (logo != null)
            {
                _documentService.Delete(logo);
                _documentHelper.DeleteFolder("Company", 1);
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.DeleteSiteLogo });
            }

            return Json(new { success = false });
        }
        #endregion

        #region Site Pages
        public IActionResult AboutUs(Guid id)
        {
            var model = new CompanyPageViewModel();
            var company = _componyService.GetById(id);
            if (company != null)
            {
                model = Mapper.Map<CompanyPageViewModel>(company);
                return View(model);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult AboutUs(CompanyPageViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existObj = _componyService.GetById(model.Id);
                if (existObj != null)
                {
                    existObj.AboutUs = model.AboutUs;
                    existObj.AboutUsArabic = model.AboutUsArabic;
                    existObj.AboutUsKurdish = model.AboutUsKurdish;
                    existObj.AboutUsRussian = model.AboutUsRussian;
                }
                else
                {
                    var obj = Mapper.Map<Company>(model);
                    _componyService.Add(obj);
                }
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.InformationSavedSuccessfully, modalId = "companyAboutUsPageModal" });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult PrivacyCookies(Guid id)
        {
            var model = new CompanyPageViewModel();
            var company = _componyService.GetById(id);
            if (company != null)
            {
                model = Mapper.Map<CompanyPageViewModel>(company);
                return View(model);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult PrivacyCookies(CompanyPageViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existObj = _componyService.GetById(model.Id);
                if (existObj != null)
                {
                    existObj.PrivacyCookies = model.PrivacyCookies;
                    existObj.PrivacyCookiesArabic = model.PrivacyCookiesArabic;
                    existObj.PrivacyCookiesKurdish = model.PrivacyCookiesKurdish;
                    existObj.PrivacyCookiesRussian = model.PrivacyCookiesRussian;
                }
                else
                {
                    var obj = Mapper.Map<Company>(model);
                    _componyService.Add(obj);
                }
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.InformationSavedSuccessfully, modalId = "companyPrivacyCookiesPageModal" });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult RefundPolicy(Guid id)
        {
            var model = new CompanyPageViewModel();
            var company = _componyService.GetById(id);
            if (company != null)
            {
                model = Mapper.Map<CompanyPageViewModel>(company);
                return View(model);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult RefundPolicy(CompanyPageViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existObj = _componyService.GetById(model.Id);
                if (existObj != null)
                {
                    existObj.RefundPolicy = model.RefundPolicy;
                    existObj.RefundPolicyArabic = model.RefundPolicyArabic;
                    existObj.RefundPolicyKurdish = model.RefundPolicyKurdish;
                    existObj.RefundPolicyRussian = model.RefundPolicyRussian;
                }
                else
                {
                    var obj = Mapper.Map<Company>(model);
                    _componyService.Add(obj);
                }
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.InformationSavedSuccessfully, modalId = "companyRefundPolicyPageModal" });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult News(Guid id)
        {
            var model = new CompanyPageViewModel();
            var company = _componyService.GetById(id);
            if (company != null)
            {
                model = Mapper.Map<CompanyPageViewModel>(company);
                return View(model);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult News(CompanyPageViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existObj = _componyService.GetById(model.Id);
                if (existObj != null)
                {
                    existObj.News = model.News;
                    existObj.NewsArabic = model.NewsArabic;
                    existObj.NewsKurdish = model.NewsKurdish;
                    existObj.NewsRussian = model.NewsRussian;
                }
                else
                {
                    var obj = Mapper.Map<Company>(model);
                    _componyService.Add(obj);
                }
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.InformationSavedSuccessfully, modalId = "companyNewsPageModal" });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult OurCommudity(Guid id)
        {
            var model = new CompanyPageViewModel();
            var company = _componyService.GetById(id);
            if (company != null)
            {
                model = Mapper.Map<CompanyPageViewModel>(company);
                return View(model);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult OurCommudity(CompanyPageViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existObj = _componyService.GetById(model.Id);
                if (existObj != null)
                {
                    existObj.OurCommudity = model.OurCommudity;
                    existObj.OurCommudityArabic = model.OurCommudityArabic;
                    existObj.OurCommudityKurdish = model.OurCommudityKurdish;
                    existObj.OurCommudityRussian = model.OurCommudityRussian;
                }
                else
                {
                    var obj = Mapper.Map<Company>(model);
                    _componyService.Add(obj);
                }
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.InformationSavedSuccessfully, modalId = "companyOurCommunityPageModal" });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Terms(Guid id)
        {
            var model = new CompanyPageViewModel();
            var company = _componyService.GetById(id);
            if (company != null)
            {
                model = Mapper.Map<CompanyPageViewModel>(company);
                return View(model);
            }
            return View(model);
        }

        [HttpPost]
        public IActionResult Terms(CompanyPageViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existObj = _componyService.GetById(model.Id);
                if (existObj != null)
                {
                    existObj.TermsConditions = model.TermsConditions;
                    existObj.TermsConditionsArabic = model.TermsConditionsArabic;
                    existObj.TermsConditionsKurdish = model.TermsConditionsKurdish;
                    existObj.TermsConditionsRussian = model.TermsConditionsRussian;
                }
                else
                {
                    var obj = Mapper.Map<Company>(model);
                    _componyService.Add(obj);
                }
                _uow.Save();
                return Json(new { success = true, message = CompanyResource.InformationSavedSuccessfully, modalId = "termsConditionsPageModal" });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Pre-Order Design
        public async Task<IActionResult> PreOrderDesign()
        {
            var model = new PreOrderDesignViewModel();
            loadSectionDesign(model);
            loadViewOrderList(model, false);

            var company = await _componyService.GetAll().FirstOrDefaultAsync();
            if (company != null)
            {
                model.PreOrderViewOrder = company.PreOrderViewOrder;
                model.SectionDesign = company.SectionDesign;
                model.Id = company.Id;
            }

            return View(model);
        }

        [HttpPost]
        public IActionResult PreOrderDesign(PreOrderDesignViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existObj = _componyService.GetById(model.Id);
                if (existObj != null)
                {
                    existObj.PreOrderViewOrder = (int)model.PreOrderViewOrder;
                    existObj.SectionDesign = (SectionDesign)model.SectionDesign;
                }
                else
                {
                    var obj = Mapper.Map<Company>(model);
                    _componyService.Add(obj);
                }

                _uow.Save();
                return Json(new { success = true, message = CompanyResource.InformationSavedSuccessfully });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void loadSectionDesign(PreOrderDesignViewModel model)
        {
            model.SectionDesignList = ListHelper.GetEnumIntItems<SectionDesign>(withSelectedItems: true);
        }

        private void loadViewOrderList(PreOrderDesignViewModel model, bool isEdit)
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
        #endregion

        #region Other Function
        [HttpPost]
        public async Task<IActionResult> TurnOffWebsite()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null && user.UserType == UserType.Admin)
            {
                var companyInfo = await _componyService.GetAll().FirstOrDefaultAsync();
                if (companyInfo != null)
                {
                    companyInfo.IsShutdown = true;
                }
                else
                {
                    var company = new Company
                    {
                        Id = Guid.NewGuid(),
                        IsShutdown = true,
                        CreatedDate = DateTime.Now
                    };

                    _componyService.Add(company);
                }

                _uow.Save();
                await _userHub.ShutdownWebsite();
                return Json(new { success = true, message = Resource.Resource.Admin.BaseResource.WebsiteShutDown });
            }
            else
                return Json(new { success = false, message = Resource.Resource.BaseResource.AnErrorOccurred });
        }

        [HttpPost]
        public async Task<IActionResult> TurnOnWebsite()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null && user.UserType == UserType.Admin)
            {
                var companyInfo = await _componyService.GetAll().FirstOrDefaultAsync();
                if (companyInfo != null)
                {
                    companyInfo.IsShutdown = false;
                    _uow.Save();
                    await _userHub.ShutdownWebsite();
                    return Json(new { success = true, message = Resource.Resource.Admin.BaseResource.WebsiteActivated });
                }
                else
                    return Json(new { success = false, message = Resource.Resource.BaseResource.AnErrorOccurred });
            }
            else
                return Json(new { success = false, message = Resource.Resource.BaseResource.AnErrorOccurred });
        }

        private void uploadSiteLogo(CompanyViewModel model)
        {
            if (model.SiteLogo != null && model.SiteLogo.Base64Content != null)
            {
                var currentDocument = _documentService.GetById(model.SiteLogo.Id);
                if (currentDocument == null)
                {
                    deleteExistSiteLogo(model);
                    var document = new DocumentViewModel();
                    document.DocumentType = DocumentType.Logo;
                    document = _documentHelper.UploadFile(document, model.SiteLogo, 1, "Company", document.DocumentType);
                    setDocumentValue(model, document);
                    addLogoDocument(document);
                }
            }
        }

        private void deleteExistSiteLogo(CompanyViewModel model)
        {
            var existDocument = _documentService.GetAll().Where(a => a.RelatedId == model.Id && a.DocumentType == DocumentType.Logo && a.EntityName == "Company").FirstOrDefault();
            if (existDocument != null)
            {
                _documentService.Delete(existDocument);
                _documentHelper.DeleteFile("Company", 1, existDocument.FileName, "Orginal");
            }
        }

        private static void setDocumentValue(CompanyViewModel model, DocumentViewModel document)
        {
            document.FileName = model.SiteLogo.FileName;
            document.EntityName = "Company";
            document.RelatedId = model.Id;
        }

        private void addLogoDocument(DocumentViewModel documents)
        {
            var document = Mapper.Map<Document>(documents);
            _documentService.Add(document);
        }

        protected void loadSiteLogo(CompanyViewModel model)
        {
            var document = _documentService.GetAll().Where(a => a.RelatedId == model.Id && a.DocumentType == DocumentType.Logo && a.EntityName == "Company").FirstOrDefault();
            if (document != null)
            {
                model.SiteLogo = new FileUploadViewModel(document);
                model.SiteLogo.Base64Content = _documentHelper.ReadBase64Content(1, model.SiteLogo.EntityName, model.SiteLogo.FileName, "Orginal");
            }
            else
                model.SiteLogo = new FileUploadViewModel();
        }
        #endregion
    }
}
