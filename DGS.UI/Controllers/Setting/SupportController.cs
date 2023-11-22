using AutoMapper;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.EndUser.SupportPage;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Controllers.Setting
{
    [SiteSetting]
    [SetLanguage]
    public class SupportController : BaseController
    {
        private ISupportHubService _supporHubService;
        private IEntityHelper _entityHelper;
        public SupportController(
            ISupportHubService supporHubService,
            IEntityHelper entityHelper)
        {
            _supporHubService = supporHubService;
            _entityHelper = entityHelper;
        }

        [Route("/support")]
        public IActionResult Index()
        {
            var supportList = _supporHubService.GetAll().Where(a => a.ParentId == Guid.Empty || a.ParentId == null);
            var model = Mapper.Map<List<SupportHubViewModel>>(supportList);
            return View(model);
        }

        public IActionResult Hubs(int supportCode, string supportTitle)
        {
            return View(model: supportCode);
        }

        [HttpPost]
        public IActionResult GetSupportTitle(int supportCode)
        {
            if (supportCode != 0)
            {
                var currentSupport = _supporHubService.GetAll().Where(a => a.Code == supportCode && (a.ParentId == null || a.ParentId == Guid.Empty)).FirstOrDefault();
                if (currentSupport != null)
                    return Json(new { success = true, supportCode = currentSupport.Code, supportTitle = currentSupport.EnglishTitle });
                else
                {
                    var support = _supporHubService.GetAll().Where(a => a.ParentId == null || a.ParentId == Guid.Empty).FirstOrDefault();
                    if (support != null)
                        return Json(new { success = true, supportCode = support.Code, supportTitle = support.EnglishTitle });
                }
            }

            return Json(new { success = true, supportCode = 0, supportTitle = SupportPageResource.NoItemeToDisplay });
        }

        public IActionResult GetNavigationHub(int supportCode, string supportTitle)
        {
            var model = new HubsViewModel();

            var currentSupport = _supporHubService.GetAll().Where(a => a.Code == supportCode).FirstOrDefault();
            if (currentSupport != null)
            {
                var supportHubList = _supporHubService.GetAll().Where(a => (a.ParentId == null || a.ParentId == Guid.Empty) && a.SupportHubType == currentSupport.SupportHubType);
                if (supportHubList.Any())
                {
                    model.SupportList = Mapper.Map<List<SupportHubViewModel>>(supportHubList);
                    if (supportCode == 0)
                    {
                        model.CurrentSupportCode = supportHubList.Select(a => a.Code).FirstOrDefault();
                        model.CurrentSupportTitle = supportHubList.Select(a => a.EnglishTitle).FirstOrDefault();
                    }
                    else
                    {
                        model.CurrentSupportCode = supportCode;
                        model.CurrentSupportTitle = supportTitle;
                    }
                }
                else
                {
                    model.CurrentSupportTitle = supportTitle;
                    model.CurrentSupportCode = 0;
                }
            }
            else
            {
                model.CurrentSupportTitle = supportTitle;
                model.CurrentSupportCode = 0;
            }

            return View(model);
        }

        public IActionResult GetSubNavigationHub(int supportCode)
        {
            var support = _supporHubService.GetAll().Where(a => a.Code == supportCode && (a.ParentId == null || a.ParentId == Guid.Empty)).FirstOrDefault();
            if (support != null)
            {
                var subSupportList = _supporHubService.GetAll().Where(a => a.ParentId == support.Id);
                if (subSupportList.Any())
                {
                    var model = Mapper.Map<List<SubHubViewModel>>(subSupportList);
                    foreach (var item in model)
                    {
                        var lastLevelSupport = _supporHubService.GetAll().Where(a => a.ParentId == item.Id);
                        if (lastLevelSupport.Any())
                            item.ChildrenList = Mapper.Map<List<SubHubViewModel>>(lastLevelSupport);
                    }
                    return View(model);
                }
            }
            var emptyModel = new List<SubHubViewModel>();
            return View(emptyModel);
        }

        public IActionResult HubDescription(int supportCode, string supportTitle)
        {
            var support = _supporHubService.GetAll().Where(a => a.Code == supportCode).FirstOrDefault();
            if (support != null)
            {
                var model = Mapper.Map<HubDescriptionViewModel>(support);
                var parentSupport = _supporHubService.GetById(support.ParentId);
                if (parentSupport != null)
                {
                    model.ParentCode = parentSupport.Code;
                    model.ParentTitle = parentSupport.EnglishTitle;
                }
                return View(model);
            }
            else
                return RedirectToAction("Index", "Support");
        }
    }
}
