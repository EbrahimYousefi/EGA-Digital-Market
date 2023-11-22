using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Review;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Review;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Review.Comment;
using DGS.UI.Areas.Admin.ViewModels.Review;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Review
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    public class CommentController : BaseController
    {
        private ICommentService _commentService;
        private IProductUserService _productUserService;
        private IUserService _userService;
        private IUnitOfWork _uow;
        public CommentController(
            ICommentService commentService,
            IProductUserService productUserService,
            IUserService userService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _commentService = commentService;
            _productUserService = productUserService;
            _userService = userService;
            _uow = uow;
        }

        #region Admin

        #region Index
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult Index(Guid? productUserId)
        {
            return View(model: productUserId);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public async Task<IActionResult> List(Guid? productUserId, int pageNumber = 1, string filterParameters = null, string textSearch = null)
        {
            var commentList = (productUserId != null && productUserId != Guid.Empty) ? _commentService.GetAll().Include(a => a.User).Include(a => a.ProductUser.Product).Include(a => a.ProductUser.User).Where(a => a.ProductUserId == productUserId).AsQueryable() : _commentService.GetAll().Include(a => a.User).Include(a => a.ProductUser.Product).Include(a => a.ProductUser.User).AsQueryable();
            if (!string.IsNullOrEmpty(textSearch))
            {
                commentList = commentTextFilter(textSearch, commentList);
            }
            if (!string.IsNullOrEmpty(filterParameters))
            {
                commentList = commentFilter(filterParameters, commentList);
            }
            var pagesCount = await getPagesCount(commentList);
            commentList = commentList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<CommentViewModelList>>(commentList);
            var awroGridNuilder = new Agrin2GridBuilder<CommentViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Comment> commentFilter(string filterParameters, IQueryable<Comment> result)
        {
            var filterModel = JsonConvert.DeserializeObject<CommentFilterViewModel>(filterParameters);
            if (filterModel != null)
            {
                if (!string.IsNullOrEmpty(filterModel.EnglishTitle))
                    result = result.Where(c => c.ProductUser.Product.EnglishTitle.ToLower().Contains(filterModel.EnglishTitle.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.SelleEmail))
                    result = result.Where(c => c.ProductUser.User.Email.ToLower().Contains(filterModel.SelleEmail.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.CustomerEmail))
                    result = result.Where(c => c.User.Email.ToLower().Contains(filterModel.CustomerEmail.ToLower()));
                if (filterModel.FromCreateDate != null && filterModel.ToCreateDate == null)
                    result = result.Where(c => c.Date >= filterModel.FromCreateDate);
                if (filterModel.ToCreateDate != null && filterModel.FromCreateDate == null)
                    result = result.Where(c => c.Date <= filterModel.ToCreateDate);
                if (filterModel.ToCreateDate != null && filterModel.FromCreateDate != null)
                    result = result.Where(c => c.Date <= filterModel.ToCreateDate && c.Date >= filterModel.FromCreateDate);
                if (!filterModel.CommentTypes.Equals(null))
                    result = result.Where(a => a.CommentTypes == filterModel.CommentTypes);
            }
            return result;
        }

        private static IQueryable<Comment> commentTextFilter(string textSearch, IQueryable<Comment> result)
        {
            result = result.Where(c => c.Description.ToLower().Contains(textSearch.ToLower())
                                         || c.User.Email.ToLower().Contains(textSearch.ToLower())
                                         || c.ProductUser.Product.EnglishTitle.ToLower().Contains(textSearch.ToLower()));
            return result;
        }

        private async Task<int> getPagesCount(IQueryable<Comment> commentList)
        {
            var tagsCount = await commentList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Detail
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult Detail(Guid id)
        {
            var obj = _commentService.GetById(id);
            var model = Mapper.Map<CommentViewModel>(obj);
            loadModelProperty(model);
            return View(model);
        }
        #endregion

        #region Delete
        [HttpPost]
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult Delete(Guid id)
        {
            var obj = _commentService.GetById(id);
            if (obj != null)
            {
                try
                {
                    _commentService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = CommentResource.CommenteDeletedSuccessfully });
                }
                catch
                {
                    return Json(new { success = false, message = CategoryResource.YouCanNotDeleteThisitem });
                }
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }
        #endregion

        #region Other Function
        private void loadModelProperty(CommentViewModel model)
        {
            model.EnglishTitle = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == model.ProductUserId).FirstOrDefault().Product.EnglishTitle;
            model.CustomerEmail = _userService.GetById(model.UserId).Email;
            model.SelleEmail = _productUserService.GetAll().Include(a => a.User).Where(a => a.Id == model.ProductUserId).FirstOrDefault().User.Email;
        }
        #endregion

        #endregion

        #region Seller

        #region Index
        [Authorization(Type = AuthorizationType.SellerUser)]
        public IActionResult SellerIndex(Guid? productUserId)
        {
            return View(model: productUserId);
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        public async Task<IActionResult> SellerList(Guid? productUserId, int pageNumber = 1, string filterParameters = null)
        {
            var commentList = (productUserId != null && productUserId != Guid.Empty) ? _commentService.GetAll().Include(a => a.User).Include(a => a.ProductUser.Product).Include(a => a.ProductUser.User).Where(a => a.ProductUserId == productUserId).AsQueryable() : _commentService.GetAll().Include(a => a.User).Include(a => a.ProductUser.Product).Include(a => a.ProductUser.User).Where(a => a.ProductUser.UserId == CurrentUser.UserId).AsQueryable();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                commentList = commentTextFilter(filterParameters, commentList);
            }
            var pagesCount = await getPagesCount(commentList);
            commentList = commentList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<SellerCommentViewModelList>>(commentList);
            var awroGridNuilder = new Agrin2GridBuilder<SellerCommentViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }
        #endregion

        #endregion

        #region Filter
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult Filter()
        {
            var model = new CommentFilterViewModel();
            loadCommentType(model);
            return View(model);
        }

        [HttpPost]
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult Filter(CommentFilterViewModel model)
        {
            var result = JsonConvert.SerializeObject(model);
            return Json(new { success = true, result });
        }

        private void loadCommentType(CommentFilterViewModel model)
        {
            model.CommentTypesList = ListHelper.GetEnumItems<CommentType>(withSelecteItems: true);
        }
        #endregion
    }
}
