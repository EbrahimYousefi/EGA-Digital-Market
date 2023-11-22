using DGS.Core.Services.Setting;
using DGS.UI.Attributes;
using DGS.UI.Helper.EntityHelper;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Controllers.Setting
{
    [SiteSetting]
    [SetLanguage]
    public class PrivacyAndCookiesController : Controller
    {
        private ICompanyService _companyService;
        private IEntityHelper _entityHelper;
        public PrivacyAndCookiesController(
            ICompanyService companyService,
            IEntityHelper entityHelper)
        {
            _companyService = companyService;
            _entityHelper = entityHelper;
        }

        [Route("/privacy-and-Cookies")]
        public IActionResult Index()
        {
            var company = _companyService.GetAll().FirstOrDefault();

            var currentCulture = _entityHelper.GetCurrentCulture();

            if (currentCulture == "en")
                return View(model: company.PrivacyCookies);
            else if (currentCulture == "ar" && !string.IsNullOrEmpty(company.PrivacyCookiesArabic))
                return View(model: company.PrivacyCookiesArabic);
            else if (currentCulture == "ar" && string.IsNullOrEmpty(company.PrivacyCookiesArabic))
                return View(model: company.PrivacyCookies);
            else if (currentCulture == "ku" && !string.IsNullOrEmpty(company.PrivacyCookiesKurdish))
                return View(model: company.PrivacyCookiesKurdish);
            else if (currentCulture == "ku" && string.IsNullOrEmpty(company.PrivacyCookiesKurdish))
                return View(model: company.PrivacyCookies);
            else if (currentCulture == "ru" && !string.IsNullOrEmpty(company.PrivacyCookiesRussian))
                return View(model: company.PrivacyCookiesRussian);
            else if (currentCulture == "ru" && string.IsNullOrEmpty(company.PrivacyCookiesRussian))
                return View(model: company.PrivacyCookies);
            else
                return View(model: company.PrivacyCookies);
        }
    }
}
