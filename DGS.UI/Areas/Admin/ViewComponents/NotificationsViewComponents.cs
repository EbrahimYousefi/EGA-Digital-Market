using DGS.Core.Services.Setting;
using DGS.UI.Helper.AuthenticationHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewComponents
{
    public class NotificationsViewComponents : ViewComponent
    {
        private IUserService _userService;
        private IWorkContextHelper _workContextHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public Guid UserId { get; set; }

        public NotificationsViewComponents(
            IUserService userService,
            IWorkContextHelper workContextHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _workContextHelper = workContextHelper;
            _httpContextAccessor = httpContextAccessor;
            GetCurrentUser();
        }

        public IViewComponentResult Invoke()
        {
            var user = _userService.GetById(UserId);
            if (user != null)
            {
                return View(model: user.UserType);
            }
            _httpContextAccessor.HttpContext.Response.Redirect("/Home/AccessDenied");
            return View();
        }

        private void GetCurrentUser()
        {
            UserId = _workContextHelper.GetCurrentUser();
        }
    }
}
