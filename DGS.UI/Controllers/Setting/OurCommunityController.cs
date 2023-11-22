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
    public class OurCommunityController : BaseController
    {
        private ICompanyService _companyService;
        private IEntityHelper _entityHelper;
        public OurCommunityController(
            ICompanyService companyService,
            IEntityHelper entityHelper)
        {
            _companyService = companyService;
            _entityHelper = entityHelper;
        }

        [Route("/our-community")]
        public IActionResult Index()
        {
            var company = _companyService.GetAll().FirstOrDefault();

            var currentCulture = _entityHelper.GetCurrentCulture();

            if (currentCulture == "en")
                return View(model: company.OurCommudity);
            else if (currentCulture == "ar" && !string.IsNullOrEmpty(company.OurCommudityArabic))
                return View(model: company.OurCommudityArabic);
            else if (currentCulture == "ar" && string.IsNullOrEmpty(company.OurCommudityArabic))
                return View(model: company.OurCommudity);
            else if (currentCulture == "ku" && !string.IsNullOrEmpty(company.OurCommudityKurdish))
                return View(model: company.OurCommudityKurdish);
            else if (currentCulture == "ku" && string.IsNullOrEmpty(company.OurCommudityKurdish))
                return View(model: company.OurCommudity);
            else if (currentCulture == "ru" && !string.IsNullOrEmpty(company.OurCommudityRussian))
                return View(model: company.OurCommudityRussian);
            else if (currentCulture == "ru" && string.IsNullOrEmpty(company.OurCommudityRussian))
                return View(model: company.OurCommudity);
            else
                return View(model: company.OurCommudity);
        }
    }
}
