using DGS.UI.Helper.CategoryHelper;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewComponents
{
    public class MenuListViewComponent : ViewComponent
    {
        private ICategoryHelper _categoryHelper;
        public MenuListViewComponent(ICategoryHelper categoryHelper)
        {
            _categoryHelper = categoryHelper;
        }

        public IViewComponentResult Invoke()
        {
            var categories = _categoryHelper.GetAllCategories(null,null);
            return View(categories);
        }
    }
}
