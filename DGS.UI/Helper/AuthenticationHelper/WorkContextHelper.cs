using DGS.Core.Services.Setting;
using DGS.UI.Helper.SecurityHelper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.AuthenticationHelper
{
    public class WorkContextHelper : IWorkContextHelper
    {
        private IUserService _userService;
        private IHttpContextAccessor _httpContextAccessor;
        public WorkContextHelper(
            IUserService userService,
            IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid GetCurrentUser()
        {
            string cookieName = CryptographyHelper.Encrypt("uL");
            if (_httpContextAccessor.HttpContext.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(_httpContextAccessor.HttpContext.Request.Cookies[cookieName].ToString()))
            {
                string userName = _httpContextAccessor.HttpContext.Request.Cookies[cookieName];
                userName = CryptographyHelper.Decrypt(userName);
                var user = _userService.GetAll().Where(a => a.UserName == userName).FirstOrDefault();
                if (user != null)
                    return user.Id;
            }

            return Guid.Empty;
        }

        public string GetCookieValue(string cookieName)
        {
            cookieName = CryptographyHelper.Encrypt(cookieName);
            if (_httpContextAccessor.HttpContext.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(_httpContextAccessor.HttpContext.Request.Cookies[cookieName].ToString()))
            {
                string cookieValue = _httpContextAccessor.HttpContext.Request.Cookies[cookieName];
                return cookieValue;
            }
            return string.Empty;
        }

        public bool checkIsCookie(string cookieName)
        {
            cookieName = CryptographyHelper.Encrypt(cookieName);
            if (_httpContextAccessor.HttpContext.Request.Cookies[cookieName] != null && !string.IsNullOrEmpty(_httpContextAccessor.HttpContext.Request.Cookies[cookieName].ToString()))
                return true;
            else
                return false;
        }
    }
}
