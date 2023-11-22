using DGS.Core.DomainModels.Commudity;
using DGS.Core.Services.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DGS.UI.Helper.CategoryHelper
{
    public class CategoryHelper : ICategoryHelper
    {
        private ICategoryService _categoryService;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;

        public CategoryHelper(
            ICategoryService categoryService,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment)
        {
            _categoryService = categoryService;
            _settings = settings;
            _environment = environment;
        }

        #region Main
        public List<CategoryJsTreeViewModel> GetAllCategories(string parentIcon, string childIcon)
        {
            string ParentNodeIcon = parentIcon;
            var Categories = _categoryService.GetAll()
                .Where(a => a.ParentId == null || a.ParentId == Guid.Empty)
                .Select(c => new CategoryJsTreeViewModel { id = c.Id, text = c.EnglishTitle, code = c.Code, type = "menu", icon = ParentNodeIcon }).ToList();

            foreach (var item in Categories)
            {
                bindSubCategories(item, 1, parentIcon, childIcon);
            }
            return Categories;
        }

        public string SetCategorySiteMap(IEnumerable<CategoryJsTreeViewModel> models)
        {
            XNamespace xmlns = string.Empty;
            XElement root = new XElement(xmlns + "categories");

            foreach (var menuItem in models)
            {
                XElement categoryElement = new XElement(
                    xmlns + "menu",
                    menuItem.id == null ? null : new XElement(
                        xmlns + "id",
                        menuItem.id.ToString()),
                    menuItem.text == null ? null : new XElement(
                        xmlns + "text",
                        menuItem.text.ToString()),
                    menuItem.icon == null ? null : new XElement(
                        xmlns + "icon",
                        menuItem.icon.ToString()),
                    menuItem.type == null ? null : new XElement(
                        xmlns + "type",
                        menuItem.type.ToString()),
                    new XElement(
                        xmlns + "code",
                        menuItem.code.ToString()));

                foreach (var subMenuItem in menuItem.children)
                {
                    XElement subMenuElement = new XElement(
                    xmlns + "submenu",
                    subMenuItem.id == null ? null : new XElement(
                        xmlns + "id",
                        subMenuItem.id.ToString()),
                    subMenuItem.text == null ? null : new XElement(
                        xmlns + "text",
                        subMenuItem.text.ToString()),
                    subMenuItem.icon == null ? null : new XElement(
                        xmlns + "icon",
                        subMenuItem.icon.ToString()),
                    subMenuItem.type == null ? null : new XElement(
                        xmlns + "type",
                        subMenuItem.type.ToString()),
                    new XElement(
                        xmlns + "code",
                        subMenuItem.code.ToString()));

                    foreach (var subCategoryItem in subMenuItem.children)
                    {
                        XElement subCategoryElement = new XElement(
                            xmlns + "subcategory",
                            subCategoryItem.id == null ? null : new XElement(
                                xmlns + "id",
                                subCategoryItem.id.ToString()),
                            subCategoryItem.text == null ? null : new XElement(
                                xmlns + "text",
                                subCategoryItem.text.ToString()),
                            subCategoryItem.icon == null ? null : new XElement(
                                xmlns + "icon",
                                subCategoryItem.icon.ToString()),
                            subCategoryItem.type == null ? null : new XElement(
                                xmlns + "type",
                                subCategoryItem.type.ToString()),
                            new XElement(
                                xmlns + "code",
                                subCategoryItem.code.ToString()));

                        subMenuElement.Add(subCategoryElement);
                    }

                    categoryElement.Add(subMenuElement);
                }

                root.Add(categoryElement);
            }

            XDocument document = new XDocument(root);

            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");

            if (!Directory.Exists(siteMapFolder))
                Directory.CreateDirectory(siteMapFolder);

            byte[] output = Encoding.UTF8.GetBytes(document.ToString());

            FileStream fileStream = File.Create($"{siteMapFolder}\\categories.xml");
            fileStream.Write(output, 0, output.Length);
            fileStream.Close();

            return document.ToString();
        }

        public XDocument GetCategoryDocument()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\categories.xml";

            if (File.Exists(filePath))
            {
                var xmlcontents = XDocument.Load(filePath);
                return xmlcontents;
            }
            else
                return null;
        }

        public IEnumerable<Category> GetLastLevelCategory()
        {
            IEnumerable<Category> model = null;
            var parentCategory = _categoryService.GetAll().Where(a => a.ParentId == null || a.ParentId == Guid.Empty).AsEnumerable();
            if (parentCategory.Any())
            {
                var subCategory = _categoryService.GetAll().Where(a => a.ParentId != null && a.ParentId != Guid.Empty).AsEnumerable();
                if (subCategory.Any())
                {
                    subCategory = subCategory.Join(parentCategory, a => a.ParentId, b => b.Id, (first, second) => first).AsEnumerable();
                    if (subCategory.Any())
                    {
                        var lastLevelCategory = _categoryService.GetAll().Where(a => a.ParentId != null && a.ParentId != Guid.Empty).AsEnumerable();
                        if (lastLevelCategory.Any())
                        {
                            lastLevelCategory = lastLevelCategory.Join(subCategory, a => a.ParentId, b => b.Id, (first, second) => first).AsEnumerable();
                            model = lastLevelCategory;
                        }
                    }
                }
            }

            model = model.Select(c => { c.EnglishTitle = System.Web.HttpUtility.HtmlDecode(c.EnglishTitle); return c; }).AsEnumerable();

            return model;
        }
        #endregion

        #region Other Function
        private void bindSubCategories(CategoryJsTreeViewModel category, int level, string parentNodeIcon, string childNodeIcon)
        {
            string nodeIcon, nodeType;
            bindNodeAttribute(level, parentNodeIcon, childNodeIcon, out nodeIcon, out nodeType);

            var subCategories = _categoryService.GetAll()
                .Where(a => a.ParentId == category.id)
                .Select(c => new CategoryJsTreeViewModel { id = c.Id, text = c.EnglishTitle, code = c.Code, type = nodeType, icon = nodeIcon }).ToList();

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
                nodeType = "category";
                nodeIcon = parentNodeIcon;
            }
            else if (level == 2)
            {
                nodeType = "subMenu";
                nodeIcon = childNodeIcon;
            }
        }
        #endregion
    }
}
