using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.UI.Helper.AuthenticationHelper;
using DGS.UI.Helper.EntityHelper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Threading.Tasks;

namespace DGS.UI.Attributes
{
    public class SiteSettingAttribute : ActionFilterAttribute
    {
        //private IEntityHelper _entityHelper;
        //private IUserService _userService;
        //private IWorkContextHelper _workContextHelper;

        public Guid UserId { get; set; }
        public UserType UserType { get; set; } = UserType.Unknown;

        public SiteSettingAttribute()
        {
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var siteStatus = getSiteStatus(filterContext);

            getCurrentUserId(filterContext);

            if (UserId != null && UserId != Guid.Empty)
                getUserType(filterContext, UserId);

            if (siteStatus && UserType != UserType.Admin)
                filterContext.Result = new RedirectResult("service-unavailable");
        }

        private void getCurrentUserId(ActionExecutingContext filterContext)
        {
            try
            {
               var _workContextHelper = (IWorkContextHelper)filterContext.HttpContext.RequestServices.GetService(typeof(IWorkContextHelper));
                UserId = _workContextHelper.GetCurrentUser();
            }
            catch
            {
                throw;
            }
        }

        private void getUserType(ActionExecutingContext filterContext, Guid userId)
        {
            try
            {
               var _userService = (IUserService)filterContext.HttpContext.RequestServices.GetService(typeof(IUserService));

                var user = _userService.GetAll().Where(a => a.Id == userId).FirstOrDefaultAsync();

                if (user != null)
                    UserType = user.Result.UserType;
            }
            catch
            {
                throw;
            }
        }

        private bool getSiteStatus(ActionExecutingContext filterContext)
        {
            try
            {
               var _entityHelper = (IEntityHelper)filterContext.HttpContext.RequestServices.GetService(typeof(IEntityHelper));
                var model = _entityHelper.GetSiteStatus();

                return model.Result;
            }
            catch
            {
                throw;
            }
        }
    }
}
