using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.Grid;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Blogs;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Blogs;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Blogs;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.UI.Areas.Admin.ViewModels.Blogs;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Blogs
{
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    [Area("Admin")]
    public class BlogController : BaseController
    {
        private IUserService _userService;
        private IBlogService _blogService;
        private IBlogTagsService _blogTagsService;
        private ITagsService _tagsService;
        private IBlogRelatedProductsService _blogRelatedProductsService;
        private IProductService _productService;
        private IYoutubeLinkService _youtubeLinkService;
        private IDocumentHelper _documentHelper;
        private IDocumentService _documentService;
        private IEntityHelper _entityHelper;
        private IUnitOfWork _uow;
        public BlogController(
            IUserService userService,
            IBlogService blogService,
            IBlogTagsService blogTagsService,
            ITagsService tagsService,
            IBlogRelatedProductsService blogRelatedProductsService,
            IProductService productService,
            IYoutubeLinkService youtubeLinkService,
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            IEntityHelper entityHelper,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _blogService = blogService;
            _blogTagsService = blogTagsService;
            _tagsService = tagsService;
            _blogRelatedProductsService = blogRelatedProductsService;
            _productService = productService;
            _youtubeLinkService = youtubeLinkService;
            _documentHelper = documentHelper;
            _documentService = documentService;
            _entityHelper = entityHelper;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var blogList = _blogService.GetAll().Include(a => a.User).AsQueryable();

            if (user.UserType == UserType.SubAdmin)
                blogList = blogList.Where(a => a.UserId == user.Id);

            if (!string.IsNullOrEmpty(filterParameters))
                blogList = blogFilter(filterParameters, blogList);

            var pagesCount = await getPagesCount(blogList);
            blogList = blogList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<BlogViewModelList>>(blogList);
            var awroGridNuilder = new Agrin2GridBuilder<BlogViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Blog> blogFilter(string filterParameters, IQueryable<Blog> blogList)
        {
            blogList = blogList.Where(c => c.Code.Equals(filterParameters.ToLower())
                                        || c.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                        || c.ArabicTitle.ToLower().Contains(filterParameters.ToLower())
                                        || c.KurdishTitle.ToLower().Contains(filterParameters.ToLower())
                                        || c.EnglishShortDescription.ToLower().Contains(filterParameters.ToLower())
                                        || c.ArabicShortDescription.ToLower().Contains(filterParameters.ToLower())
                                        || c.KurdishShortDescription.ToLower().Contains(filterParameters.ToLower())
                                        || c.EnglishDescription.ToLower().Contains(filterParameters.ToLower())
                                        || c.ArabicDescription.ToLower().Contains(filterParameters.ToLower())
                                        || c.KurdishDescription.ToLower().Contains(filterParameters.ToLower()));
            return blogList;
        }

        private async Task<int> getPagesCount(IQueryable<Blog> blogList)
        {
            var walletCount = await blogList.CountAsync();
            var pagesCount = walletCount / ElementsCountPerPage + (walletCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        public async Task<IActionResult> Create()
        {
            var model = new BlogViewModel();
            loadBlogType(model);
            await setBlogCode(model);
            loadProductList(model, false);
            loadDocuments(model, false);
            loadTagsList(model, false);
            model.UserId = CurrentUser.UserId;
            return View(model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        [HttpPost]
        
        public async Task<IActionResult> Create(BlogViewModel model)
        {
            if (ModelState.IsValid)
            {
                await setBlogCode(model);

                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                    return Json(new { success = false, message = BlogResource.AddDefaultImageMessage });

                var kurdishDescription = !string.IsNullOrEmpty(model.KurdishDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.KurdishDescription)).Trim() : model.KurdishDescription;
                var arabicDescription = !string.IsNullOrEmpty(model.ArabicDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.ArabicDescription)).Trim() : model.ArabicDescription;
                var russianDescription = !string.IsNullOrEmpty(model.RussianDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.RussianDescription)).Trim() : model.RussianDescription;

                if (string.IsNullOrEmpty(kurdishDescription))
                    model.KurdishDescription = string.Empty;

                if (string.IsNullOrEmpty(arabicDescription))
                    model.ArabicDescription = string.Empty;

                if (string.IsNullOrEmpty(russianDescription))
                    model.RussianDescription = string.Empty;

                model.EnglishDescription = _entityHelper.RemoveStyleAttribute(model.EnglishDescription);
                model.KurdishDescription = _entityHelper.RemoveStyleAttribute(model.KurdishDescription);
                model.RussianDescription = _entityHelper.RemoveStyleAttribute(model.RussianDescription);
                model.ArabicDescription = _entityHelper.RemoveStyleAttribute(model.ArabicDescription);

                var obj = Mapper.Map<Blog>(model);

                _entityHelper.UploadGalleryDocument(model.Attachments, model.Id, model.Code, "Blog");
                _entityHelper.UploadDefaultDocument(model.DefaultImage, model.Id, model.Code, "Blog");

                addBlogTags(model.TagsIdList, model.Id);
                addBlogRelatedProducts(model.ProductIdList, model.Id);
                setYoutubeLink(model);

                obj.CreatedDate = DateTime.Now;
                _blogService.Add(obj);
                _uow.Save();
                return Json(new { success = true, message = BlogResource.BlogSavedSuccessfully });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }

        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        public IActionResult Edit(Guid id)
        {
            var obj = _blogService.GetById(id);
            var model = Mapper.Map<BlogViewModel>(obj);
            loadBlogType(model);
            loadProductList(model, true);
            loadDocuments(model, true);
            loadTagsList(model, true);
            loadYoutubeLinkList(model);
            return View("Create", model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
        [HttpPost]
        
        public IActionResult Edit(BlogViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                if (model.DefaultImage == null || model.DefaultImage.Base64Content == null)
                    return Json(new { success = false, message = BlogResource.AddDefaultImageMessage });

                var kurdishDescription = !string.IsNullOrEmpty(model.KurdishDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.KurdishDescription)).Trim() : model.KurdishDescription;
                var arabicDescription = !string.IsNullOrEmpty(model.ArabicDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.ArabicDescription)).Trim() : model.ArabicDescription;
                var russianDescription = !string.IsNullOrEmpty(model.RussianDescription) ? HttpUtility.HtmlDecode(_entityHelper.RemoveHTMLTags(model.RussianDescription)).Trim() : model.RussianDescription;

                if (string.IsNullOrEmpty(kurdishDescription))
                    model.KurdishDescription = string.Empty;

                if (string.IsNullOrEmpty(arabicDescription))
                    model.ArabicDescription = string.Empty;

                if (string.IsNullOrEmpty(russianDescription))
                    model.RussianDescription = string.Empty;

                model.EnglishDescription = _entityHelper.RemoveStyleAttribute(model.EnglishDescription);
                model.KurdishDescription = _entityHelper.RemoveStyleAttribute(model.KurdishDescription);
                model.RussianDescription = _entityHelper.RemoveStyleAttribute(model.RussianDescription);
                model.ArabicDescription = _entityHelper.RemoveStyleAttribute(model.ArabicDescription);

                var obj = _blogService.GetById(model.Id);
                Mapper.Map(model, obj);

                _entityHelper.UpdateGalleryDocument(model.Attachments, model.Id, model.Code, "Blog");
                _entityHelper.UpdateDefaultDocument(model.DefaultImage, model.Id, model.Code, "Blog");

                updateBlogTags(model.TagsIdList, model.Id);
                updateBlogRelatedProducts(model.ProductIdList, model.Id);
                updateYoutubeLink(model);

                _uow.Save();
                return Json(new { success = true, message = BlogResource.BlogEditedSuccessfully });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _blogService.GetById(id);

            if (obj != null)
            {
                try
                {
                    deleteAllBlogTags(obj.Id);
                    deleteAllBlogYoutubeLink(obj.Id);
                    deleteAllBlogRelatedProducts(obj.Id);

                    _entityHelper.DeleteAllDocuments(obj.Id, obj.Code, "Blog");

                    _blogService.Delete(obj);
                    _uow.Save();

                    return Json(new { success = true, message = BlogResource.BlogDeletedSuccessfully });
                }
                catch
                {
                    return Json(new { success = false, message = CategoryResource.YouCanNotDeleteThisitem });
                }
            }
            else
                return Json(new { success = false });
        }
        #endregion

        #region Other Function
        public IActionResult YoutubeLinkList(Guid blogId, string filterParameters)
        {
            var blogYoutubeLinkList = _youtubeLinkService.GetAll().Where(p => p.RelatedId == blogId && p.LinkType == LinkType.Blog);
            var result = Mapper.Map<List<YoutubeLinkViewModel>>(blogYoutubeLinkList);
            return new Agrin2JGrid2Builder<YoutubeLinkViewModel>(result);
        }

        private async Task setBlogCode(BlogViewModel model)
        {
            var existCode = _blogService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _blogService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _blogService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _blogService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 10001;
        }

        protected void loadDocuments(BlogViewModel model, bool editMode)
        {
            if (editMode)
            {
                var defaultDocument = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductCoverImage).FirstOrDefault();
                if (defaultDocument != null)
                {
                    model.DefaultImage = new FileUploadViewModel(defaultDocument);
                    model.DefaultImage.Base64Content = _documentHelper.ReadBase64Content(model.Code, model.DefaultImage.EntityName, model.DefaultImage.FileName, "Cover");
                }
                else
                    model.DefaultImage = new FileUploadViewModel();

                var documentsList = _documentService.GetAll().Where(c => c.RelatedId == model.Id && c.DocumentType == DocumentType.ProductGalleryImage).AsEnumerable();
                if (documentsList.Any())
                {
                    model.Attachments = new MultiFileUploadViewModel(documentsList.AsEnumerable());
                    foreach (var item in model.Attachments.ItemsList)
                        item.Base64Content = _documentHelper.ReadBase64Content(model.Code, item.EntityName, item.FileName, "Orginal");
                }
                else
                    model.Attachments = new MultiFileUploadViewModel();
            }
            else
                model.Attachments = new MultiFileUploadViewModel();
        }

        private void loadTagsList(BlogViewModel model, bool isEdit)
        {
            var tagsList = _tagsService.GetAll().AsEnumerable();
            model.TagsList = tagsList.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();

            if (isEdit)
            {
                var blogTagsList = _blogTagsService.GetAll().Include(t => t.Tags).Where(p => p.BlogId == model.Id).Select(t => t.Tags).ToList();
                model.TagsIdList.AddRange(Mapper.Map<List<Guid>>(blogTagsList.Select(t => t.Id)));
            }
        }

        private void loadProductList(BlogViewModel model, bool isEdit)
        {
            var productList = _productService.GetAll().Where(a => a.IsDeleted == false && (a.IsPrivate == false || a.IsPublic == true)).AsEnumerable();
            model.ProductList = productList.Select(c => new { c.Id, Title = c.EnglishTitle }).ConvertForDropdown();

            if (isEdit)
            {
                var blogRelatedProductsList = _blogRelatedProductsService.GetAll().Include(t => t.Product).Where(p => p.BlogId == model.Id).Select(t => t.Product).ToList();
                model.ProductIdList.AddRange(Mapper.Map<List<Guid>>(blogRelatedProductsList.Select(t => t.Id)));
            }
        }

        private void loadBlogType(BlogViewModel model)
        {
            model.BlogTypeList = ListHelper.GetEnumItems<BlogType>(withSelecteItems: true);
        }

        private void addBlogTags(List<Guid> tagsIdList, Guid blogId)
        {
            if (tagsIdList.Count() > 0)
            {
                foreach (var tagsId in tagsIdList)
                {
                    var blogTag = new BlogTags
                    {
                        Id = Guid.NewGuid(),
                        TagsId = tagsId,
                        BlogId = blogId,
                        CreatedDate = DateTime.Now,
                    };

                    _blogTagsService.Add(blogTag);
                }
            }
        }

        private void addBlogRelatedProducts(List<Guid> productIdList, Guid blogId)
        {
            if (productIdList.Count() > 0)
            {
                foreach (var productId in productIdList)
                {
                    var blogRelatedProducts = new BlogRelatedProducts
                    {
                        Id = Guid.NewGuid(),
                        ProductId = productId,
                        BlogId = blogId,
                        CreatedDate = DateTime.Now,
                    };

                    _blogRelatedProductsService.Add(blogRelatedProducts);
                }
            }
        }

        private void updateBlogTags(List<Guid> tagsIdList, Guid blogId)
        {
            var recentBlogTagsList = _blogTagsService.GetAll().Where(p => p.BlogId == blogId).Select(c => c.TagsId).ToList();
            if (tagsIdList != null)
            {
                var mustBeAddBlogTags = tagsIdList.Except(recentBlogTagsList).ToList();
                addBlogTags(mustBeAddBlogTags, blogId);
                var mustBeRemoveBlogTags = recentBlogTagsList.Except(tagsIdList).ToList();
                deleteBlogTags(mustBeRemoveBlogTags, blogId);
            }
            else
                deleteBlogTags(recentBlogTagsList, blogId);
        }

        private void deleteBlogTags(List<Guid> tagsIdList, Guid blogId)
        {
            if (tagsIdList.Count() > 0)
            {
                foreach (var item in tagsIdList)
                {
                    var blogTags = _blogTagsService.GetAll().Where(p => p.TagsId == item && p.BlogId == blogId).FirstOrDefault();
                    _blogTagsService.Delete(blogTags);
                }
            }
        }

        private void updateBlogRelatedProducts(List<Guid> productIdList, Guid blogId)
        {
            var recentBlogRelatedProductsList = _blogRelatedProductsService.GetAll().Where(p => p.BlogId == blogId).Select(c => c.ProductId).ToList();
            if (productIdList != null)
            {
                var mustBeAddBlogRelatedProducts = productIdList.Except(recentBlogRelatedProductsList).ToList();
                addBlogRelatedProducts(mustBeAddBlogRelatedProducts, blogId);
                var mustBeRemoveBlogRelatedProducts = recentBlogRelatedProductsList.Except(productIdList).ToList();
                deleteBlogRelatedProducts(mustBeRemoveBlogRelatedProducts, blogId);
            }
            else
                deleteBlogRelatedProducts(recentBlogRelatedProductsList, blogId);
        }

        private void deleteBlogRelatedProducts(List<Guid> productIdList, Guid blogId)
        {
            if (productIdList.Count() > 0)
            {
                foreach (var item in productIdList)
                {
                    var blogRelatedProducts = _blogRelatedProductsService.GetAll().Where(p => p.ProductId == item && p.BlogId == blogId).FirstOrDefault();
                    _blogRelatedProductsService.Delete(blogRelatedProducts);
                }
            }
        }

        private void setYoutubeLink(BlogViewModel model)
        {
            if (!string.IsNullOrEmpty(model.YoutubeLink))
            {
                model.YoutubeLink = model.YoutubeLink.Replace("\r", string.Empty).Replace(" ", string.Empty);

                var links = model.YoutubeLink.Split("\n");
                var distinctLinks = links.Distinct().ToList();
                addYoutubeLink(distinctLinks, model.Id);
            }
        }

        private void addYoutubeLink(List<string> links, Guid blogId)
        {
            if (links.Count() > 0)
            {
                foreach (var item in links)
                {
                    if (!string.IsNullOrEmpty(item) && item != string.Empty)
                    {
                        var youtubeLink = new YoutubeLink
                        {
                            Id = Guid.NewGuid(),
                            Link = item.Replace("\r", string.Empty),
                            RelatedId = blogId,
                            LinkType = LinkType.Blog,
                            CreatedDate = DateTime.Now
                        };

                        var link = Mapper.Map<YoutubeLink>(youtubeLink);
                        _youtubeLinkService.Add(link);
                    }
                }
            }
        }

        private void updateYoutubeLink(BlogViewModel model)
        {
            if (!string.IsNullOrEmpty(model.YoutubeLink) && model.YoutubeLink != "\r\n")
            {
                model.YoutubeLink = model.YoutubeLink.Replace("\r", string.Empty).Replace(" ", string.Empty);

                var links = model.YoutubeLink.Split("\n");
                var distinctLinks = links.Distinct().ToList();

                var recentYoutubeLinkList = _youtubeLinkService.GetAll().Where(a => a.RelatedId == model.Id && a.LinkType == LinkType.Blog).Select(a => a.Link).ToList();

                if (distinctLinks.Count() > 0)
                {
                    var mustBeAddYoutubeLink = distinctLinks.Except(recentYoutubeLinkList).ToList();
                    addYoutubeLink(mustBeAddYoutubeLink, model.Id);

                    var mustBeRemoveYoutubeLink = recentYoutubeLinkList.Except(distinctLinks).ToList();
                    deleteYoutubeLink(mustBeRemoveYoutubeLink, model.Id);
                }
                else
                    deleteAllBlogYoutubeLink(model.Id);
            }
            else
                deleteAllBlogYoutubeLink(model.Id);
        }

        private void deleteYoutubeLink(List<string> links, Guid blogId)
        {
            if (links.Count() > 0)
            {
                foreach (var item in links)
                {
                    var youtubeLink = _youtubeLinkService.GetAll().Where(a => a.RelatedId == blogId && a.LinkType == LinkType.Blog && a.Link == item).FirstOrDefault();
                    _youtubeLinkService.Delete(youtubeLink);
                }
            }
        }

        private void loadYoutubeLinkList(BlogViewModel model)
        {
            var youtubeLinkList = _youtubeLinkService.GetAll().Where(a => a.RelatedId == model.Id && a.LinkType == LinkType.Blog);
            if (youtubeLinkList.Any())
            {
                foreach (var item in youtubeLinkList)
                    model.YoutubeLink += item.Link.Replace("\r", string.Empty) + "\n";
            }
        }

        private void deleteAllBlogTags(Guid blogId)
        {
            var blogTags = _blogTagsService.GetAll().Where(p => p.BlogId == blogId);

            foreach (var item in blogTags)
                _blogTagsService.Delete(item);
        }

        private void deleteAllBlogYoutubeLink(Guid blogId)
        {
            var youtubeLinkList = _youtubeLinkService.GetAll().Where(p => p.RelatedId == blogId && p.LinkType == LinkType.Blog);

            foreach (var item in youtubeLinkList)
                _youtubeLinkService.Delete(item);
        }

        private void deleteAllBlogRelatedProducts(Guid blogId)
        {
            var blogRelatedProductsList = _blogRelatedProductsService.GetAll().Where(p => p.BlogId == blogId);

            foreach (var item in blogRelatedProductsList)
                _blogRelatedProductsService.Delete(item);
        }
        #endregion
    }
}
