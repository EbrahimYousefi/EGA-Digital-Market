using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SupportHubHelper
{
    public class SupportHubHelper : ISupportHubHelper
    {
        private ISupportHubService _supportHubService;
        public SupportHubHelper(ISupportHubService supportHubService)
        {
            _supportHubService = supportHubService;
        }

        public List<SupportHubJsTreeViewModel> getAllCategories(string parentIcon, string childIcon)
        {
            string ParentNodeIcon = parentIcon;
            var supportHusList = _supportHubService.GetAll()
                .Where(a => a.ParentId == null || a.ParentId == Guid.Empty)
                .Select(c => new SupportHubJsTreeViewModel { id = c.Id, text = c.EnglishTitle, code = c.Code, type = "navigation", icon = ParentNodeIcon }).ToList();

            foreach (var item in supportHusList)
            {
                bindSubCategories(item, 1, parentIcon, childIcon);
            }
            return supportHusList;
        }

        private void bindSubCategories(SupportHubJsTreeViewModel category, int level, string parentNodeIcon, string childNodeIcon)
        {
            string nodeIcon, nodeType;
            bindNodeAttribute(level, parentNodeIcon, childNodeIcon, out nodeIcon, out nodeType);

            var subCategories = _supportHubService.GetAll()
                .Where(a => a.ParentId == category.id)
                .Select(c => new SupportHubJsTreeViewModel { id = c.Id, text = c.EnglishTitle, code = c.Code, type = nodeType, icon = nodeIcon }).ToList();

            foreach (var item in subCategories)
            {
                bindSubCategories(item, 2, parentNodeIcon, childNodeIcon);
                category.children.Add(item);
            }
        }

        private static void bindNodeAttribute(int level, string parentNodeIcon, string childNodeIcon, out string nodeIcon, out string nodeType)
        {
            nodeIcon = "";
            nodeType = "";
            if (level == 1)
            {
                nodeType = "subNavigation";
                nodeIcon = parentNodeIcon;
            }
            else if (level == 2)
            {
                nodeType = "supportDescription";
                nodeIcon = childNodeIcon;
            }
        }
    }
}
