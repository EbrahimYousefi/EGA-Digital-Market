using DGS.UI.Helper.AuthenticationHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SecurityHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Attributes
{
    public class SetLanguageAttribute : ActionFilterAttribute
    {
        //private IWorkContextHelper _workContextHelper;
        //private IEntityHelper _entityHelper;

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string languageCookieValue = getCurrentLanguageCookie(filterContext);
            if (string.IsNullOrEmpty(languageCookieValue))
            {
                addCurrentCulture("en");
                addLanguageCookieValue("userlanguage", "en", filterContext);
            }
            else
            {
                var currentCookieCulture = CryptographyHelper.Decrypt(languageCookieValue);
                var currentCulture = getCurrentCurrentCulture(filterContext);

                if (currentCookieCulture != currentCulture)
                {
                    filterContext.HttpContext.Response.Cookies.Delete(CryptographyHelper.Encrypt("userlanguage"));
                    addLanguageCookieValue("userlanguage", currentCookieCulture, filterContext);
                    addCurrentCulture(currentCookieCulture);
                }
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

        private void addLanguageCookieValue(string cookieName, string value, ActionExecutingContext filterContext)
        {
            var cookieOption = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(5),
                Path = "/",
                HttpOnly = false,
                IsEssential = true,
            };

            filterContext.HttpContext.Response.Cookies.Append(CryptographyHelper.Encrypt(cookieName), CryptographyHelper.Encrypt(value), cookieOption);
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
