using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Commudity;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace DGS.UI.Helper.SiteMap
{
    public class SiteMapHelper : ISiteMapHelper
    {
        private IProductService _productService;
        private ICategoryService _categoryService;
        private IHomeSectionCategoryService _homeSectionCategoryService;
        private IProductCategoryService _productCategoryService;
        private IProductTagService _productTagService;
        private IDocumentService _documentService;
        private IUserService _userService;
        private IOrderItemService _orderItemService;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        public SiteMapHelper(
            IProductService productService,
            ICategoryService categoryService,
            IHomeSectionCategoryService homeSectionCategoryService,
            IProductCategoryService productCategoryService,
            IProductTagService productTagService,
            IDocumentService documentService,
            IUserService userService,
            IOrderItemService orderItemService,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment)
        {
            _productService = productService;
            _categoryService = categoryService;
            _homeSectionCategoryService = homeSectionCategoryService;
            _productCategoryService = productCategoryService;
            _productTagService = productTagService;
            _documentService = documentService;
            _userService = userService;
            _orderItemService = orderItemService;
            _settings = settings;
            _environment = environment;
        }

        public IReadOnlyCollection<SitemapNode> GetSitemapNodes(HttpContext httpContext)
        {
            var nodes = new List<SitemapNode>();

            var productList = _productService.GetAll().Where(a => a.Status == Status.Accepted && (a.IsPrivate == false || a.IsPublic == true));

            var productNodes = Mapper.Map<List<SitemapNode>>(productList);
            productNodes = productNodes.Select(c => { c.Url = AbsoluteRouteUrl(c.Code, c.EnglishTitle, "details", httpContext); return c; }).ToList();

            nodes.AddRange(productNodes);

            var categoryList = _categoryService.GetAll();

            var categoryNodes = Mapper.Map<List<SitemapNode>>(categoryList);
            categoryNodes = categoryNodes.Select(c => { c.Url = AbsoluteRouteUrl(c.Code, c.EnglishTitle, "category", httpContext); return c; }).ToList();

            nodes.AddRange(categoryNodes);

            nodes = nodes.Select(c => { c.Priority = 1; return c; }).ToList();
            nodes = nodes.Select(c => { c.Frequency = SitemapFrequency.Daily; return c; }).ToList();
            nodes = nodes.Select(c => { c.LastModified = DateTime.Now; return c; }).ToList();

            return nodes;
        }

        public string SetSitemapDocument(IEnumerable<SitemapNode> sitemapNodes)
        {
            XNamespace xmlns = string.Empty;
            XElement root = new XElement(xmlns + "urlset");

            foreach (var sitemapNode in sitemapNodes)
            {
                XElement urlElement = new XElement(
                    xmlns + "url",
                    new XElement(xmlns + "loc", Uri.EscapeUriString(sitemapNode.Url)),
                    sitemapNode.LastModified == null ? null : new XElement(
                        xmlns + "lastmod",
                        sitemapNode.LastModified.Value.ToLocalTime().ToString("yyyy-MM-ddTHH:mm:sszzz")),
                    sitemapNode.Frequency == null ? null : new XElement(
                        xmlns + "changefreq",
                        sitemapNode.Frequency.Value.ToString().ToLowerInvariant()),
                    sitemapNode.Priority == null ? null : new XElement(
                        xmlns + "priority",
                        sitemapNode.Priority.Value.ToString("F1", CultureInfo.InvariantCulture)),
                    sitemapNode.EnglishTitle == null ? null : new XElement(
                        xmlns + "title",
                        sitemapNode.EnglishTitle.ToString()),
                    sitemapNode.Code == 0 ? null : new XElement(
                        xmlns + "code",
                        sitemapNode.Code.ToString()),
                    sitemapNode.Id == null ? null : new XElement(
                        xmlns + "id",
                        sitemapNode.Id.ToString()),
                    sitemapNode.ReleaseDate == null ? null : new XElement(
                        xmlns + "releaseDate",
                        sitemapNode.ReleaseDate.Value.ToLocalTime().ToString("yyyy-MM-ddTHH:mm:sszzz")),
                    new XElement(
                        xmlns + "isDeleted",
                        sitemapNode.IsDeleted),
                    new XElement(
                        xmlns + "isPreorder",
                        sitemapNode.IsPreorder),
                    new XElement(
                        xmlns + "status",
                        sitemapNode.Status));

                root.Add(urlElement);
            }

            XDocument document = new XDocument(root);

            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");

            if (!Directory.Exists(siteMapFolder))
                Directory.CreateDirectory(siteMapFolder);

            byte[] output = Encoding.UTF8.GetBytes(document.ToString());

            FileStream fileStream = File.Create($"{siteMapFolder}\\siteMap.xml");
            fileStream.Write(output, 0, output.Length);
            fileStream.Close();

            return document.ToString();
        }

        public XDocument GetSitemapDocument()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\siteMap.xml";

            if (File.Exists(filePath))
            {
                var xmlcontents = XDocument.Load(filePath);
                return xmlcontents;
            }
            else
                return null;
        }

        public IReadOnlyCollection<PanelSearchViewModel> GetPanelSearch()
        {
            var nodes = new List<PanelSearchViewModel>();

            var productList = _productService.GetAll().Where(a => a.Status == Status.Accepted);
            var productNodes = Mapper.Map<List<PanelSearchViewModel>>(productList);
            productNodes = productNodes.Select(c => { c.Url = "/Admin/Product/Edit?id=" + c.Id; return c; }).ToList();
            productNodes = productNodes.Select(c => { c.ModalId = "updateProductModal"; return c; }).ToList();
            productNodes = productNodes.Select(c => { c.ModalSize = "xl"; return c; }).ToList();
            productNodes = productNodes.Select(c => { c.ModalTitle = "Product Details"; return c; }).ToList();
            productNodes = productNodes.Select(c => { c.EnglishTitle = c.EnglishTitle + " - product"; return c; }).ToList();

            nodes.AddRange(productNodes);

            var userList = _userService.GetAll();
            var userNodes = Mapper.Map<List<PanelSearchViewModel>>(userList);
            userNodes = userNodes.Select(c => { c.Url = "/Admin/User/Edit/" + c.Id; return c; }).ToList();
            userNodes = userNodes.Select(c => { c.ModalId = "updateUserModal"; return c; }).ToList();
            userNodes = userNodes.Select(c => { c.ModalSize = "xl"; return c; }).ToList();
            userNodes = userNodes.Select(c => { c.ModalTitle = "User Details"; return c; }).ToList();
            userNodes = userNodes.Select(c => { c.EnglishTitle = c.Email + " - user"; return c; }).ToList();

            nodes.AddRange(userNodes);

            var orderItemList = _orderItemService.GetAll().Include(a => a.ProductUser).AsQueryable();
            var orderItemNodes = Mapper.Map<List<PanelSearchViewModel>>(orderItemList);
            orderItemNodes = orderItemNodes.Select(c => { c.Url = "/Admin/Order/TransactionInformation/" + c.Id; return c; }).ToList();
            orderItemNodes = orderItemNodes.Select(c => { c.ModalId = "transactionInformationModal"; return c; }).ToList();
            orderItemNodes = orderItemNodes.Select(c => { c.ModalSize = "xl"; return c; }).ToList();
            orderItemNodes = orderItemNodes.Select(c => { c.ModalTitle = "Transaction Information"; return c; }).ToList();
            orderItemNodes = orderItemNodes.Select(c => { c.EnglishTitle = c.OrderItemNo + " - order"; return c; }).ToList();

            nodes.AddRange(orderItemNodes);

            return nodes;
        }

        public string SetPanelSearchDocument(IEnumerable<PanelSearchViewModel> models)
        {
            XNamespace xmlns = string.Empty;
            XElement root = new XElement(xmlns + "urlset");

            foreach (var sitemapNode in models)
            {
                XElement urlElement = new XElement(
                    xmlns + "url",
                    new XElement(xmlns + "loc", Uri.EscapeUriString(sitemapNode.Url)),
                    sitemapNode.EnglishTitle == null ? null : new XElement(
                        xmlns + "title",
                        sitemapNode.EnglishTitle.ToString()),
                    sitemapNode.ModalTitle == null ? null : new XElement(
                        xmlns + "modalTitle",
                        sitemapNode.ModalTitle.ToString()),
                    sitemapNode.ModalSize == null ? null : new XElement(
                        xmlns + "modalSize",
                        sitemapNode.ModalSize.ToString()),
                    sitemapNode.ModalId == null ? null : new XElement(
                        xmlns + "modalId",
                        sitemapNode.ModalId.ToString()),
                    sitemapNode.Code == 0 ? null : new XElement(
                        xmlns + "code",
                        sitemapNode.Code.ToString()),
                    sitemapNode.Id == null ? null : new XElement(
                        xmlns + "id",
                        sitemapNode.Id.ToString()),
                    (sitemapNode.ProductUserUserId == null || sitemapNode.ProductUserUserId == Guid.Empty) ? null : new XElement(
                        xmlns + "userId",
                        sitemapNode.ProductUserUserId.ToString()));

                root.Add(urlElement);
            }

            XDocument document = new XDocument(root);

            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");

            if (!Directory.Exists(siteMapFolder))
                Directory.CreateDirectory(siteMapFolder);

            byte[] output = Encoding.UTF8.GetBytes(document.ToString());

            FileStream fileStream = File.Create($"{siteMapFolder}\\searchPanel.xml");
            fileStream.Write(output, 0, output.Length);
            fileStream.Close();

            return document.ToString();
        }

        public XDocument GetSearchPanelDocument()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\searchPanel.xml";

            if (File.Exists(filePath))
            {
                var xmlcontents = XDocument.Load(filePath);
                return xmlcontents;
            }
            else
                return null;
        }

        public IReadOnlyCollection<HomeSectionListViewModel> GetSectionSiteMap()
        {
            var models = new List<HomeSectionListViewModel>();
            var homeSectionCategories = _homeSectionCategoryService.GetAll().Include(a => a.HomeSection).Where(a => a.HomeSection.IsDeleted == false).AsEnumerable();

            if (homeSectionCategories.Any())
            {
                var productCategoryList = _productCategoryService.GetAll().Include(a => a.Product).Where(p => (p.Product.ReleaseDate < DateTime.Now || p.Product.IsPreorder == false) && p.Product.Status == Status.Accepted && p.Product.IsDeleted == false && (p.Product.IsPrivate == false || p.Product.IsPublic == true)).AsEnumerable();
                if (productCategoryList.Any())
                {
                    var productSectionList = homeSectionCategories.Join(productCategoryList, a => a.CategoryId, b => b.CategoryId, (first, second) => new
                    {
                        first.HomeSection.Id,
                        first.HomeSection.Title,
                        first.HomeSection.KurdishTitle,
                        first.HomeSection.ArabicTitle,
                        first.HomeSection.RussianTitle,
                        first.HomeSection.ViewOrder,
                        first.HomeSection.SectionDesign,
                        first.HomeSection.IsDeleted,
                        ProductList = second.Product
                    });

                    var productSectionListDistinct = productSectionList.GroupBy(g => g.Id).AsEnumerable();

                    var productList = productSectionListDistinct.Select(a => new
                    {
                        Id = a.Key,
                        Title = a.Select(a => a.Title).First(),
                        KurdishTitle = a.Select(a => a.KurdishTitle).First(),
                        ArabicTitle = a.Select(a => a.ArabicTitle).First(),
                        RussianTitle = a.Select(a => a.RussianTitle).First(),
                        ViewOrder = a.Select(a => a.ViewOrder).First(),
                        SectionDesign = a.Select(a => a.SectionDesign).First(),
                        ProductList = a.Select(a => a.ProductList).GroupBy(g => g.Id).Select(g => g.First()).ToList(),
                    }).AsEnumerable();

                    models = Mapper.Map<List<HomeSectionListViewModel>>(productList);

                    models = models.OrderBy(a => a.ViewOrder).ToList();

                    if (models.Any())
                    {
                        foreach (var sectionItem in models)
                        {
                            foreach (var productItem in sectionItem.ProductList)
                            {
                                var currentProduct = Mapper.Map<ProductShowViewModel>(productItem);
                                getPlatformoIcon(currentProduct);
                                getProductCoverImage(currentProduct);
                            }
                        }
                    }
                }
            }

            return models;
        }

        public string SetSectionSiteMap(IEnumerable<HomeSectionListViewModel> models)
        {
            XNamespace xmlns = string.Empty;
            XElement root = new XElement(xmlns + "sections");

            foreach (var sectionItem in models)
            {
                XElement sectionElement = new XElement(
                    xmlns + "section",
                    sectionItem.Title == null ? null : new XElement(
                        xmlns + "title",
                        sectionItem.Title.ToString()),
                    sectionItem.KurdishTitle == null ? null : new XElement(
                        xmlns + "kurdishtitle",
                        sectionItem.KurdishTitle.ToString()),
                    sectionItem.ArabicTitle == null ? null : new XElement(
                        xmlns + "arabictitle",
                        sectionItem.ArabicTitle.ToString()),
                    sectionItem.RussianTitle == null ? null : new XElement(
                        xmlns + "russiantitle",
                        sectionItem.RussianTitle.ToString()),
                    new XElement(
                        xmlns + "viewOrder",
                        sectionItem.ViewOrder.ToString()),
                    new XElement(
                        xmlns + "sectionDesign",
                        sectionItem.SectionDesign.ToString()),
                    new XElement(
                        xmlns + "isDeleted",
                        sectionItem.IsDeleted));

                foreach (var productItem in sectionItem.ProductList)
                {
                    XElement productElement = new XElement(
                    xmlns + "product",
                    productItem.EnglishTitle == null ? null : new XElement(
                        xmlns + "title",
                        productItem.EnglishTitle.ToString()),
                    productItem.KurdishTitle == null ? new XElement(
                        xmlns + "kurdishtitle",
                        productItem.EnglishTitle.ToString()) : new XElement(
                        xmlns + "kurdishtitle",
                        productItem.KurdishTitle.ToString()),
                    productItem.ArabicTitle == null ? new XElement(
                        xmlns + "arabictitle",
                        productItem.EnglishTitle.ToString()) : new XElement(
                        xmlns + "arabictitle",
                        productItem.ArabicTitle.ToString()),
                    productItem.RussianTitle == null ? new XElement(
                        xmlns + "russiantitle",
                        productItem.EnglishTitle.ToString()) : new XElement(
                        xmlns + "russiantitle",
                        productItem.RussianTitle.ToString()),
                    productItem.Code == 0 ? null : new XElement(
                        xmlns + "code",
                        productItem.Code.ToString()),
                    productItem.Id == null ? null : new XElement(
                        xmlns + "id",
                        productItem.Id.ToString()),
                    productItem.ReleaseDate == null ? null : new XElement(
                        xmlns + "releaseDate",
                        productItem.ReleaseDate.Value.ToLocalTime().ToString("yyyy-MM-ddTHH:mm:sszzz")),
                    productItem.CreatedDate == null ? null : new XElement(
                        xmlns + "createdDate",
                        productItem.CreatedDate.ToLocalTime().ToString("yyyy-MM-ddTHH:mm:sszzz")),
                    new XElement(
                        xmlns + "isPreorder",
                        productItem.IsPreorder),
                    new XElement(
                        xmlns + "platformIconCode",
                        productItem.PlatformIconCode),
                    productItem.Document == null ? new XElement(
                        xmlns + "coverName",
                        "noCover_" + productItem.Code.ToString()) : new XElement(
                        xmlns + "coverName",
                        productItem.Document.FileName.ToString()),
                    productItem.PlatformIcon == null ? new XElement(
                        xmlns + "iconName",
                        "noPlatform_" + productItem.Code.ToString()) : new XElement(
                        xmlns + "iconName",
                        productItem.PlatformIcon.FileName.ToString()));

                    sectionElement.Add(productElement);
                }

                root.Add(sectionElement);
            }

            XDocument document = new XDocument(root);

            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");

            if (!Directory.Exists(siteMapFolder))
                Directory.CreateDirectory(siteMapFolder);

            byte[] output = Encoding.UTF8.GetBytes(document.ToString());

            FileStream fileStream = File.Create($"{siteMapFolder}\\section.xml");
            fileStream.Write(output, 0, output.Length);
            fileStream.Close();

            return document.ToString();
        }

        public XDocument GetSectionDocument()
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\section.xml";

            if (File.Exists(filePath))
            {
                var xmlcontents = XDocument.Load(filePath);
                return xmlcontents;
            }
            else
                return null;
        }

        public string AbsoluteRouteUrl(int code, string title, string entity, HttpContext httpContext)
        {
            string standardTitle = Regex.Replace(title, @"[^\w\d]", "-").ToUpper();
            standardTitle = Regex.Replace(standardTitle, @"\-+", "-");

            var scheme = httpContext.Request.Scheme;
            var host = httpContext.Request.Host;

            string url = string.Empty;
            if (entity == "details")
                url = String.Format(scheme + "://" + host + "/{0}/{1}/{2}/{3}", "product", entity, code, standardTitle);
            else
                url = String.Format(scheme + "://" + host + "/{0}/{1}/{2}", entity, code, standardTitle);

            return url;
        }

        private void getProductCoverImage(ProductShowViewModel currentProduct)
        {
            var defaultDocument = getProductDocument(currentProduct.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentProduct.Document = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private void getPlatformoIcon(ProductShowViewModel currentProduct)
        {
            var productTagPlatform = _productTagService.GetAll().Where(a => a.ProductId == currentProduct.Id && a.Tag.TagType == TagType.Platform).Select(t => t.Tag).FirstOrDefault();
            if (productTagPlatform != null)
            {
                var platformIcon = getProductDocument(productTagPlatform.Id, DocumentType.Icon);
                currentProduct.PlatformIcon = Mapper.Map<DocumentViewModel>(platformIcon);
                currentProduct.PlatformIconCode = productTagPlatform.Code;
            }
        }

        private Document getProductDocument(Guid relatedId, DocumentType documentType)
        {
            var document = _documentService.GetAll().Where(a => a.RelatedId == relatedId && a.DocumentType == documentType).FirstOrDefault();
            return document;
        }
    }

    public class SitemapNode
    {
        public Guid Id { get; set; }
        public string EnglishTitle { get; set; }
        public int Code { get; set; }
        public SitemapFrequency? Frequency { get; set; }
        public DateTime? LastModified { get; set; }
        public double? Priority { get; set; }
        public string Url { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsPreorder { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public Status Status { get; set; }
    }

    public enum SitemapFrequency
    {
        Never,
        Yearly,
        Monthly,
        Weekly,
        Daily,
        Hourly,
        Always
    }
}