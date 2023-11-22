using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Review;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Communication;
using DGS.Core.Services.Review;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Customer.Review.Comment;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Review;
using DGS.UI.Areas.Customer.ViewModels.Review;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Customer.Controllers.Review
{
    [Area("Customer")]
    [SiteSetting]
    [SetLanguage]
    [Authorization(Type = AuthorizationType.CustomerUser)]
    public class CommentController : BaseController
    {
        private ICommentService _commentService;
        private IProductUserService _productUserService;
        private IUserService _userService;
        private INotificationsService _notificationsService;
        private IViewRenderServices _viewRenderServices;
        private IEmailSender _emailSender;

        private IUnitOfWork _uow;
        public CommentController(
            ICommentService commentService,
            IProductUserService productUserService,
            IUserService userService,
            INotificationsService notificationsService,
            IViewRenderServices viewRenderServices,
            IEmailSender emailSender,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _commentService = commentService;
            _productUserService = productUserService;
            _userService = userService;
            _notificationsService = notificationsService;
            _viewRenderServices = viewRenderServices;
            _emailSender = emailSender;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null)
        {
            var commentList = _commentService.GetAll().Include(a => a.ProductUser.Product).Include(a => a.ProductUser.User).Where(a => a.UserId == CurrentUser.UserId).AsQueryable();
            if (!string.IsNullOrEmpty(filterParameters))
            {
                commentList = commentFilter(filterParameters, commentList);
            }
            var pagesCount = await getPagesCount(commentList);
            commentList = commentList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.Date);
            var result = Mapper.Map<List<CustomerCommentViewModelList>>(commentList);
            var awroGridNuilder = new Agrin2GridBuilder<CustomerCommentViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Comment> commentFilter(string filterParameters, IQueryable<Comment> commentList)
        {
            commentList = commentList.Where(c => c.Description.Contains(filterParameters)
                                                 || c.Status.Equals(filterParameters)
                                                 || c.ProductUser.Product.EnglishTitle.Equals(filterParameters)
                                                 || c.ProductUser.User.Email.ToLower().Contains(filterParameters));
            return commentList;
        }

        private async Task<int> getPagesCount(IQueryable<Comment> commentList)
        {
            var tagsCount = await commentList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Create/Edit
        [HttpPost]
        public IActionResult Create(CustomerCommentViewModel model)
        {
            model.UserId = CurrentUser.UserId;
            if (ModelState.IsValid)
            {
                if (model.CommentTypes == CommentType.Dislike)
                    setCommentEmail(model.ProductUserId);

                var obj = Mapper.Map<Comment>(model);
                obj.Date = DateTime.Now;
                obj.CreatedDate = DateTime.Now;
                obj.Status = CommentStatus.Accepted;
                _commentService.Add(obj);
                loadModelProperty(model);
                sendCommentsNotification(model, false);
                _uow.Save();
                return Json(new { success = true, message = CommentResource.CommentSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _commentService.GetById(id);
            var model = Mapper.Map<CustomerCommentViewModel>(obj);
            loadModelProperty(model);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(CustomerCommentViewModel model)
        {
            if (ModelState.IsValid)
            {
                var obj = _commentService.GetById(model.Id);

                if (model.CommentTypes == CommentType.Dislike && model.CommentTypes != obj.CommentTypes)
                    setCommentEmail(model.ProductUserId);

                Mapper.Map(model, obj);
                obj.Date = DateTime.Now;
                obj.Status = CommentStatus.Accepted;
                model.EnglishTitle = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == model.ProductUserId).FirstOrDefault().Product.EnglishTitle;
                loadModelProperty(model);
                sendCommentsNotification(model, true);
                _uow.Save();
                return Json(new { success = true, message = CommentResource.CommentEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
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
        private void loadModelProperty(CustomerCommentViewModel model)
        {
            model.EnglishTitle = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == model.ProductUserId).FirstOrDefault().Product.EnglishTitle;
            model.SellerEmail = _productUserService.GetAll().Include(a => a.User).Where(a => a.Id == model.ProductUserId).FirstOrDefault().User.Email;
        }

        private void sendCommentsNotification(CustomerCommentViewModel model, bool isEdit)
        {
            Guid reciverId = _productUserService.GetById(model.ProductUserId).UserId;
            NotificationType notificationType = (model.CommentTypes == CommentType.Dislike ? NotificationType.Complaint : NotificationType.Like);
            if (isEdit)
            {
                var commentNotification = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = reciverId,
                    Date = DateTime.UtcNow,
                    Title = String.Format(NotificationMessageResource.EditCommentsNotificationTitle, model.EnglishTitle),
                    Message = model.Description,
                    NotificationType = notificationType,
                    EntityType = EntityType.CommentList,
                    RelatedId = model.Id,
                };
                _notificationsService.SendNotification(commentNotification);
            }
            else
            {
                var commentNotification = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = reciverId,
                    Date = DateTime.UtcNow,
                    Title = String.Format(NotificationMessageResource.SendCommentsNotificationTitle, model.EnglishTitle),
                    Message = model.Description,
                    NotificationType = notificationType,
                    EntityType = EntityType.CommentList,
                    RelatedId = model.Id,
                };
                _notificationsService.SendNotification(commentNotification);
            }
        }

        private void setCommentEmail(Guid productUserId)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == productUserId).FirstOrDefault();
            if (productUser != null)
            {
                var seller = _userService.GetById(productUser.UserId);

                string productTitle = Regex.Replace(productUser.Product.EnglishTitle, @"[^\w\d]", "-");

                var callBackUrl = Url.Action("Index", "Conversation", values: new { Area = "Admin" }, protocol: Request.Scheme);
                var productCallBackUrl = Url.Action("Details", "Products", values: new { Area = "", productCode = productUser.Product.Code, productTitle = productTitle, store = "product" }, protocol: Request.Scheme);


                var model = new ProductNegativeReviewEmailViewModel
                {
                    Email = seller.Email,
                    Name = seller.EnglishName,
                    ProductTitle = productUser.Product.EnglishTitle,
                    PageLink = callBackUrl,
                    ProductPageLink = productCallBackUrl
                };

                sendCommentEmail(model);
            }
        }

        private void sendCommentEmail(ProductNegativeReviewEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("ProductNegativeReviewEmail", model);
            _emailSender.SendEmailAsync(model.Email, "Your Product Got a Negative Review", viewHtml.Result, null);
        }
        #endregion
    }
}