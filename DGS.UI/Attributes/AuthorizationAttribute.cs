using Agrin2.Data;
using DGS.Core.Services.Setting;
using DGS.Infrastructure.Services.Setting;
using DGS.UI.Helper.AuthenticationHelper;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SecurityHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Attributes
{
    public class AuthorizationAttribute : ActionFilterAttribute
    {
        public AuthorizationType Type { get; set; }
        public string ReturnUri;

        public AuthorizationAttribute()
        {
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            string uSCookie = CryptographyHelper.Encrypt("uS");
            string uTCookie = CryptographyHelper.Encrypt("uT");

            ReturnUri = filterContext.HttpContext.Request.Path.ToString();

            if (Type == AuthorizationType.AdminUser)
            {
                if (!(filterContext.HttpContext.Request.Cookies[uSCookie] != null && filterContext.HttpContext.Request.Cookies[uSCookie] == CryptographyHelper.Encrypt("DGS_UserIsLogined") && filterContext.HttpContext.Request.Cookies[uTCookie] == CryptographyHelper.Encrypt("Admin")))
                    filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + ReturnUri);
            }
            else if (Type == AuthorizationType.SellerUser)
            {
                if (!(filterContext.HttpContext.Request.Cookies[uSCookie] != null && filterContext.HttpContext.Request.Cookies[uSCookie] == CryptographyHelper.Encrypt("DGS_UserIsLogined") && filterContext.HttpContext.Request.Cookies[uTCookie] == CryptographyHelper.Encrypt("Seller")))
                    filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + ReturnUri);
            }
            else if (Type == AuthorizationType.CustomerUser)
            {
                if (!(filterContext.HttpContext.Request.Cookies[uSCookie] != null && filterContext.HttpContext.Request.Cookies[uSCookie] == CryptographyHelper.Encrypt("DGS_UserIsLogined") && (filterContext.HttpContext.Request.Cookies[uTCookie] == CryptographyHelper.Encrypt("Customer")) || filterContext.HttpContext.Request.Cookies[uTCookie] == CryptographyHelper.Encrypt("Seller")))
                    filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + ReturnUri);
            }
            else if (Type == AuthorizationType.TypicalUser)
            {
                if (!(filterContext.HttpContext.Request.Cookies[uSCookie] != null && filterContext.HttpContext.Request.Cookies[uSCookie] == CryptographyHelper.Encrypt("DGS_UserIsLogined") && (filterContext.HttpContext.Request.Cookies[uTCookie] == CryptographyHelper.Encrypt("Admin")) || filterContext.HttpContext.Request.Cookies[uTCookie] == CryptographyHelper.Encrypt("Seller")))
                    filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + ReturnUri);
            }
            else if (Type == AuthorizationType.AllUser)
            {
                if (!(filterContext.HttpContext.Request.Cookies[uSCookie] != null && filterContext.HttpContext.Request.Cookies[uSCookie] == CryptographyHelper.Encrypt("DGS_UserIsLogined")))
                    filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + ReturnUri);
            }
            else
                filterContext.Result = new RedirectResult("/Home/AccessDenied?returnUri=" + ReturnUri);
        }

        public enum AuthorizationType
        {
            AdminUser,
            SellerUser,
            CustomerUser,
            TypicalUser,
            AllUser
        }
    }
}