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
    public class RefundPolicyController : Controller
    {
        private ICompanyService _companyService;
        private IEntityHelper _entityHelper;
        public RefundPolicyController(
            ICompanyService companyService,
            IEntityHelper entityHelper)
        {
            _companyService = companyService;
            _entityHelper = entityHelper;
        }

        public IActionResult Index()
        {
            var company = _companyService.GetAll().FirstOrDefault();

            var currentCulture = _entityHelper.GetCurrentCulture();

            if (currentCulture == "en")
                return View(model: company.RefundPolicy);
            else if (currentCulture == "ar" && !string.IsNullOrEmpty(company.RefundPolicyArabic))
                return View(model: company.RefundPolicyArabic);
            else if (currentCulture == "ar" && string.IsNullOrEmpty(company.RefundPolicyArabic))
                return View(model: company.RefundPolicy);
            else if (currentCulture == "ku" && !string.IsNullOrEmpty(company.RefundPolicyKurdish))
                return View(model: company.RefundPolicyKurdish);
            else if (currentCulture == "ku" && string.IsNullOrEmpty(company.RefundPolicyKurdish))
                return View(model: company.RefundPolicy);
            else if (currentCulture == "ru" && !string.IsNullOrEmpty(company.RefundPolicyRussian))
                return View(model: company.RefundPolicyRussian);
            else if (currentCulture == "ru" && string.IsNullOrEmpty(company.RefundPolicyRussian))
                return View(model: company.RefundPolicy);
            else
                return View(model: company.RefundPolicy);
        }
    }
}
