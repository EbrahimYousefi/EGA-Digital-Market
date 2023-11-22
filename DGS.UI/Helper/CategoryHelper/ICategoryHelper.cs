using DGS.Core.DomainModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DGS.UI.Helper.CategoryHelper
{
    public interface ICategoryHelper
    {
        public List<CategoryJsTreeViewModel> GetAllCategories(string parentIcon, string childIcon);
        public string SetCategorySiteMap(IEnumerable<CategoryJsTreeViewModel> models);
        public XDocument GetCategoryDocument();
        public IEnumerable<Category> GetLastLevelCategory();
    }
}
