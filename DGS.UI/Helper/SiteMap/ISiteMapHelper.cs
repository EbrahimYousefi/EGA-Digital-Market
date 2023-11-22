using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Routing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DGS.UI.Helper.SiteMap
{
    public interface ISiteMapHelper
    {
        public string AbsoluteRouteUrl(int code, string title, string entity, HttpContext httpContext);
        public IReadOnlyCollection<SitemapNode> GetSitemapNodes(HttpContext httpContext);
        public string SetSitemapDocument(IEnumerable<SitemapNode> sitemapNodes);
        public XDocument GetSitemapDocument();
        public IReadOnlyCollection<HomeSectionListViewModel> GetSectionSiteMap();
        public string SetSectionSiteMap(IEnumerable<HomeSectionListViewModel> models);
        public XDocument GetSectionDocument();
        public IReadOnlyCollection<PanelSearchViewModel> GetPanelSearch();
        public string SetPanelSearchDocument(IEnumerable<PanelSearchViewModel> models);
        public XDocument GetSearchPanelDocument();
    }
}
