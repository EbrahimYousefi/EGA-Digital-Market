using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Agrin2.Data;
using AutoMapper;
using DGS.Core.DomainModels.Chat;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Balance;
using DGS.Core.Services.Chat;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Review;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Chat.Conversation;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Chat;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Customer.ViewModels.Review;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SignalR.Signals.Chat;
using DGS.UI.Helper.SignalR.Signals.ConversationRoom;
using DGS.UI.Helper.TranslateHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Chat;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Chat
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    public class ConversationController : BaseController
    {
        private IConversationService _conversationService;
        private IConversationDetailService _conversationDetailService;
        private IUserService _userService;
        private IOrderItemService _orderItemService;
        private IOrderService _orderService;
        private IPaymentService _paymentService;
        private IOrderItemRefundService _orderItemRefundService;
        private IProductUserService _productUserService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private IProductService _productService;
        private IProductKeyService _productKeyService;
        private IProductUserBlackListService _productUserBlackListService;
        private ICommentService _commentService;
        private IPriceDiscountService _priceDiscountService;
        private INotificationsService _notificationsService;
        private IWalletUserAccountService _walletUserAccountService;
        private IDocumentService _documentService;
        private IConversationRoomHub _conversationRoomHub;
        private IViewRenderServices _viewRenderServices;
        private IEmailSender _emailSender;
        private IEntityHelper _entityHelper;
        private ICouponService _couponService;
        private ICouponItemService _couponItemService;
        private IProfitRangeService _profitRangeService;
        private IProfitRangeHistoryService _profitRangeHistoryService;
        private ICouponOrderItemService _couponOrderItemService;
        private IGoogleTranslate _googleTranslate;
        private IChatHub _chatHub;
        private IUnitOfWork _uow;
        public ConversationController(
            IConversationService conversationService,
            IConversationDetailService conversationDetailService,
            IUserService userService,
            IOrderItemService orderItemService,
            IOrderItemRefundService orderItemRefundService,
            IOrderService orderService,
            IPaymentService paymentService,
            IProductUserService productUserService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IProductService productService,
            IProductKeyService productKeyService,
            IWalletUserAccountService walletUserAccountService,
            IProfitRangeService profitRangeService,
            IProfitRangeHistoryService profitRangeHistoryService,
            IProductUserBlackListService productUserBlackListService,
            ICommentService commentService,
            IPriceDiscountService priceDiscountService,
            INotificationsService notificationsService,
            IDocumentService documentService,
            IConversationRoomHub conversationRoomHub,
            IViewRenderServices viewRenderServices,
            IEmailSender emailSender,
            IEntityHelper entityHelper,
            ICouponItemService couponItemService,
            ICouponOrderItemService couponOrderItemService,
            ICouponService couponService,
            IGoogleTranslate googleTranslate,
            IHttpContextAccessor httpContextAccessor,
            IChatHub chatHub,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _conversationService = conversationService;
            _conversationDetailService = conversationDetailService;
            _userService = userService;
            _orderItemService = orderItemService;
            _orderService = orderService;
            _paymentService = paymentService;
            _orderItemRefundService = orderItemRefundService;
            _productUserService = productUserService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _productService = productService;
            _productKeyService = productKeyService;
            _profitRangeService = profitRangeService;
            _profitRangeHistoryService = profitRangeHistoryService;
            _productUserBlackListService = productUserBlackListService;
            _commentService = commentService;
            _priceDiscountService = priceDiscountService;
            _notificationsService = notificationsService;
            _walletUserAccountService = walletUserAccountService;
            _documentService = documentService;
            _conversationRoomHub = conversationRoomHub;
            _viewRenderServices = viewRenderServices;
            _emailSender = emailSender;
            _entityHelper = entityHelper;
            _couponService = couponService;
            _couponItemService = couponItemService;
            _couponOrderItemService = couponOrderItemService;
            _googleTranslate = googleTranslate;
            _chatHub = chatHub;
            _uow = uow;
        }

        #region Admin
        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public async Task<IActionResult> ChatList(int? orderItemNo, Guid? roomId)
        {
            var model = new AdminRoomViewModel();
            if (orderItemNo != null && orderItemNo != 0)
            {
                model.OrderItemNo = (int)orderItemNo;
            }
            else if (roomId != Guid.Empty && roomId != null)
            {
                var newConversation = _conversationService.GetById((Guid)roomId);
                if (newConversation != null)
                {
                    model.Id = newConversation.Id;
                    model.Title = newConversation.Title;
                    model.IsAdministration = true;
                }
            }

            await adminCreateSellersChat();

            return View(model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult AdminChatList(int? orderItemNo)
        {
            var user = _userService.GetAll().AsEnumerable();
            var conversation = _conversationService.GetAll().Include(a => a.OrderItem).Include(a => a.ConversationDetails).Where(a => a.ConversationType == ConversationType.Buyers).AsEnumerable();

            if (orderItemNo != null && orderItemNo != 0)
                conversation = conversation.Where(a => a.OrderItem.OrderItemNo == orderItemNo).AsEnumerable();

            var userConversation = conversation.Join(user, a => a.CreatorId, b => b.Id, (first, second) => new
            {
                first.Id,
                first.OrderItemId,
                first.ProductUserId,
                Buyer = second.Email,
                MessageTotal = first.ConversationDetails.Count(),
                Date = first.CreatedDate,
            }).AsEnumerable();

            var productUser = _productUserService.GetAll().Include(a => a.Product).Include(a => a.User).AsEnumerable();

            var buyerConversationList = userConversation.Join(productUser, a => a.ProductUserId, a => a.Id, (first, second) => new
            {
                first.Id,
                first.OrderItemId,
                first.Buyer,
                first.MessageTotal,
                first.Date,
                ProductContent = second.Product.EnglishTitle,
                Seller = second.User.Email
            }).AsEnumerable();


            var model = Mapper.Map<List<BuyersChatListViewModel>>(buyerConversationList.OrderByDescending(a => a.Date));

            return View(model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult AdminAdministrationChatList(string email)
        {
            var user = _userService.GetAll().Where(a => a.UserType == UserType.Seller).AsEnumerable();

            var conversation = _conversationService.GetAll().Include(a => a.ConversationDetails).Where(a => a.ConversationType == ConversationType.Administration).AsEnumerable();

            var userConversation = conversation.Join(user, a => a.CreatorId, b => b.Id, (first, second) => new
            {
                first.Id,
                Buyer = first.Title,
                Seller = second.Email,
                MessageTotal = first.ConversationDetails.Count(),
                MessageNew = first.ConversationDetails.Where(a => a.UserId != CurrentUser.UserId && a.IsRead == false).Count(),
                Date = first.CreatedDate,
            }).AsEnumerable();

            var model = Mapper.Map<List<BuyersChatListViewModel>>(userConversation.OrderByDescending(a => a.Seller));

            if (!string.IsNullOrEmpty(email) && email != "undefined")
                model = model.Where(a => a.Seller.ToLower().Contains(email.ToLower())).ToList();

            return View(model);
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult AdminMessageDetails(Guid id)
        {
            var conversation = _conversationService.GetAll().Where(a => a.OrderItemId == id).FirstOrDefault();
            if (conversation != null)
            {
                var model = new BuyersChatListViewModel();

                model.Id = conversation.Id;
                model.Title = conversation.Title;
                model.ProductUserId = (Guid)conversation.ProductUserId;
                model.OrderItemId = id;
                model.Code = conversation.Code;

                var user = _userService.GetById(conversation.CreatorId);
                model.CustomerId = user.Id;
                model.Buyer = user.Email;
                model.CurrentUserId = user.Id;

                checkOrderItemRefunded(id, model);

                var conversationDetail = _conversationDetailService.GetAll().Include(a => a.User).Where(a => a.ConversationId == conversation.Id).OrderBy(a => a.Date).ToList();
                model.MessageDetailsList = Mapper.Map<List<MessageDetailsViewModel>>(conversationDetail);

                getMessageFile(model);

                return View(model);
            }

            return View();
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        [HttpPost]
        public IActionResult AdminAdministrationAddMessage(SellerAddMessageViewModel model)
        {
            var existConversation = _conversationService.GetById(model.OrderItemId);
            var user = _userService.GetById(CurrentUser.UserId);
            if (existConversation != null)
            {
                if (!string.IsNullOrEmpty(model.Description))
                {
                    var message = addMessageConversationDetail(model.Description, existConversation.Id, existConversation.Code);
                    _chatHub.AdministrationNewMessage(existConversation.CreatorId.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, message);
                    sendSellerAdministrationAddMessageNotification(model.Description, user.UserName, existConversation.Id, existConversation.CreatorId, true);

                    _chatHub.SellerAdministrationNewMessage(CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, message);
                }

                if (model.Attachment != null && model.Attachment.Base64Content != null)
                {
                    var file = addFileConversationDetail(model.Attachment, existConversation.Id, existConversation.Code);
                    _chatHub.AdministrationNewMessage(existConversation.CreatorId.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, file);
                    sendSellerAdministrationAddMessageNotification(BaseResource.YouHaveReceivedNewFile, user.UserName, existConversation.Id, existConversation.CreatorId, true);

                    _chatHub.SellerAdministrationNewMessage(CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, file);
                }

                _uow.Save();
                return Json(new { success = true });
            }
            else
                return Json(new { success = false });
        }

        public IActionResult AdminAdministratorMessageDetails(Guid id)
        {
            var model = new BuyersChatListViewModel();

            var conversation = _conversationService.GetById(id);
            if (conversation != null)
            {
                model.Id = conversation.Id;
                model.Title = conversation.Title;
                model.CurrentUserId = CurrentUser.UserId;
                model.Code = conversation.Code;

                var conversationDetail = _conversationDetailService.GetAll().Include(a => a.User).Where(a => a.ConversationId == conversation.Id).OrderBy(a => a.Date).ToList();
                model.MessageDetailsList = Mapper.Map<List<MessageDetailsViewModel>>(conversationDetail);

                getMessageFile(model);

                conversationDetail = conversationDetail.Where(a => a.UserId != CurrentUser.UserId && a.IsRead == false).Select(c => { c.ReadDate = DateTime.Now; return c; }).ToList();
                conversationDetail = conversationDetail.Where(a => a.UserId != CurrentUser.UserId && a.IsRead == false).Select(c => { c.IsRead = true; return c; }).ToList();

                _uow.Save();
                return View(model);
            }

            return View();
        }

        [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
        public IActionResult AllPurchases(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
                return View(model: id);
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }
        #endregion

        #region Seller
        [Authorization(Type = AuthorizationType.SellerUser)]
        public async Task<IActionResult> Index(Guid roomId)
        {
            var model = new RoomViewModel();

            var conversation = _conversationService.GetAll().Where(a => a.OrderItemId == roomId).FirstOrDefault();
            if (conversation != null)
            {
                model.Id = conversation.Id;
                model.OrderItemId = (Guid)conversation.OrderItemId;
            }
            else
            {
                var newConversation = _conversationService.GetById(roomId);
                if (newConversation != null)
                {
                    model.Id = newConversation.Id;
                    model.OrderItemId = (Guid)newConversation.Id;
                    model.Title = newConversation.Title;
                    model.IsAdministration = true;
                }
            }

            var user = _userService.GetById(CurrentUser.UserId);

            await checkAdministrationChat(user);

            return View(model);
        }

        public IActionResult BuyersChatList()
        {
            var user = _userService.GetAll().AsEnumerable();
            var conversation = _conversationService.GetAll().Include(a => a.ConversationDetails).AsEnumerable();

            var userConversation = conversation.Join(user, a => a.CreatorId, b => b.Id, (first, second) => new
            {
                first.Id,
                first.OrderItemId,
                first.ProductUserId,
                Buyer = second.Email,
                MessageTotal = first.ConversationDetails.Count(),
                MessageNew = first.ConversationDetails.Where(a => a.UserId != CurrentUser.UserId && a.IsRead == false).Count(),
                Date = first.CreatedDate,
            }).AsEnumerable();

            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.UserId == CurrentUser.UserId).AsEnumerable();

            var buyerConversationList = userConversation.Join(productUser, a => a.ProductUserId, a => a.Id, (first, second) => new
            {
                first.Id,
                first.OrderItemId,
                first.Buyer,
                first.MessageTotal,
                first.MessageNew,
                first.Date,
                ProductContent = second.Product.EnglishTitle,
            }).AsEnumerable();

            var model = Mapper.Map<List<BuyersChatListViewModel>>(buyerConversationList.OrderByDescending(a => a.Date));

            return View(model);
        }

        public IActionResult SellerAdministrationChatList()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var conversation = _conversationService.GetAll().Include(a => a.ConversationDetails).Where(a => a.CreatorId == user.Id && a.ConversationType == ConversationType.Administration).Select(a => new
            {
                a.Id,
                Buyer = a.Title,
                MessageTotal = a.ConversationDetails.Count(),
                MessageNew = a.ConversationDetails.Where(a => a.UserId != user.Id && a.IsRead == false).Count(),
                Date = a.CreatedDate
            }).AsEnumerable();

            var model = Mapper.Map<List<BuyersChatListViewModel>>(conversation.OrderByDescending(a => a.Date));

            return View(model);
        }

        public IActionResult BuyerMessageDetails(Guid id)
        {
            var model = new BuyersChatListViewModel();

            var conversation = _conversationService.GetAll().Where(a => a.OrderItemId == id).FirstOrDefault();
            if (conversation != null)
            {
                model.Id = conversation.Id;
                model.Title = conversation.Title;
                model.ProductUserId = (Guid)conversation.ProductUserId;
                model.CurrentUserId = CurrentUser.UserId;
                model.OrderItemId = id;
                model.Code = conversation.Code;

                var user = _userService.GetById(conversation.CreatorId);
                model.CustomerId = user.Id;
                model.Buyer = user.Email;

                sellerCheckRefund(id, model);
                checkOrderItemRefunded(id, model);
                var conversationDetail = _conversationDetailService.GetAll().Include(a => a.User).Where(a => a.ConversationId == conversation.Id).OrderBy(a => a.Date).ToList();
                model.MessageDetailsList = Mapper.Map<List<MessageDetailsViewModel>>(conversationDetail);

                getMessageFile(model);

                conversationDetail = conversationDetail.Where(a => a.UserId != CurrentUser.UserId && a.IsRead == false).Select(c => { c.ReadDate = DateTime.Now; return c; }).ToList();
                conversationDetail = conversationDetail.Where(a => a.UserId != CurrentUser.UserId && a.IsRead == false).Select(c => { c.IsRead = true; return c; }).ToList();

                _uow.Save();
                return View(model);
            }

            return View();
        }

        public IActionResult SellerAdministratorMessageDetails(Guid id)
        {
            var model = new BuyersChatListViewModel();

            var conversation = _conversationService.GetById(id);
            if (conversation != null)
            {
                model.Id = conversation.Id;
                model.Title = conversation.Title;
                model.CurrentUserId = CurrentUser.UserId;
                model.Code = conversation.Code;

                var conversationDetail = _conversationDetailService.GetAll().Include(a => a.User).Where(a => a.ConversationId == conversation.Id).OrderBy(a => a.Date).ToList();
                model.MessageDetailsList = Mapper.Map<List<MessageDetailsViewModel>>(conversationDetail);

                getMessageFile(model);

                conversationDetail = conversationDetail.Where(a => a.UserId != CurrentUser.UserId && a.IsRead == false).Select(c => { c.ReadDate = DateTime.Now; return c; }).ToList();
                conversationDetail = conversationDetail.Where(a => a.UserId != CurrentUser.UserId && a.IsRead == false).Select(c => { c.IsRead = true; return c; }).ToList();

                _uow.Save();
                return View(model);
            }

            return View();
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        [HttpPost]
        public IActionResult SellerAddMessage(SellerAddMessageViewModel model)
        {
            var existConversation = _conversationService.GetAll().Where(a => a.OrderItemId == model.OrderItemId).FirstOrDefault();
            var orderItem = _orderItemService.GetById(model.OrderItemId);
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == orderItem.ProductUserId).FirstOrDefault();
            var user = _userService.GetById(CurrentUser.UserId);
            if (existConversation != null)
            {

                if (!string.IsNullOrEmpty(model.Description))
                {
                    var message = addMessageConversationDetail(model.Description, existConversation.Id, existConversation.Code);
                    _chatHub.NewMessage(existConversation.CreatorId.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, message);
                    sendNewMessageNotification(model.Description, existConversation, user.Email);
                }

                if (model.Attachment != null && model.Attachment.Base64Content != null)
                {
                    var file = addFileConversationDetail(model.Attachment, existConversation.Id, existConversation.Code);
                    _chatHub.NewMessage(existConversation.CreatorId.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, file);
                    sendNewMessageNotification(BaseResource.YouHaveReceivedNewFile, existConversation, user.Email);
                }

                _conversationRoomHub.CreateConversationRoom(existConversation.Id, existConversation.CreatorId, CurrentUser.UserId, model.OrderItemId, user.Email, productUser.Product.EnglishTitle, existConversation.Title, existConversation.CreatedDate, false, true);
                _uow.Save();
                return Json(new { success = true });
            }
            else
                return Json(new { success = false });
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        [HttpPost]
        public IActionResult SellerAdministrationAddMessage(SellerAddMessageViewModel model)
        {
            var existConversation = _conversationService.GetById(model.OrderItemId);
            var user = _userService.GetById(CurrentUser.UserId);
            if (existConversation != null)
            {
                var adminUserList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
                var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Chat List");

                if (!string.IsNullOrEmpty(model.Description))
                {
                    var message = addMessageConversationDetail(model.Description, existConversation.Id, existConversation.Code);

                    foreach (var item in adminUserList)
                    {
                        _chatHub.AdministrationNewMessage(item.Id.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, message);
                        sendSellerAdministrationAddMessageNotification(model.Description, user.Email, existConversation.Id, item.Id, false);
                    }

                    if (subAdminUser != null)
                    {
                        if (subAdminUser.Count() > 0)
                        {
                            foreach (var subAdminUserItem in subAdminUser)
                            {
                                _chatHub.AdministrationNewMessage(subAdminUserItem.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, message);
                                sendSellerAdministrationAddMessageNotification(model.Description, user.Email, existConversation.Id, subAdminUserItem, false);
                            }
                        }
                    }

                    _chatHub.SellerAdministrationNewMessage(CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, message);
                }

                if (model.Attachment != null && model.Attachment.Base64Content != null)
                {
                    var file = addFileConversationDetail(model.Attachment, existConversation.Id, existConversation.Code);
                    foreach (var item in adminUserList)
                    {
                        _chatHub.AdministrationNewMessage(item.Id.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, file);
                        sendSellerAdministrationAddMessageNotification(BaseResource.YouHaveReceivedNewFile, user.Email, existConversation.Id, item.Id, false);
                    }

                    if (subAdminUser != null)
                    {
                        if (subAdminUser.Count() > 0)
                        {
                            foreach (var subAdminUserItem in subAdminUser)
                            {
                                _chatHub.AdministrationNewMessage(subAdminUserItem.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, file);
                                sendSellerAdministrationAddMessageNotification(BaseResource.YouHaveReceivedNewFile, user.Email, existConversation.Id, subAdminUserItem, false);
                            }
                        }
                    }

                    _chatHub.SellerAdministrationNewMessage(CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, file);
                }

                _uow.Save();
                return Json(new { success = true });
            }
            else
                return Json(new { success = false });
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        public IActionResult OrderFeedback(Guid id)
        {
            var comment = _commentService.GetAll().Where(a => a.OrderItemId == id).FirstOrDefault();
            if (comment != null)
            {
                var model = Mapper.Map<CustomerCommentViewModel>(comment);

                return View(model);
            }

            return View();
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        [HttpPost]
        public async Task<IActionResult> AddUserToBlackList(Guid userId, Guid productUserId)
        {
            var user = _userService.GetById(userId);
            var productUser = _productUserService.GetById(productUserId);

            if (user != null && productUser != null)
            {
                var obj = await _productUserBlackListService.GetAll().Where(a => a.SellerId == productUser.UserId && a.UserId == user.Id).FirstOrDefaultAsync();
                if (obj == null)
                {
                    var productUserBlackList = new ProductUserBlackList
                    {
                        Id = Guid.NewGuid(),
                        CreatedDate = DateTime.Now,
                        SellerId = productUser.UserId,
                        UserId = user.Id,
                    };

                    _productUserBlackListService.Add(productUserBlackList);
                    _uow.Save();

                    return Json(new { success = true, message = BaseResource.AddUserToBlackList });
                }
                else
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        [Authorization(Type = AuthorizationType.SellerUser)]
        [HttpPost]
        public async Task<IActionResult> RemoveUserFromBlackList(Guid userId, Guid productUserId)
        {
            var user = _userService.GetById(userId);
            var productUser = _productUserService.GetById(productUserId);

            if (user != null && productUser != null)
            {
                var obj = await _productUserBlackListService.GetAll().Where(a => a.SellerId == productUser.UserId && a.UserId == user.Id).FirstOrDefaultAsync();
                if (obj != null)
                {
                    _productUserBlackListService.Delete(obj);
                    _uow.Save();
                    return Json(new { success = true, message = BaseResource.RemoveUserToBlackList });
                }
                else
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }
        #endregion

        #region Email
        public async Task<IActionResult> SendMessageEmail(string message, Guid orderItemId)
        {
            var existConversation = _conversationService.GetAll().Where(a => a.OrderItemId == orderItemId).FirstOrDefault();
            var orderItem = _orderItemService.GetById(orderItemId);
            var productUser = await _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == orderItem.ProductUserId).FirstOrDefaultAsync();
            var customer = _userService.GetById(existConversation.CreatorId);
            setMessageEmail(customer.EnglishName, customer.Email, productUser.Product.EnglishTitle, message);
            return Json(new { success = true });
        }

        private void setMessageEmail(string name, string email, string productTitle, string message)
        {
            var callBackUrl = Url.Action("Index", "Conversation", values: new { Area = "Customer" }, protocol: Request.Scheme);

            var model = new MessageEmailViewModel
            {
                Email = email,
                Name = name,
                ProductTitle = productTitle,
                Message = message,
                PageLink = callBackUrl
            };

            sendMessageEmail(model);
        }

        private void sendMessageEmail(MessageEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("MessageFromSellerEmail", model);
            _emailSender.SendEmailAsync(model.Email, "Seller Message", viewHtml.Result, null);
        }
        #endregion

        #region Other Function
        [HttpPost]
        public async Task<IActionResult> Translate(string message, string targetLanguage)
        {
            var text = await _googleTranslate.Translate(message, targetLanguage);

            return Json(new { success = true, text });
        }

        public IActionResult OrderItemDetail(Guid id)
        {
            var orderItem = _orderItemService.GetById(id);
            if (orderItem != null)
            {
                var user = _userService.GetById(CurrentUser.UserId);
                var model = Mapper.Map<ChatOrderItemDetailViewModel>(orderItem);
                model.UserType = user.UserType;
                loadProduct(orderItem, model);
                loadPrice(orderItem, model);
                return View(model);
            }
            else
                return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReadMessage(Guid id)
        {
            var conversation = await _conversationService.GetAll().Where(a => a.OrderItemId == id).FirstOrDefaultAsync();
            if (conversation != null)
            {
                await updateMessage(id, conversation);
                _uow.Save();
                return Json(new { success = true });
            }
            else
            {
                var newConversation = _conversationService.GetById(id);
                if (newConversation != null)
                {
                    await updateMessage(id, newConversation);
                    _uow.Save();
                    return Json(new { success = true });
                }
            }

            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> SellerAdministrationUpdateReadMessage(Guid id)
        {
            var conversation = _conversationService.GetById(id);
            if (conversation != null)
            {
                await sellerAdministrationUpdateMessage(id, conversation);
                _uow.Save();
                return Json(new { success = true });
            }


            return Json(new { success = false });
        }

        private async Task updateMessage(Guid id, Conversation conversation)
        {
            var conversationDetail = _conversationDetailService.GetAll().Where(a => a.ConversationId == conversation.Id && a.IsRead == false && a.UserId != CurrentUser.UserId).ToList();
            conversationDetail = conversationDetail.Select(c => { c.ReadDate = DateTime.Now; return c; }).ToList();
            conversationDetail = conversationDetail.Select(c => { c.IsRead = true; return c; }).ToList();

            await _chatHub.ReadMessage(conversation.CreatorId.ToString(), id, DateTime.Now);
        }

        private async Task sellerAdministrationUpdateMessage(Guid id, Conversation conversation)
        {
            var conversationDetail = _conversationDetailService.GetAll().Where(a => a.ConversationId == conversation.Id && a.IsRead == false && a.UserId != CurrentUser.UserId).ToList();
            conversationDetail = conversationDetail.Select(c => { c.ReadDate = DateTime.Now; return c; }).ToList();
            conversationDetail = conversationDetail.Select(c => { c.IsRead = true; return c; }).ToList();

            var adminUserList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Chat List");

            foreach (var adminItem in adminUserList)
            {
                await _chatHub.ReadMessage(adminItem.Id.ToString(), id, DateTime.Now);
            }

            if (subAdminUser != null)
            {
                if (subAdminUser.Count() > 0)
                {
                    foreach (var sumAdminItem in subAdminUser)
                    {
                        await _chatHub.ReadMessage(sumAdminItem.ToString(), id, DateTime.Now);
                    }
                }
            }

        }

        private MessageDetailsViewModel addMessageConversationDetail(string description, Guid conversationId, int code)
        {
            var newConversationDetail = new ConversationDetail
            {
                Id = Guid.NewGuid(),
                ConversationId = conversationId,
                CreatedDate = DateTime.Now,
                Date = DateTime.Now,
                Description = description,
                UserId = CurrentUser.UserId,
                Code = code,
                MessageType = MessageType.Text
            };

            _conversationDetailService.Add(newConversationDetail);

            var model = Mapper.Map<MessageDetailsViewModel>(newConversationDetail);
            return model;
        }

        private MessageDetailsViewModel addFileConversationDetail(FileUploadViewModel attachment, Guid conversationId, int code)
        {
            var newConversationDetail = new ConversationDetail
            {
                Id = Guid.NewGuid(),
                ConversationId = conversationId,
                CreatedDate = DateTime.Now,
                Date = DateTime.Now,
                UserId = CurrentUser.UserId,
                Code = code,
                MessageType = MessageType.File
            };

            _conversationDetailService.Add(newConversationDetail);

            _entityHelper.UploadDefaultDocument(attachment, newConversationDetail.Id, newConversationDetail.Code, "ConversationDetail", DocumentType.ChatFile);

            var model = Mapper.Map<MessageDetailsViewModel>(newConversationDetail);

            model.Attachment = new DocumentViewModel
            {
                DocumentType = DocumentType.ChatFile,
                EntityName = "ConversationDetail",
                FileName = attachment.FileName,
                RelatedId = newConversationDetail.Id,
            };

            return model;
        }

        private void sendNewMessageNotification(string description, Conversation conversation, string email)
        {
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = conversation.CreatorId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.Newmessage, email),
                Message = description,
                NotificationType = NotificationType.Typical,
                EntityType = EntityType.CustomerChatList,
                RelatedId = (Guid)conversation.OrderItemId,
            };

            _notificationsService.SendNotification(model);
        }

        private void sendSellerAdministrationAddMessageNotification(string description, string email, Guid conversationId, Guid reciverId, bool isSeller)
        {
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = reciverId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.Newmessage, email),
                Message = description,
                NotificationType = NotificationType.Typical,
                EntityType = isSeller ? EntityType.SellerChatList : EntityType.AdminChatList,
                RelatedId = conversationId,
            };

            _notificationsService.SendNotification(model);
        }

        private void sellerCheckRefund(Guid orderItemId, BuyersChatListViewModel model)
        {
            var orderItem = _orderItemService.GetById(orderItemId);
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == orderItem.ProductUserId).FirstOrDefault();

            if (orderItem != null && productUser != null)
            {
                if (orderItem.OrderWithdrawalStatus != OrderWithdrawalStatus.NoWithdrawal || productUser.Product.WithdrawalTime <= (DateTime.Now - orderItem.CreatedDate).TotalDays)
                    model.IsCannotRefund = true;

            }
        }

        private void checkOrderItemRefunded(Guid orderItemId, BuyersChatListViewModel model)
        {
            var orderItemRefund = _orderItemRefundService.GetAll().Where(a => a.OrderItemId == orderItemId).FirstOrDefault();
            if (orderItemRefund != null)
            {
                model.IsRefund = true;
                model.RefundStatus = orderItemRefund.RefundStatus;
            }
        }

        private void getMessageFile(BuyersChatListViewModel model)
        {
            foreach (var item in model.MessageDetailsList.Where(a => a.MessageType == MessageType.File))
                getDocuments(item);
        }

        private void getDocuments(MessageDetailsViewModel model)
        {
            var document = _documentService.GetAll().Where(a => a.RelatedId == model.Id && a.DocumentType == DocumentType.ChatFile).FirstOrDefault();
            if (document != null)
                model.Attachment = Mapper.Map<DocumentViewModel>(document);
        }

        private void loadProduct(OrderItem orderItem, ChatOrderItemDetailViewModel model)
        {
            var productUser = _productUserService.GetById(orderItem.ProductUserId);
            var order = _orderService.GetById(orderItem.OrderId);
            var payment = _paymentService.GetAll().Where(a => a.OrderId == order.Id).FirstOrDefault();
            var user = _userService.GetById(order.UserId);
            var product = _productService.GetById(productUser.ProductId);

            model.ProductUserCode = productUser.Code;
            model.ProductUserId = productUser.Id;
            model.ProductUserType = (ProductUserType)productUser.ProductUserType;
            model.HasParameters = (productUser.HasParameters && !string.IsNullOrEmpty(productUser.ParametersValue)) ? true : false;
            model.SellerId = productUser.UserId;
            model.ProductType = product.ProductType;
            model.Email = user.Email;
            model.CustomerId = user.Id;
            model.IsVerified = user.IsVerified;

            model.PaymentStatus = orderItem.OrderStatus;
            model.PaymentType = payment.PaymentType;
            model.Currency = payment.Currency;
            model.Ip = payment.Ip;
            model.DateOfInvoice = payment.CreatedDate;

            if (payment.ConfirmDate != null)
                model.DateOfPurchase = (DateTime)payment.ConfirmDate;

            if (model.ProductType == ProductType.Digital && productUser.ProductUserType != ProductUserType.VariablePriceProduct)
            {
                if (orderItem.ProductKeyId != null && orderItem.ProductKeyId != Guid.Empty)
                {
                    var productKey = _productKeyService.GetById((Guid)orderItem.ProductKeyId);
                    if (productKey != null)
                    {
                        model.ProductKey = productKey.Key;
                        model.ProductKeyType = (ProductKeyType)productKey.ProductKeyType;
                        model.ProductKey = productKey.ProductKeyType == ProductKeyType.TextKey ? Decrypt(model.ProductKey, true) : "<a onclick = downloadFile(\"" + productUser.Code + "\",\"" + "ProductUser" + "\",\"" + Decrypt(model.ProductKey, true) + "\") style = 'cursor: pointer'><i style = 'color: #1BC5BD;' class='fa fa-arrow-alt-circle-down mr-5'></i>'" + BaseResource.DownloadLink + "'</a>";
                        model.ProductKey = model.ProductKey.Replace(Resource.Resource.Admin.BaseResource.WarningKeyMessage + "\n", string.Empty);
                    }
                }
                else if (productUser.ProductUserType == ProductUserType.PreOrderProduct)
                {
                    model.ProductKeyType = ProductKeyType.TextKey;

                    model.ProductKey = BaseResource.PreOrderProductMessage3;
                }
                else
                {
                    model.ProductKeyType = ProductKeyType.TextKey;

                    model.ProductKey = null;
                }
            }
            else if (model.ProductType == ProductType.Digital && productUser.ProductUserType == ProductUserType.VariablePriceProduct)
            {
                model.ProductKey = orderItem.VariablePriceProductContent;
                model.ProductKeyType = ProductKeyType.TextKey;
            }
            else if (model.ProductType == ProductType.Physical)
                model.DeliveryTime = productUser.DeliveryTime;
            else if (model.ProductType == ProductType.Downloadable)
            {
                var documentList = _documentService.GetAll().Where(a => a.RelatedId == productUser.Id && a.DocumentType == DocumentType.ProductUserFiles).AsEnumerable();
                if (documentList.Any())
                    model.FileContentList = Mapper.Map<List<DocumentViewModel>>(documentList);
            }

            setSingleWithdrawalOrderModel(model, orderItem);
            checkUserProductUserBlackList(model);
            loadWalletBalance(model);
            if (model.SiteProfit <= 0)
                model.SiteProfit = 0;
        }

        private void loadPrice(OrderItem orderItem, ChatOrderItemDetailViewModel model)
        {
            var productUserPriceHistory = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);
            float price = productUserPriceHistory.Price;
            float finalPrice = 0;
            float cashDeliveryAmount = 0;

            if (model.Currency != productUserPriceHistory.Currency)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(productUserPriceHistory.Currency, model.Currency);
                if (currencyExchange != null)
                    price = price * currencyExchange.Rate;
            }

            if (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty)
            {
                var priceDiscount = _priceDiscountService.GetById((Guid)orderItem.PriceDiscountId);
                if (priceDiscount != null)
                    price = price - (price * priceDiscount.Rate) / 100;

            }

            finalPrice = price * orderItem.Quantity;
            finalPrice = finalPrice + setAdditionalPriceCurrency(model.Currency, orderItem, orderItem.AdditionalPrice);

            var couponOrderItem = _couponOrderItemService.GetAll().Where(a => a.OrderItemId == orderItem.Id);
            if (couponOrderItem.Any())
            {
                foreach (var couponOrder in couponOrderItem)
                {
                    var couponId = _couponItemService.GetById(couponOrder.CouponItemsId).CouponId;
                    var coupon = _couponService.GetById(couponId);
                    if (coupon.IsPercentage)
                    {
                        if (coupon.CouponType == CouponType.InPersonPayment)
                            cashDeliveryAmount += (finalPrice * coupon.Rate) / 100;
                        finalPrice = finalPrice - (price * coupon.Rate * couponOrder.Quantity) / 100;
                    }
                    else
                    {
                        if (model.Currency != coupon.Currency)
                        {
                            var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, model.Currency);
                            if (currencyExchange != null)
                            {
                                float newRate = coupon.Rate * currencyExchange.Rate;
                                finalPrice = finalPrice - (newRate * couponOrder.Quantity);
                                if (coupon.CouponType == CouponType.InPersonPayment)
                                    cashDeliveryAmount += newRate * couponOrder.Quantity;
                            }
                            else
                            {
                                finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);
                                if (coupon.CouponType == CouponType.InPersonPayment)
                                    cashDeliveryAmount += coupon.Rate * couponOrder.Quantity;
                            }

                        }
                        else
                        {
                            finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);
                            if (coupon.CouponType == CouponType.InPersonPayment)
                                cashDeliveryAmount += coupon.Rate * couponOrder.Quantity;
                        }
                    }
                }
            }

            model.TotalPayed = _entityHelper.ConvertFloatValueToTwoDigit(finalPrice);
            model.RemainingPrice = _entityHelper.ConvertFloatValueToTwoDigit(cashDeliveryAmount);
        }

        private void checkUserProductUserBlackList(ChatOrderItemDetailViewModel model)
        {
            var userBlackList = _productUserBlackListService.GetAll().Where(a => a.SellerId == model.SellerId && a.UserId == model.CustomerId).FirstOrDefault();
            if (userBlackList != null)
                model.IsBlock = true;
        }

        private void setSingleWithdrawalOrderModel(ChatOrderItemDetailViewModel model, OrderItem orderItem)
        {
            float totalSales = 0;
            float sellerProfit = 0;

            calculateSingleOrderProfit(model, ref totalSales, ref sellerProfit, orderItem);

            totalSales = _entityHelper.ConvertFloatValueToTwoDigit(totalSales);
            sellerProfit = _entityHelper.ConvertFloatValueToTwoDigit(sellerProfit);

            model.SiteProfit = _entityHelper.ConvertFloatValueToTwoDigit(totalSales - sellerProfit);
        }

        private void calculateSingleOrderProfit(ChatOrderItemDetailViewModel model, ref float totalSales, ref float sellerProfit, OrderItem orderItem)
        {
            var productUserPrice = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);
            var profitRangeHistory = _profitRangeHistoryService.GetAll().Include(a => a.ProfitRange).Where(a => a.Id == orderItem.ProfitRangeHistoryId).FirstOrDefault();

            var currentProductUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == productUserPrice.ProductUserId).FirstOrDefault();
            float price = productUserPrice.Price;
            float orginalPrice = price;
            price = setPriceCurrency(model.Currency, orderItem, productUserPrice, price);
            price = price * orderItem.Quantity;
            price = price + setAdditionalPriceCurrency(model.Currency, orderItem, orderItem.AdditionalPrice);
            price = setPriceDiscount(orderItem, price);
            float sellerPrice = price;
            price = setTotalPriceCouponItem(orderItem, price, orginalPrice, model.Currency);
            totalSales += price;
            sellerPrice = setSellrPriceCouponItem(orderItem, sellerPrice, orginalPrice, model.SellerId, model.Currency);

            if ((sellerPrice < (orginalPrice * orderItem.Quantity)) || (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty) || (orderItem.AdditionalPrice != 0))
                sellerPrice = checkProductProfitRange(sellerPrice, model.Currency, profitRangeHistory, true);
            else
                sellerPrice = checkProductProfitRange(sellerPrice, model.Currency, profitRangeHistory, false);

            sellerProfit += sellerPrice;
        }

        private float setSellrPriceCouponItem(OrderItem orderItem, float price, float orginalPrice, Guid sellerId, Currency currency)
        {
            var couponOrderItem = _couponOrderItemService.GetAll().Where(a => a.OrderItemId == orderItem.Id);
            if (couponOrderItem.Any())
            {
                foreach (var couponOrder in couponOrderItem)
                {
                    var couponId = _couponItemService.GetById(couponOrder.CouponItemsId).CouponId;
                    var coupon = _couponService.GetById(couponId);
                    if (coupon.CouponType == CouponType.Discount)
                    {
                        if (coupon.UserId == sellerId)
                        {
                            if (coupon.IsPercentage)
                                price = price - (orginalPrice * (coupon.Rate * couponOrder.Quantity)) / 100;
                            else
                            {
                                if (currency != coupon.Currency)
                                {
                                    var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                                    if (currencyExchange != null)
                                    {
                                        float newRate = coupon.Rate * currencyExchange.Rate;
                                        price = price - (newRate * couponOrder.Quantity);
                                    }
                                    else
                                        price = price - (coupon.Rate * couponOrder.Quantity);
                                }
                                else
                                    price = price - (coupon.Rate * couponOrder.Quantity);
                            }
                        }
                    }
                }
            }

            return price;
        }

        private void loadWalletBalance(ChatOrderItemDetailViewModel model)
        {
            var walletBalance = _walletUserAccountService.GetAll().Where(a => a.UserId == model.CustomerId).FirstOrDefault();
            if (walletBalance != null)
                model.WalletBalance = walletBalance.CurrentAmount;
            else
                model.WalletBalance = 0;
        }

        private float setPriceCurrency(Currency currency, OrderItem orderItem, ProductUserPriceHistory productUserPrice, float price)
        {
            Currency paymentCurrency = _paymentService.GetAll().Where(a => a.OrderId == orderItem.OrderId).FirstOrDefault().Currency;
            if (paymentCurrency != productUserPrice.Currency)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(productUserPrice.Currency, paymentCurrency);
                if (currencyExchange != null)
                    price = price * currencyExchange.Rate;
            }
            if (paymentCurrency != currency)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(paymentCurrency, currency);
                if (currencyExchange != null)
                    price = price * currencyExchange.Rate;
            }

            return price;
        }

        private float setAdditionalPriceCurrency(Currency currency, OrderItem orderItem, float additionalPrice)
        {
            Currency paymentCurrency = _paymentService.GetAll().Where(a => a.OrderId == orderItem.OrderId).FirstOrDefault().Currency;

            if (paymentCurrency != currency)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(paymentCurrency, currency);
                if (currencyExchange != null)
                    additionalPrice = additionalPrice * currencyExchange.Rate;
            }

            return additionalPrice;
        }

        private float setPriceDiscount(OrderItem orderItem, float price)
        {
            if (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty)
            {
                var priceDiscountRate = _priceDiscountService.GetById((Guid)orderItem.PriceDiscountId).Rate;
                price = price - (price * priceDiscountRate) / 100;
            }

            return price;
        }

        private float setTotalPriceCouponItem(OrderItem orderItem, float price, float orginalPrice, Currency currency)
        {
            var couponOrderItem = _couponOrderItemService.GetAll().Where(a => a.OrderItemId == orderItem.Id);
            if (couponOrderItem.Any())
            {
                foreach (var couponOrder in couponOrderItem)
                {
                    var couponId = _couponItemService.GetById(couponOrder.CouponItemsId).CouponId;
                    var coupon = _couponService.GetById(couponId);
                    if (coupon.CouponType == CouponType.Discount)
                    {
                        if (coupon.IsPercentage)
                            price = price - (orginalPrice * (coupon.Rate * couponOrder.Quantity)) / 100;
                        else
                        {
                            if (currency != coupon.Currency)
                            {
                                var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                                if (currencyExchange != null)
                                {
                                    float newRate = coupon.Rate * currencyExchange.Rate;
                                    price = price - (newRate * couponOrder.Quantity);
                                }
                                else
                                    price = price - (coupon.Rate * couponOrder.Quantity);
                            }
                            else
                                price = price - (coupon.Rate * couponOrder.Quantity);
                        }
                    }
                }
            }

            return price;
        }

        private float checkProductProfitRange(float price, Currency currency, ProfitRangeHistory profitRangeHistory, bool isChange)
        {
            price = setProductUserPriceByProfitRange(price, profitRangeHistory, currency, isChange);

            return price;
        }

        private float setProductUserPriceByProfitRange(float price, ProfitRangeHistory profitRangeHistory, Currency currency, bool isChange)
        {
            if (profitRangeHistory.ProfitRange.IsSum)
            {
                if (profitRangeHistory.ProfitRange.Currency != currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(profitRangeHistory.ProfitRange.Currency, currency);
                    if (currencyExchange != null)
                        price = price - (profitRangeHistory.Rate * currencyExchange.Rate);
                }
                else
                    price = price - profitRangeHistory.Rate;
            }
            else
            {
                if (profitRangeHistory.ProfitRange.ProfitRangeType == ProfitRangeType.AdditionalAmount)
                {
                    if (isChange)
                        price = price - (price * profitRangeHistory.Rate) / 100;
                    else
                        //price = price - (price * profitRangeHistory.Rate) / 100;
                        price = price / (1 + (profitRangeHistory.Rate / 100));
                }
                else
                {
                    //price = price - (price * profitRangeHistory.Rate) / 100;
                    price = price / (1 + (profitRangeHistory.Rate / 100));
                }
            }

            return price;
        }

        private async Task checkAdministrationChat(User user)
        {
            var conversation = _conversationService.GetAll().Where(a => a.CreatorId == user.Id && a.ConversationType == ConversationType.Administration);
            if (!conversation.Any())
            {
                await setSellerConversation(user);
                _uow.Save();
            }
        }

        private async Task setSellerConversation(User user)
        {
            await addSellerConversation("Store Administrator", user.Id);
            await addSellerConversation("Technical Support", user.Id);
            await addSellerConversation("Sales or Other Inquiries", user.Id);
        }

        private async Task addSellerConversation(string title, Guid creatorId)
        {
            var code = await setConversationCode();

            var newConversation = new Conversation
            {
                Id = Guid.NewGuid(),
                CreatorId = creatorId,
                CreatedDate = DateTime.Now,
                Title = title,
                ConversationType = ConversationType.Administration,
                Code = code
            };

            _conversationService.Add(newConversation);
        }

        private async Task<int> setConversationCode()
        {
            int code = 0;

            var existCode = _conversationService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                 code = _conversationService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _conversationService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _conversationService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

            }
            else
                code = 101;

            return code;
        }

        private async Task adminCreateSellersChat()
        {
            var sellers = _userService.GetAll().Where(a => a.UserType == UserType.Seller);
            if (sellers.Any())
            {
                foreach (var item in sellers)
                {
                    await checkAdminAdministrationChat(item);
                }
            }
        }

        private async Task checkAdminAdministrationChat(User user)
        {
            var conversation = _conversationService.GetAll().Where(a => a.CreatorId == user.Id && a.ConversationType == ConversationType.Administration);
            if (!conversation.Any())
            {
                await setSellerConversation(user);
                _uow.Save();
            }
        }
        #endregion
    }
}