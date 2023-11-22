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
    public class TermsController : BaseController
    {
        private ICompanyService _companyService;
        private IEntityHelper _entityHelper;
        public TermsController(
            ICompanyService companyService,
            IEntityHelper entityHelper)
        {
            _companyService = companyService;
            _entityHelper = entityHelper;
        }

        [Route("/terms")]
        public IActionResult Index()
        {
            var company = _companyService.GetAll().FirstOrDefault();

            var currentCulture = _entityHelper.GetCurrentCulture();

            if (currentCulture == "en")
                return View(model: company.TermsConditions);
            else if (currentCulture == "ar" && !string.IsNullOrEmpty(company.TermsConditionsArabic))
                return View(model: company.TermsConditionsArabic);
            else if (currentCulture == "ar" && string.IsNullOrEmpty(company.TermsConditionsArabic))
                return View(model: company.TermsConditions);
            else if (currentCulture == "ku" && !string.IsNullOrEmpty(company.TermsConditionsKurdish))
                return View(model: company.TermsConditionsKurdish);
            else if (currentCulture == "ku" && string.IsNullOrEmpty(company.TermsConditionsKurdish))
                return View(model: company.TermsConditions);
            else if (currentCulture == "ru" && !string.IsNullOrEmpty(company.TermsConditionsRussian))
                return View(model: company.TermsConditionsRussian);
            else if (currentCulture == "ru" && string.IsNullOrEmpty(company.TermsConditionsRussian))
                return View(model: company.TermsConditions);
            else
                return View(model: company.TermsConditions);
        }
    }
}
