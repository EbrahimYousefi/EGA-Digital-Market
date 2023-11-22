using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using AutoMapper;
using DGS.Core.DomainModels.Chat;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Chat;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin.Chat.Conversation;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Chat;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SignalR.Signals.Chat;
using DGS.UI.Helper.SignalR.Signals.ConversationRoom;
using DGS.UI.Helper.TranslateHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Chat;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Customer.Controllers.Chat
{
    [Area("Customer")]
    [SiteSetting]
    [SetLanguage]
    [Authorization(Type = AuthorizationType.CustomerUser)]
    public class ConversationController : BaseController
    {
        private IConversationService _conversationService;
        private IConversationDetailService _conversationDetailService;
        private IUserService _userService;
        private IOrderItemService _orderItemService;
        private IProductUserService _productUserService;
        private INotificationsService _notificationsService;
        private IConversationRoomHub _conversationRoomHub;
        private IDocumentService _documentService;
        private IViewRenderServices _viewRenderServices;
        private IEmailSender _emailSender;
        private IEntityHelper _entityHelper;
        private IGoogleTranslate _googleTranslate;
        private IChatHub _chatHub;
        private IUnitOfWork _uow;
        public ConversationController(
            IConversationService conversationService,
            IConversationDetailService conversationDetailService,
            IUserService userService,
            IOrderItemService orderItemService,
            IProductUserService productUserService,
            INotificationsService notificationsService,
            IConversationRoomHub conversationRoomHub,
            IDocumentService documentService,
            IViewRenderServices viewRenderServices,
            IEmailSender emailSender,
            IEntityHelper entityHelper,
            IGoogleTranslate googleTranslate,
            IHttpContextAccessor httpContextAccessor,
            IChatHub chatHub,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _conversationService = conversationService;
            _conversationDetailService = conversationDetailService;
            _userService = userService;
            _orderItemService = orderItemService;
            _productUserService = productUserService;
            _notificationsService = notificationsService;
            _conversationRoomHub = conversationRoomHub;
            _documentService = documentService;
            _viewRenderServices = viewRenderServices;
            _emailSender = emailSender;
            _entityHelper = entityHelper;
            _googleTranslate = googleTranslate;
            _chatHub = chatHub;
            _uow = uow;
        }

        #region Index
        public IActionResult Index(Guid roomId)
        {
            var model = new RoomViewModel();

            var conversation = _conversationService.GetAll().Where(a => a.OrderItemId == roomId).FirstOrDefault();
            if (conversation != null)
            {
                model.Id = conversation.Id;
                model.OrderItemId = (Guid)conversation.OrderItemId;
            }

            return View(model);
        }
        #endregion

        #region Messages List
        public IActionResult BuyersChatList()
        {
            var user = _userService.GetAll();

            var productUser = _productUserService.GetAll().Include(a => a.Product).AsQueryable();

            var userProduct = productUser.Join(user, a => a.UserId, b => b.Id, (first, second) => new
            {
                ProductUserId = first.Id,
                ProductContent = first.Product.EnglishTitle,
                Buyer = second.Email,
            });

            var conversation = _conversationService.GetAll().Include(a => a.ConversationDetails).Where(a => a.CreatorId == CurrentUser.UserId).AsQueryable();

            var conversationProductUser = conversation.Join(userProduct, a => a.ProductUserId, b => b.ProductUserId, (first, second) => new
            {
                first.Id,
                first.OrderItemId,
                MessageTotal = first.ConversationDetails.Count(),
                MessageNew = first.ConversationDetails.Where(a => a.UserId != CurrentUser.UserId && a.IsRead == false).Count(),
                Date = first.CreatedDate,
                second.Buyer,
                second.ProductContent,
            });

            var model = Mapper.Map<List<BuyersChatListViewModel>>(conversationProductUser.OrderByDescending(a => a.Date));

            return View(model);
        }

        public IActionResult BuyerMessageDetails(Guid id)
        {
            var conversation = _conversationService.GetAll().Where(a => a.OrderItemId == id).FirstOrDefault();
            if (conversation != null)
            {
                var model = new BuyersChatListViewModel();

                model.Id = conversation.Id;
                model.Title = conversation.Title;
                model.ProductUserId = (Guid)conversation.ProductUserId;
                model.CurrentUserId = CurrentUser.UserId;
                model.OrderItemId = id;
                model.Code = conversation.Code;

                var productUser = _productUserService.GetById(model.ProductUserId);
                var user = _userService.GetById(productUser.UserId);

                model.CustomerId = user.Id;
                model.Buyer = user.Email;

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

        public IActionResult GetMessageDetails(Guid id)
        {
            var conversation = _conversationService.GetAll().Where(a => a.OrderItemId == id).FirstOrDefault();
            if (conversation != null)
            {
                var model = new BuyersChatListViewModel();

                model.Id = conversation.Id;
                model.Title = conversation.Title;
                model.ProductUserId = (Guid)conversation.ProductUserId;
                model.CurrentUserId = CurrentUser.UserId;
                model.OrderItemId = id;
                model.Code = conversation.Code;

                var productUser = _productUserService.GetById(model.ProductUserId);
                var user = _userService.GetById(productUser.UserId);

                model.CustomerId = user.Id;
                model.Buyer = user.Email;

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

        [HttpPost]
        public async Task<IActionResult> AddMessage(SellerAddMessageViewModel model)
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
                   await _chatHub.NewMessage(productUser.UserId.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, message);
                    sendNewMessageNotification(model.Description, productUser.UserId, (Guid)existConversation.OrderItemId, user.Email);
                }

                if (model.Attachment != null && model.Attachment.Base64Content != null)
                {
                    var file = addFileConversationDetail(model.Attachment, existConversation.Id, existConversation.Code);
                    await _chatHub.NewMessage(productUser.UserId.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, file);
                    sendNewMessageNotification(DGS.Resource.Resource.BaseResource.YouHaveReceivedNewFile, productUser.UserId, (Guid)existConversation.OrderItemId, user.Email);
                }

                await _conversationRoomHub.CreateConversationRoom(existConversation.Id, productUser.UserId, CurrentUser.UserId, model.OrderItemId, user.Email, productUser.Product.EnglishTitle, existConversation.Title, existConversation.CreatedDate, false, false);
                _uow.Save();
            }
            else
            {
                string conversationTitle = String.Format(DGS.Resource.Resource.Admin.BaseResource.ChatAboutProduct, productUser.Product.EnglishTitle);

                var code = await setConversationCode();

                var newConversation = new Conversation
                {
                    Id = Guid.NewGuid(),
                    CreatorId = CurrentUser.UserId,
                    CreatedDate = DateTime.Now,
                    OrderItemId = model.OrderItemId,
                    ProductUserId = orderItem.ProductUserId,
                    Title = conversationTitle,
                    Code = code
                };

                _conversationService.Add(newConversation);

                if (!string.IsNullOrEmpty(model.Description))
                {
                    var message = addMessageConversationDetail(model.Description, newConversation.Id, newConversation.Code);
                   await _chatHub.NewMessage(productUser.UserId.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, message);
                    sendNewMessageNotification(model.Description, productUser.UserId, (Guid)newConversation.OrderItemId, user.Email);
                }

                if (model.Attachment != null && model.Attachment.Base64Content != null)
                {
                    var file = addFileConversationDetail(model.Attachment, newConversation.Id, newConversation.Code);
                    await _chatHub.NewMessage(productUser.UserId.ToString(), CurrentUser.UserId.ToString(), user.UserName, model.OrderItemId, file);
                    sendNewMessageNotification(DGS.Resource.Resource.BaseResource.YouHaveReceivedNewFile, productUser.UserId, (Guid)newConversation.OrderItemId, user.Email);
                }

                await _conversationRoomHub.CreateConversationRoom(newConversation.Id, productUser.UserId, CurrentUser.UserId, model.OrderItemId, user.Email, productUser.Product.EnglishTitle, newConversation.Title, newConversation.CreatedDate, true, false);

                _uow.Save();
            }
            return Json(new { success = true });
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

        private void sendNewMessageNotification(string description, Guid reciverId, Guid orderItemId, string email)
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
                EntityType = EntityType.SellerChatList,
                RelatedId = orderItemId,
            };
            _notificationsService.SendNotification(model);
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
        #endregion

        #region Email
        public async Task<IActionResult> SendMessageEmail(string message, Guid orderItemId)
        {
            var orderItem = _orderItemService.GetById(orderItemId);
            var productUser = await _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == orderItem.ProductUserId).FirstOrDefaultAsync();
            var seller = _userService.GetById(productUser.UserId);
            setMessageEmail(seller.EnglishName, seller.Email, productUser.Product.EnglishTitle, message);
            return Json(new { success = true });
        }

        private void setMessageEmail(string name, string email, string productTitle, string message)
        {
            var callBackUrl = Url.Action("Index", "Conversation", values: new { Area = "Admin" }, protocol: Request.Scheme);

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
            var viewHtml = _viewRenderServices.RenderToStringAsync("MassageFromCustomerEmail", model);
            _emailSender.SendEmailAsync(model.Email, "Message From Customer", viewHtml.Result, null);
        }
        #endregion

        #region Other Function
        [HttpPost]
        public async Task<IActionResult> Translate(string message, string targetLanguage)
        {
            var text = await _googleTranslate.Translate(message, targetLanguage);

            return Json(new { success = true, text });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateReadMessage(Guid id)
        {
            var conversation = await _conversationService.GetAll().Where(a => a.OrderItemId == id).FirstOrDefaultAsync();
            if (conversation != null)
            {
                var conversationDetail = _conversationDetailService.GetAll().Where(a => a.ConversationId == conversation.Id && a.IsRead == false && a.UserId != CurrentUser.UserId).ToList();
                conversationDetail = conversationDetail.Select(c => { c.ReadDate = DateTime.Now; return c; }).ToList();
                conversationDetail = conversationDetail.Select(c => { c.IsRead = true; return c; }).ToList();

                var productUser = _productUserService.GetById((Guid)conversation.ProductUserId);

                await _chatHub.ReadMessage(productUser.UserId.ToString(), id, DateTime.Now);

                _uow.Save();
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }
        #endregion
    }
}