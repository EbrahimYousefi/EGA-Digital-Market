using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Review;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Areas.Customer.ViewModels.Review;
using DGS.UI.Areas.Customer.ViewModels.Sale;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Customer.Controllers.Sale
{
    [Area("Customer")]
    [SiteSetting]
    [SetLanguage]
    [Authorization(Type = AuthorizationType.CustomerUser)]
    public class OrderController : BaseController
    {
        private IUserService _userService;
        private IUserContactService _userContactService;
        private IProductService _productService;
        private IProductUserService _productUserService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private IOrderService _orderService;
        private IOrderItemService _orderItemService;
        private IOrderItemRefundService _orderItemRefundService;
        private IPaymentService _paymentService;
        private IDocumentService _documentService;
        private IProductKeyService _productKeyService;
        private ICommentService _commentService;
        private IPriceDiscountService _priceDiscountService;
        private IProductTagService _productTagService;
        private ICouponService _couponService;
        private IEntityHelper _entityHelper;
        private ICouponItemService _couponItemService;
        private ICouponOrderItemService _couponOrderItemService;
        private INotificationsService _notificationsService;
        private IUserAddressService _userAddressService;
        private IUnitOfWork _uow;

        public OrderController(
            IUserService userService,
            IUserContactService userContactService,
            IProductService productService,
            IProductUserService productUserService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IOrderService orderService,
            IOrderItemService orderItemService,
            IOrderItemRefundService orderItemRefundService,
            IPaymentService paymentService,
            IDocumentService documentService,
            IProductKeyService productKeyService,
            IProductTagService productTagService,
            ICommentService commentService,
            IPriceDiscountService priceDiscountService,
            ICouponItemService couponItemService,
            IEntityHelper entityHelper,
            ICouponOrderItemService couponOrderItemService,
            ICouponService couponService,
            INotificationsService notificationsService,
            IUserAddressService userAddressService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _userContactService = userContactService;
            _productService = productService;
            _productUserService = productUserService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _orderService = orderService;
            _orderItemService = orderItemService;
            _paymentService = paymentService;
            _documentService = documentService;
            _productKeyService = productKeyService;
            _commentService = commentService;
            _priceDiscountService = priceDiscountService;
            _productTagService = productTagService;
            _entityHelper = entityHelper;
            _couponService = couponService;
            _couponItemService = couponItemService;
            _orderItemRefundService = orderItemRefundService;
            _couponOrderItemService = couponOrderItemService;
            _notificationsService = notificationsService;
            _userAddressService = userAddressService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index(bool inHome)
        {
            return View(model: inHome);
        }

        public ActionResult List(bool inHome, string parameter)
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var orderItemList = _orderItemService.GetAll().Include(a => a.ProductUser.Product).Include(a => a.Order).Where(a => a.Order.UserId == CurrentUser.UserId).OrderByDescending(c => c.OrderItemNo).AsQueryable();

            var result = new List<CustomerOrderItemViewModelList>();

            loadModelPrice(orderItemList, result);

            result = result.Select(c => { c.IsVerified = user.IsVerified; return c; }).ToList();

            if (!string.IsNullOrEmpty(parameter))
                result = orderItemFilter(parameter, result);

            if (inHome)
                result = result.Take(3).ToList();

            return View(result);
        }

        private void loadModelPrice(IQueryable<OrderItem> orderItemList, List<CustomerOrderItemViewModelList> result)
        {
            foreach (var item in orderItemList)
            {
                float price = 0;
                float finalPrice = 0;
                float cashDeliveryAmount = 0;

                var productUserPrice = _productUserPriceHistoryService.GetById(item.ProductUserPriceHistoryId);
                price = productUserPrice.Price;
                var model = Mapper.Map<CustomerOrderItemViewModelList>(item);

                model.ProductPrice = item.ProductUser.Price;
                model.ProductCurrency = item.ProductUser.Currency;
                model.NeedToVerification = item.Order.NeedToVerification;

                model.Currency = _paymentService.GetAll().Where(a => a.OrderId == item.OrderId).FirstOrDefault().Currency;
                if (model.Currency != productUserPrice.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(productUserPrice.Currency, model.Currency);
                    if (currencyExchange != null)
                        price = price * currencyExchange.Rate;
                }

                if (item.PriceDiscountId != null && item.PriceDiscountId != Guid.Empty)
                {
                    var priceDiscountRate = _priceDiscountService.GetById((Guid)item.PriceDiscountId).Rate;
                    price = price - (price * priceDiscountRate) / 100;
                }

                finalPrice = price * item.Quantity;
                finalPrice = finalPrice + item.AdditionalPrice;

                var couponOrderItem = _couponOrderItemService.GetAll().Where(a => a.OrderItemId == item.Id);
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

                model.PaidAmount = _entityHelper.ConvertFloatValueToTwoDigit(finalPrice);
                model.RemainingPrice = _entityHelper.ConvertFloatValueToTwoDigit(cashDeliveryAmount);
                model.SellerUserName = _userService.GetById(item.ProductUser.UserId).UserName;

                getProductCoverImage(model);
                getProductPlatform(model);

                result.Add(model);
                price = 0;
            }
        }

        private static List<CustomerOrderItemViewModelList> orderItemFilter(string filterParameters, List<CustomerOrderItemViewModelList> orderItemList)
        {
            var filterModel = JsonConvert.DeserializeObject<CustomerOredrItemFilterViewModel>(filterParameters);
            if (filterModel != null)
            {
                if (!string.IsNullOrEmpty(filterModel.KeywordValue))
                    orderItemList = orderItemList.Where(a => (a.ProductUserProductEnglishTitle.ToLower().Contains(filterModel.KeywordValue)) || (a.OrderItemNo.ToString().Contains(filterModel.KeywordValue))).ToList();
                if (!string.IsNullOrEmpty(filterModel.SortByValue))
                {
                    if (filterModel.SortByValue == "Latest")
                        orderItemList = orderItemList.OrderBy(a => a.OrderItemNo).ToList();
                    else if (filterModel.SortByValue == "Newest")
                        orderItemList = orderItemList.OrderByDescending(a => a.OrderItemNo).ToList();
                }
                if (!string.IsNullOrEmpty(filterModel.DateRangeValue))
                {
                    var rangeDate = filterModel.DateRangeValue.Split("/");

                    var fromDate = Convert.ToDateTime(rangeDate[0]);
                    var toDate = Convert.ToDateTime(rangeDate[1]);

                    orderItemList = orderItemList.Where(c => c.CreatedDate.Date <= toDate.Date && c.CreatedDate >= fromDate.Date).ToList();
                }
            }

            return orderItemList;
        }

        private void getProductCoverImage(CustomerOrderItemViewModelList currentOrder)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentOrder.ProductUserProductId, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentOrder.DefaultDocument = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private void getProductPlatform(CustomerOrderItemViewModelList currentOrder)
        {
            var productTag = _productTagService.GetAll().Include(a => a.Tag).Where(a => a.ProductId == currentOrder.ProductUserProductId && a.Tag.TagType == TagType.Platform).FirstOrDefault();
            if (productTag != null)
                currentOrder.ProductPlatform = productTag.Tag.EnglishTitle;
        }
        #endregion

        #region Detail
        public IActionResult Detail(Guid id)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var orderDetail = _orderItemService.GetById(id);
            var order = _orderService.GetById(orderDetail.OrderId);

            if (user != null && (user.IsVerified || order.NeedToVerification == false))
            {
                if (orderDetail.OrderStatus == OrderStatus.Paid || orderDetail.OrderStatus == OrderStatus.InPerson)
                {
                    var model = Mapper.Map<OrderDetailViewModel>(orderDetail);
                    loadProduct(orderDetail, model);
                    loadComment(model);
                    checkRefund(model);
                    return View(model);
                }
                else
                    return Json(new { success = false });
            }
            else
                return Json(new { success = false });
        }

        public IActionResult InstructionsOfUseDetail(Guid id)
        {
            string instructionsOfUse = _productUserService.GetById(id).InstructionsOfUse;
            return View(model: instructionsOfUse);
        }

        public IActionResult SellerDescription(Guid id)
        {
            string sellerDescription = _orderItemService.GetById(id).Description;
            return View(model: sellerDescription);
        }

        public IActionResult ViewContactInformation(Guid id)
        {
            var userId = _productUserService.GetById(id).UserId;
            var model = new UserContactViewModel();
            var userContact = _userContactService.GetAll().Where(a => a.UserId == userId).FirstOrDefault();
            if (userContact != null)
                model = Mapper.Map<UserContactViewModel>(userContact);
            return View(model);
        }

        public IActionResult SatisfyOrderItem(Guid id)
        {
            var orderDetail = _orderItemService.GetById(id);
            if (orderDetail != null && orderDetail.IsNotSatisfy)
            {
                orderDetail.IsNotSatisfy = false;
                _uow.Save();
                return Json(new { success = true, message = DGS.Resource.Resource.Admin.BaseResource.SatisfyOrderSuccessfully });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        private void loadComment(OrderDetailViewModel model)
        {
            var comment = _commentService.GetAll().Where(a => a.ProductUserId == model.ProductUserId && a.UserId == CurrentUser.UserId && a.OrderItemId == model.Id).FirstOrDefault();
            if (comment != null)
            {
                model.CustomerComment = Mapper.Map<CustomerCommentViewModel>(comment);
                model.CustomerComment.IsEdit = true;
            }
        }

        private void loadProduct(OrderItem orderDetail, OrderDetailViewModel model)
        {
            var productUser = _productUserService.GetById(orderDetail.ProductUserId);
            model.InstructionsOfUse = productUser.InstructionsOfUse;
            model.ProductUserType = (ProductUserType)productUser.ProductUserType;
            model.Title = _productService.GetById(productUser.ProductId).EnglishTitle;
            model.EnglishDescription = productUser.EnglishDescription;
            model.ProductUserCode = productUser.Code;
            var user = _userService.GetById(productUser.UserId);
            model.Email = user.Email;
            var product = _productService.GetById(productUser.ProductId);
            model.ProductType = product.ProductType;

            if (model.ProductType == ProductType.Digital && productUser.ProductUserType != ProductUserType.VariablePriceProduct)
            {
                if (orderDetail.ProductKeyId != null && orderDetail.ProductKeyId != Guid.Empty)
                {
                    var productKey = _productKeyService.GetById((Guid)orderDetail.ProductKeyId);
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
                model.ProductKey = orderDetail.VariablePriceProductContent;
                model.ProductKeyType = ProductKeyType.TextKey;
            }
            else if (model.ProductType == ProductType.Physical)
            {
                model.DeliveryTime = productUser.DeliveryTime;
                loadDeliveryAddress(orderDetail, model);
            }
            else if (model.ProductType == ProductType.Downloadable)
            {
                var documentList = _documentService.GetAll().Where(a => a.RelatedId == productUser.Id && a.DocumentType == DocumentType.ProductUserFiles).AsEnumerable();
                if (documentList.Any())
                {
                    model.FileContentList = Mapper.Map<List<DocumentViewModel>>(documentList);
                }
            }
        }

        private void loadDeliveryAddress(OrderItem orderDetail, OrderDetailViewModel model)
        {
            Guid userId = _orderService.GetById(orderDetail.OrderId).UserId;
            var defaultAddress = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == userId && a.IsDefault == true && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (defaultAddress != null)
            {
                model.DeliveryAddress = defaultAddress.Country.Title + " - " + defaultAddress.State + " - " + defaultAddress.ZipCode + " - " + defaultAddress.City + " - " + defaultAddress.Street + " - " + defaultAddress.HouseNumber;
            }
            else
                model.DeliveryAddress = string.Empty;
        }

        private void checkRefund(OrderDetailViewModel model)
        {
            var orderItemRefund = _orderItemRefundService.GetAll().Where(a => a.OrderItemId == model.Id).FirstOrDefault();
            if (orderItemRefund != null)
                model.IsRefund = true;
        }
        #endregion

        #region Refund
        public IActionResult GetRefundInformation(Guid orderItemId)
        {
            var orderItemRefund = _orderItemRefundService.GetAll().Where(a => a.OrderItemId == orderItemId).FirstOrDefault();
            if (orderItemRefund != null)
            {
                var model = Mapper.Map<CustomerRefundViewModel>(orderItemRefund);
                var orderItem = _orderItemService.GetById(orderItemId);
                model.PaymentType = _paymentService.GetAll().Where(a => a.OrderId == orderItem.OrderId).FirstOrDefault().PaymentType;
                if (model.PaymentType == PaymentType.CreditCard || model.PaymentType == PaymentType.DebitCard || model.PaymentType == PaymentType.Wallet)
                {
                    model.PaymentMethodNumber = "0";
                }
                return View(model);
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public IActionResult GetRefundInformation(CustomerRefundViewModel model)
        {
            if (ModelState.IsValid)
            {
                var orderItemRefund = _orderItemRefundService.GetById(model.Id);
                if (orderItemRefund != null)
                {
                    orderItemRefund.PaymentMethodNumber = model.PaymentMethodNumber;
                    orderItemRefund.RefundStatus = RefundStatus.InProgress;
                    int orderItemNo = _orderItemService.GetById(model.OrderItemId).OrderItemNo;
                    sendRefundConfrimNotification(orderItemNo, model.Id);
                    _uow.Save();
                    return Json(new { success = true, message = OrderResource.RefunsSubmitSuccessfully });
                }
                return Json(new { success = false, message = OrderResource.InvalidRefund });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void sendRefundConfrimNotification(int orderItemNumber, Guid refundItemId)
        {
            var userList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            foreach (var adminUser in userList)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = adminUser.Id,
                    Date = DateTime.UtcNow,
                    Title = String.Format(NotificationMessageResource.AdminConfitmRefundTitle, orderItemNumber.ToString()),
                    Message = String.Format(NotificationMessageResource.AdminConfitmRefundMessage, orderItemNumber.ToString()),
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.RefundList,
                    RelatedId = refundItemId,
                };
                _notificationsService.SendNotification(model);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Refund");
            if (subAdminUser != null)
            {
                if (subAdminUser.Count() > 0)
                {
                    foreach (var subAdminUserItem in subAdminUser)
                    {
                        var model = new SendNotificationViewModel
                        {
                            Id = Guid.NewGuid(),
                            From = CurrentUser.UserId,
                            To = subAdminUserItem,
                            Date = DateTime.UtcNow,
                            Title = String.Format(NotificationMessageResource.AdminConfitmRefundTitle, orderItemNumber.ToString()),
                            Message = String.Format(NotificationMessageResource.AdminConfitmRefundMessage, orderItemNumber.ToString()),
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.RefundList,
                            RelatedId = refundItemId,
                        };
                        _notificationsService.SendNotification(model);
                    }
                }
            }
        }

        public IActionResult RefundList()
        {
            return View();
        }

        public async Task<ActionResult> GetRefundList(int pageNumber = 1, string filterParameters = null)
        {
            var orderItemRefundList = _orderItemRefundService.GetAll().Include(a => a.OrderItem).Include(a => a.User).Where(a => a.UserId == CurrentUser.UserId).OrderByDescending(a => a.CreatedDate).AsQueryable();
            var pagesCount = getOrdersItemRefundPagesCount(orderItemRefundList);
            orderItemRefundList = orderItemRefundList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = new List<CustomerRefundViewModelList>();
            getOrderItemRefundValues(orderItemRefundList, result);
            if (!string.IsNullOrEmpty(filterParameters))
            {
                result = refundFilter(filterParameters, result);
            }
            var awroGridNuilder = new Agrin2GridBuilder<CustomerRefundViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static List<CustomerRefundViewModelList> refundFilter(string filterParameters, List<CustomerRefundViewModelList> refundItemList)
        {
            refundItemList = refundItemList.Where(c => c.OrderItemOrderItemNo.ToString().Contains(filterParameters.ToLower())
                                                   || c.EnglishTitle.ToLower().Contains(filterParameters.ToLower())).ToList();
            return refundItemList;
        }

        private int getOrdersItemRefundPagesCount(IQueryable<OrderItemRefund> models)
        {
            var tagsCount = models.Count();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        private void getOrderItemRefundValues(IQueryable<OrderItemRefund> orderItemRefundList, List<CustomerRefundViewModelList> result)
        {
            foreach (var orderItemRefund in orderItemRefundList)
            {
                var model = Mapper.Map<CustomerRefundViewModelList>(orderItemRefund);
                model.EnglishTitle = _orderItemService.GetAll().Include(a => a.ProductUser.Product).Where(a => a.Id == orderItemRefund.OrderItemId).FirstOrDefault().ProductUser.Product.EnglishTitle;
                result.Add(model);
            }
        }

        public IActionResult RefundDetali(Guid id)
        {
            var orderItemRefund = _orderItemRefundService.GetAll().Include(a => a.OrderItem).Include(a => a.User).Where(a => a.Id == id).FirstOrDefault();
            var model = Mapper.Map<AdminOrderItemRefundDetailViewModel>(orderItemRefund);
            loadListOfModel(model);
            loadModelPrice(model);
            return View(model);
        }

        private void loadListOfModel(AdminOrderItemRefundDetailViewModel model)
        {
            var orderItem = _orderItemService.GetById(model.OrderItemId);
            model.PaymentType = _paymentService.GetAll().Where(a => a.OrderId == orderItem.OrderId).FirstOrDefault().PaymentType;
            model.EnglishTitle = _productUserService.GetAll().Include(p => p.Product).Where(a => a.Id == orderItem.ProductUserId).FirstOrDefault().Product.EnglishTitle;
            model.SellerEmail = _productUserService.GetAll().Include(p => p.User).Where(a => a.Id == orderItem.ProductUserId).FirstOrDefault().User.Email;
            model.UserType = _userService.GetById(CurrentUser.UserId).UserType;

        }

        private void loadModelPrice(AdminOrderItemRefundDetailViewModel model)
        {
            float price = 0;
            float finalPrice = 0;
            float cashDeliveryAmount = 0;
            var orderItem = _orderItemService.GetById(model.OrderItemId);
            var productUserPrice = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);

            price = productUserPrice.Price;

            model.Currency = _paymentService.GetAll().Where(a => a.OrderId == orderItem.OrderId).FirstOrDefault().Currency;

            if (model.Currency != productUserPrice.Currency)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(productUserPrice.Currency, model.Currency);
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
                        finalPrice = finalPrice - (price * coupon.Rate * couponOrder.Quantity) / 100;
                        if (coupon.CouponType == CouponType.InPersonPayment)
                            cashDeliveryAmount += (finalPrice * coupon.Rate) / 100;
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

            model.Price = _entityHelper.ConvertFloatValueToTwoDigit(finalPrice);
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

        [HttpPost]
        public IActionResult SendAccountVerificationRefund()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null && !user.IsVerified)
            {
                var waitingOrderItemList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == user.Id && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson) && a.Order.NeedToVerification == true);
                if (waitingOrderItemList.Any())
                {
                    int counter = 0;
                    foreach (var orderItem in waitingOrderItemList)
                    {
                        var existOrderItemRefund = _orderItemRefundService.GetAll().Where(a => a.OrderItemId == orderItem.Id).FirstOrDefault();
                        if (existOrderItemRefund == null)
                            counter++;
                    }
                    if (counter > 0)
                    {
                        user.VerificationStatus = VerificationStatus.RequestToRefund;
                        sendAccountVerificationRefundNotification(user);

                        _uow.Save();
                        return Json(new { success = true, message = OrderResource.RefunsSubmitSuccessfully });
                    }
                    else
                        return Json(new { success = false, message = OrderResource.RefundRequsetSent });
                }
                else
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        private void sendAccountVerificationRefundNotification(User user)
        {
            var userList = _userService.GetAll().Where(a => a.UserType == UserType.Admin);
            foreach (var adminUser in userList)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = user.Id,
                    To = adminUser.Id,
                    Date = DateTime.UtcNow,
                    Title = NotificationMessageResource.RefundRequestNotVerifiedUserTitle,
                    Message = String.Format(NotificationMessageResource.RefundRequestNotVerifiedUserMessage, user.Email),
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.AccountVerificationRefundList,
                    RelatedId = user.Id,
                };
                _notificationsService.SendNotification(model);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Users List");
            if (subAdminUser != null)
            {
                if (subAdminUser.Count() > 0)
                {
                    foreach (var subAdminUserItem in subAdminUser)
                    {
                        var model = new SendNotificationViewModel
                        {
                            Id = Guid.NewGuid(),
                            From = user.Id,
                            To = subAdminUserItem,
                            Date = DateTime.UtcNow,
                            Title = NotificationMessageResource.RefundRequestNotVerifiedUserTitle,
                            Message = String.Format(NotificationMessageResource.RefundRequestNotVerifiedUserMessage, user.Email),
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.AccountVerificationRefundList,
                            RelatedId = user.Id,
                        };
                        _notificationsService.SendNotification(model);
                    }
                }
            }
        }
        #endregion
    }
}