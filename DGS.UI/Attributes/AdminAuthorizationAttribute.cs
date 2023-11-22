using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.UI.Helper.AuthenticationHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Threading.Tasks;

namespace DGS.UI.Attributes
{
    public class AdminAuthorizationAttribute : ActionFilterAttribute
    {
        public AdminAuthorizationType Type { get; set; }
        //private IWorkContextHelper _workContextHelper;
        //private IUserService _userService;
        //private IEntityHelper _entityHelper;

        public AdminAuthorizationAttribute()
        {

        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string returnUri = string.Empty;

            var urlLengh = filterContext.RouteData.Values.Keys.Count();

            int count = 0;

            if (urlLengh > 3)
            {
                returnUri += "/";
                foreach (var key in filterContext.RouteData.Values.Keys)
                {
                    count++;
                    returnUri += filterContext.RouteData.Values[key] + "/";
                    if (count == 3)
                        break;
                }
            }
            else
                returnUri = filterContext.HttpContext.Request.Path.ToString();

            var userId = getCurrentUserId(filterContext);
            if (userId != null && userId != Guid.Empty)
            {
                var userType = getUserType(filterContext, userId);
                if (Type == AdminAuthorizationType.DoNotShow)
                    filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + "/dashboard");

                else if (userType == UserType.SubAdmin)
                {
                    var userRoles = getUserRoles(filterContext, userId);
                    if (!userRoles.Contains(returnUri))
                        filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + returnUri);
                }
                else if (Type == AdminAuthorizationType.AdminUser && userType != UserType.Admin && userType != UserType.SubAdmin)
                    filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + returnUri);

                else if (Type == AdminAuthorizationType.TypicalUser && userType != UserType.Admin && userType != UserType.Seller && userType != UserType.SubAdmin)
                    filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + returnUri);
            }
            else
                filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + returnUri);

        }

        private Guid getCurrentUserId(ActionExecutingContext filterContext)
        {
            try
            {
                var _workContextHelper = (IWorkContextHelper)filterContext.HttpContext.RequestServices.GetService(typeof(IWorkContextHelper));
                var userId = _workContextHelper.GetCurrentUser();

                return userId;
            }
            catch
            {
                throw;
            }
        }

        private UserType getUserType(ActionExecutingContext filterContext, Guid userId)
        {
            try
            {
                var _userService = (IUserService)filterContext.HttpContext.RequestServices.GetService(typeof(IUserService));
                var userType = _userService.GetById(userId).UserType;

                return userType;
            }
            catch
            {
                throw;
            }
        }

        private List<string> getUserRoles(ActionExecutingContext filterContext, Guid userId)
        {
            try
            {
                var _entityHelper = (IEntityHelper)filterContext.HttpContext.RequestServices.GetService(typeof(IEntityHelper));
                var model = _entityHelper.GetUserRoles(userId);

                return model;
            }
            catch
            {
                throw;
            }
        }

        public enum AdminAuthorizationType
        {
            AdminUser,
            TypicalUser,
            DoNotShow
        }
    }
}