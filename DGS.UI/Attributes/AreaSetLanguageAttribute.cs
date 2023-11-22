using DGS.UI.Helper.AuthenticationHelper;
using DGS.UI.Helper.EntityHelper;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Attributes
{
    public class AreaSetLanguageAttribute : ActionFilterAttribute
    {
        //private IWorkContextHelper _workContextHelper;
        //private IEntityHelper _entityHelper;

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string languageCookieValue = getCurrentLanguageCookie(filterContext);
            if (string.IsNullOrEmpty(languageCookieValue))
                addCurrentCulture("en");
            else
            {
                var currentCulture = getCurrentCurrentCulture(filterContext);

                if (currentCulture != "en")
                    addCurrentCulture("en");
            }
        }

        private string getCurrentLanguageCookie(ActionExecutingContext filterContext)
        {
           var _workContextHelper = (IWorkContextHelper)filterContext.HttpContext.RequestServices.GetService(typeof(IWorkContextHelper));
            var cookieValue = _workContextHelper.GetCookieValue("userlanguage");

            return cookieValue;
        }

        private string getCurrentCurrentCulture(ActionExecutingContext filterContext)
        {
            var _entityHelper = (IEntityHelper)filterContext.HttpContext.RequestServices.GetService(typeof(IEntityHelper));
            var currentCulture = _entityHelper.GetCurrentCulture();

            return currentCulture;
        }

        private static void addCurrentCulture(string culture)
        {
            var languageCulture = new CultureInfo(culture);

            CultureInfo.CurrentCulture = languageCulture;

            CultureInfo.CurrentUICulture = languageCulture;

            CultureInfo.DefaultThreadCurrentCulture = languageCulture;
            CultureInfo.DefaultThreadCurrentUICulture = languageCulture;
            System.Threading.Thread.CurrentThread.CurrentCulture.DateTimeFormat = new CultureInfo("en-GB").DateTimeFormat;
            System.Threading.Thread.CurrentThread.CurrentCulture.NumberFormat = new CultureInfo("en-US").NumberFormat;
        }
    }
}
