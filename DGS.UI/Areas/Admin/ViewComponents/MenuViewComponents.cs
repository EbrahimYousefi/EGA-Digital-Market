using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Helper.AuthenticationHelper;
using DGS.UI.Helper.EntityHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewComponents
{
    public class MenuViewComponents : ViewComponent
    {
        private IUserService _userService;
        private IWorkContextHelper _workContextHelper;
        private IEntityHelper _entityHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public Guid UserId { get; set; }

        public MenuViewComponents(
            IUserService userService,
            IWorkContextHelper workContextHelper,
            IEntityHelper entityHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            _userService = userService;
            _workContextHelper = workContextHelper;
            _entityHelper = entityHelper;
            _httpContextAccessor = httpContextAccessor;
            GetCurrentUser();
        }

        public IViewComponentResult Invoke()
        {
            var user = _userService.GetById(UserId);
            if (user != null)
            {
                var model = new AdminMenuViewModel();
                model.UserType = user.UserType;
                if (model.UserType == UserType.SubAdmin)
                    model.UserRoles = _entityHelper.GetUserRoles(user.Id);

                return View(model);
            }

            _httpContextAccessor.HttpContext.Response.Redirect("'/Home/AccessDenied");
            return View();
        }

        private void GetCurrentUser()
        {
            UserId = _workContextHelper.GetCurrentUser();
        }
    }
}
