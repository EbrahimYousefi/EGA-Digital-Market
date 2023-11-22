using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using AutoMapper;
using DGS.Core.DomainModels.Blogs;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Blogs;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Attributes;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.ViewModels.Blogs;
using DGS.UI.ViewModels.Commudity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DGS.UI.Controllers.Blogs
{
    [SiteSetting]
    [SetLanguage]
    public class BlogController : BaseController
    {
        private IUserService _userService;
        private IBlogService _blogService;
        private IBlogRelatedProductsService _blogRelatedProductsService;
        private IBlogTagsService _blogTagsService;
        private ITagsService _tagsService;
        private IYoutubeLinkService _youtubeLinkService;
        private IEntityHelper _entityHelper;
        public BlogController(
            IUserService userService,
            IBlogService blogService,
            IBlogRelatedProductsService blogRelatedProductsService,
            IBlogTagsService blogTagsService,
            ITagsService tagsService,
            IYoutubeLinkService youtubeLinkService,
            IEntityHelper entityHelper,
            IHttpContextAccessor httpContextAccessor) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _blogService = blogService;
            _blogRelatedProductsService = blogRelatedProductsService;
            _blogTagsService = blogTagsService;
            _tagsService = tagsService;
            _youtubeLinkService = youtubeLinkService;
            _entityHelper = entityHelper;
        }

        #region Index
        public IActionResult Index(string tag)
        {
            return View(model: tag);
        }

        public IActionResult BlogList(BlogType? type, string tag)
        {
            var models = new List<BlogListViewModel>();

            var blogList = _blogService.GetAll().Where(a => a.IsDeleted == false).OrderByDescending(a => a.CreatedDate).AsQueryable();
            if (type != null)
                blogList = blogList.Where(a => a.BlogType == type);

            if (!string.IsNullOrEmpty(tag))
            {
                var tags = _tagsService.GetAll().Where(a => a.EnglishTitle.ToLower() == tag.ToLower()).FirstOrDefault();
                if (tags != null)
                {
                    var blogTags = _blogTagsService.GetAll().Where(a => a.TagsId == tags.Id);

                    blogList = blogList.Join(blogTags, a => a.Id, b => b.BlogId, (first, second) => first);
                }
            }

            if (blogList.Any())
            {
                models = Mapper.Map<List<BlogListViewModel>>(blogList);
                foreach (var item in models)
                    getBlogCoverImage(item);
            }

            return View(models);
        }

        public IActionResult BlogRelatedProducts(Guid? blogId)
        {
            var models = new List<ProductShowViewModel>();
            string favoriteCookieValue = string.Empty;
            string currencyCookieValue = _entityHelper.GetCookiesValue(HttpContext, "currency");
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
                favoriteCookieValue = _entityHelper.GetCookiesValue(HttpContext, "Favorite" + user.UserName);

            var blogRelatedProduct = _blogRelatedProductsService.GetAll().Include(a => a.Product).Where(p => p.Product.IsPrivate == false || p.Product.IsPublic == true).AsQueryable();
            if (blogRelatedProduct.Any())
            {
                if (blogId != null && blogId != Guid.Empty)
                    blogRelatedProduct = blogRelatedProduct.Where(a => a.BlogId == blogId);

                if (blogRelatedProduct.Any())
                {
                    var products = blogRelatedProduct.OrderByDescending(a => a.Product.CreatedDate).Select(a => a.Product).Take(5);
                    if (products.Any())
                    {
                        foreach (var productItem in products)
                        {
                            var currentProduct = Mapper.Map<ProductShowViewModel>(productItem);
                            _entityHelper.GetBestOffer(currentProduct, currencyCookieValue);
                            _entityHelper.GetPlatformoIcon(currentProduct);
                            checkIsFavorite(favoriteCookieValue, currentProduct);
                            getProductCoverImage(currentProduct);
                            if (currentProduct.ProductOffers != null)
                            {
                                currentProduct.ProductOffers.Price = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.Price);
                                currentProduct.ProductOffers.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.FinalPrice);
                                currentProduct.ProductOffers.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(currentProduct.ProductOffers.DiscountPrice);
                            }
                            models.Add(currentProduct);
                        }
                    }
                }
            }

            return View(models);
        }

        public IActionResult BlogTags()
        {
            var models = new List<BlogTagsListViewModel>();

            var tagList = _tagsService.GetAll();
            if (tagList.Any())
                models = Mapper.Map<List<BlogTagsListViewModel>>(tagList);

            return View(models);
        }
        #endregion

        #region Details
        public IActionResult Details(int blogCode, string blogTitle)
        {
            var blog = _blogService.GetAll().Include(a => a.User).Where(a => a.Code == blogCode).FirstOrDefault();
            if (blog != null)
            {
                var model = Mapper.Map<BlogDetailsViewModel>(blog);
                getBlogCoverImage(model);
                return View(model);
            }
            else
                return RedirectToAction("Index", "Blog");
        }

        public IActionResult RelatedPost(Guid blogId)
        {
            var models = new List<BlogListViewModel>();

            var obj = _blogService.GetById(blogId);
            if (obj != null)
            {
                var blogList = _blogService.GetAll().Where(a => a.Code != obj.Code 
                                                             && (a.EnglishTitle.Contains(obj.EnglishTitle)
                                                             || a.KurdishTitle.Contains(obj.KurdishTitle)
                                                             || a.EnglishShortDescription.Contains(obj.EnglishShortDescription)
                                                             || a.BlogType == obj.BlogType));
                if (blogList.Any())
                {
                    models = Mapper.Map<List<BlogListViewModel>>(blogList);
                    foreach (var item in models)
                        getBlogCoverImage(item);
                }
            }

            return View(models);
        }

        public IActionResult YoutubeVideo(Guid blogId)
        {
            var model = new BlogYoutubeVideoViewModel();

            var blog = _blogService.GetById(blogId);
            if (blog != null)
            {
                model.BlogTitle = blog.EnglishTitle;

                var youtubeLinkList = _youtubeLinkService.GetAll().Where(a => a.RelatedId == blog.Id && a.LinkType == LinkType.Blog);
                if (youtubeLinkList.Any())
                {
                    model.YoutubeLinkList = Mapper.Map<List<YoutubeLinkList>>(youtubeLinkList);
                    setYoutubeThumbNailLink(model.YoutubeLinkList);
                }
            }

            return View(model);
        }

        public IActionResult ShowYoutubeVideo(string videoId)
        {
            return View(model: videoId);
        }
        #endregion

        #region Other Function
        private void getBlogCoverImage(BlogListViewModel currentBlog)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentBlog.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentBlog.Document = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private void getBlogCoverImage(BlogDetailsViewModel currentBlog)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentBlog.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentBlog.Document = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private void checkIsFavorite(string favoriteCookieValue, ProductShowViewModel currentProduct)
        {
            bool isFavorite = _entityHelper.IsFavorite(favoriteCookieValue, currentProduct.Code.ToString());
            if (isFavorite)
                currentProduct.IsFavorite = true;
        }

        private void getProductCoverImage(ProductShowViewModel currentProduct)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentProduct.Id, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentProduct.Document = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private void setYoutubeThumbNailLink(List<YoutubeLinkList> youtubeLinks)
        {
            foreach (var item in youtubeLinks)
            {
                var videoId = getYouTubeVideoIdFromUrl(item.Link);
                var thumbNailLink = String.Format("https://img.youtube.com/vi/{0}/hqdefault.jpg", videoId);
                item.ThumbNailLink = thumbNailLink;
                item.LinkId = videoId;
            }
        }

        private string getYouTubeVideoIdFromUrl(string url)
        {
            Uri uri = null;

            if (!Uri.TryCreate(url, UriKind.Absolute, out uri))
            {
                try
                {
                    uri = new UriBuilder("http", url).Uri;
                }
                catch
                {
                    return "";
                }
            }

            string host = uri.Host;
            string[] youTubeHosts = { "www.youtube.com", "youtube.com", "youtu.be", "www.youtu.be" };
            if (!youTubeHosts.Contains(host))
                return "";

            var query = HttpUtility.ParseQueryString(uri.Query);

            if (query.AllKeys.Contains("v"))
            {
                return Regex.Match(query["v"], @"^[a-zA-Z0-9_-]{11}$").Value;
            }
            else if (query.AllKeys.Contains("u"))
            {
                return Regex.Match(query["u"], @"/watch\?v=([a-zA-Z0-9_-]{11})").Groups[1].Value;
            }
            else
            {
                var last = uri.Segments.Last().Replace("/", "");
                if (Regex.IsMatch(last, @"^v=[a-zA-Z0-9_-]{11}$"))
                    return last.Replace("v=", "");

                string[] segments = uri.Segments;
                if (segments.Length > 2 && segments[segments.Length - 2] != "v/" && segments[segments.Length - 2] != "watch/")
                    return "";

                return Regex.Match(last, @"^[a-zA-Z0-9_-]{11}$").Value;
            }
        }
        #endregion
    }
}
