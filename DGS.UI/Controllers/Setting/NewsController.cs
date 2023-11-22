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
    public class NewsController : Controller
    {
        private ICompanyService _companyService;
        private IEntityHelper _entityHelper;

        public NewsController(
            ICompanyService companyService,
            IEntityHelper entityHelper)
        {
            _companyService = companyService;
            _entityHelper = entityHelper;
        }

        [Route("/news")]
        public IActionResult Index()
        {
            var company = _companyService.GetAll().FirstOrDefault();

            var currentCulture = _entityHelper.GetCurrentCulture();

            if (currentCulture == "en")
                return View(model: company.News);
            else if (currentCulture == "ar" && !string.IsNullOrEmpty(company.NewsArabic))
                return View(model: company.NewsArabic);
            else if (currentCulture == "ar" && string.IsNullOrEmpty(company.NewsArabic))
                return View(model: company.News);
            else if (currentCulture == "ku" && !string.IsNullOrEmpty(company.NewsKurdish))
                return View(model: company.NewsKurdish);
            else if (currentCulture == "ku" && string.IsNullOrEmpty(company.NewsKurdish))
                return View(model: company.News);
            else if (currentCulture == "ru" && !string.IsNullOrEmpty(company.NewsRussian))
                return View(model: company.NewsRussian);
            else if (currentCulture == "ru" && string.IsNullOrEmpty(company.NewsRussian))
                return View(model: company.News);
            else
                return View(model: company.News);
        }
    }
}
