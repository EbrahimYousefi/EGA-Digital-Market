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
    public class AboutController : BaseController
    {
        private ICompanyService _companyService;
        private IEntityHelper _entityHelper;
        public AboutController(
            ICompanyService companyService,
            IEntityHelper entityHelper)
        {
            _companyService = companyService;
            _entityHelper = entityHelper;
        }

        [Route("/about")]
        public IActionResult Index()
        {
            var company = _companyService.GetAll().FirstOrDefault();

            var currentCulture = _entityHelper.GetCurrentCulture();

            if (currentCulture == "en")
                return View(model: company.AboutUs);
            else if (currentCulture == "ar" && !string.IsNullOrEmpty(company.AboutUsArabic))
                return View(model: company.AboutUsArabic);
            else if (currentCulture == "ar" && string.IsNullOrEmpty(company.AboutUsArabic))
                return View(model: company.AboutUs);
            else if (currentCulture == "ku" && !string.IsNullOrEmpty(company.AboutUsKurdish))
                return View(model: company.AboutUsKurdish);
            else if (currentCulture == "ku" && string.IsNullOrEmpty(company.AboutUsKurdish))
                return View(model: company.AboutUs);
            else if (currentCulture == "ru" && !string.IsNullOrEmpty(company.AboutUsRussian))
                return View(model: company.AboutUsRussian);
            else if (currentCulture == "ru" && string.IsNullOrEmpty(company.AboutUsRussian))
                return View(model: company.AboutUs);
            else
                return View(model: company.AboutUs);
        }
    }
}
