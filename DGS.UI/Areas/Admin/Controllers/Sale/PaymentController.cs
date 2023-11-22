using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
using AutoMapper;
using DGS.Core.DomainModels.Chat;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Balance;
using DGS.Core.Services.Chat;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Review;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Customer.Sale.Payment;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.HttpHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Sale
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class PaymentController : BaseController
    {
        private IUserService _userService;
        private IProductUserService _productUserService;
        private IPriceDiscountService _priceDiscountService;
        private IProductService _productService;
        private IProductKeyService _productKeyService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private IOrderService _orderService;
        private IOrderItemService _orderItemService;
        private IPaymentService _paymentService;
        private ICouponItemService _couponItemService;
        private ICouponOrderItemService _couponOrderItemService;
        private IConversationService _conversationService;
        private IEntityHelper _entityHelper;
        private IUnitOfWork _uow;

        public PaymentController(
            IUserService userService,
            IProductUserService productUserService,
            IPriceDiscountService priceDiscountService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IProductService productService,
            IProductKeyService productKeyService,
            IOrderItemService orderItemService,
            IOrderService orderService,
            IPaymentService paymentService,
            ICouponItemService couponItemService,
            ICouponOrderItemService couponOrderItemService,
            IConversationService conversationService,
            IEntityHelper entityHelper,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _productUserService = productUserService;
            _priceDiscountService = priceDiscountService;
            _orderService = orderService;
            _orderItemService = orderItemService;
            _paymentService = paymentService;
            _couponItemService = couponItemService;
            _couponOrderItemService = couponOrderItemService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _productService = productService;
            _productKeyService = productKeyService;
            _conversationService = conversationService;
            _entityHelper = entityHelper;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null, string textSearch = null)
        {
            var paymentList = _paymentService.GetAll().Include(a => a.Order).Include(a => a.Order.User).OrderByDescending(a => a.Date).AsQueryable();

            if (!string.IsNullOrEmpty(textSearch))
                paymentList = paymentTextFilter(textSearch, paymentList);

            if (!string.IsNullOrEmpty(filterParameters))
                paymentList = paymentFilter(filterParameters, paymentList);

            var pagesCount = await getPagesCount(paymentList);
            paymentList = paymentList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.Date);
            var result = Mapper.Map<List<PaymentViewModelList>>(paymentList);

            result = result.OrderByDescending(a => a.Date).ToList();
            result = result.Select(c => { c.Total = _entityHelper.ConvertFloatValueToTwoDigit(c.Total); return c; }).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<PaymentViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<Payment> paymentFilter(string filterParameters, IQueryable<Payment> result)
        {
            var filterModel = JsonConvert.DeserializeObject<PaymentFilterViewModel>(filterParameters);
            if (filterModel != null)
            {
                if (!string.IsNullOrEmpty(filterModel.OrderUserEmail))
                    result = result.Where(c => c.Order.User.Email.ToLower().Contains(filterModel.OrderUserEmail.ToLower()));
                if (filterModel.FromCreateDate != null && filterModel.ToCreateDate == null)
                    result = result.Where(c => c.Date >= filterModel.FromCreateDate);
                if (filterModel.ToCreateDate != null && filterModel.FromCreateDate == null)
                    result = result.Where(c => c.Date <= filterModel.ToCreateDate);
                if (filterModel.ToCreateDate != null && filterModel.FromCreateDate != null)
                    result = result.Where(c => c.Date <= filterModel.ToCreateDate && c.Date >= filterModel.FromCreateDate);
                if (!filterModel.PaymentStatus.Equals(null))
                    result = result.Where(a => a.PaymentStatus == filterModel.PaymentStatus);
                if (!filterModel.PaymentType.Equals(null))
                    result = result.Where(a => a.PaymentType == filterModel.PaymentType);
                if (!filterModel.Currency.Equals(null))
                    result = result.Where(a => a.Currency == filterModel.Currency);
                if (filterModel.FromPrice != null && filterModel.ToPrice == null)
                    result = result.Where(c => c.Total >= filterModel.FromPrice);
                if (filterModel.ToPrice != null && filterModel.FromPrice == null)
                    result = result.Where(c => c.Total <= filterModel.ToPrice);
                if (filterModel.ToPrice != null && filterModel.FromPrice != null)
                    result = result.Where(c => c.Total <= filterModel.ToPrice && c.Total >= filterModel.FromPrice);
            }
            return result;
        }

        private static IQueryable<Payment> paymentTextFilter(string textSearch, IQueryable<Payment> result)
        {
            result = result.Where(c => c.Total.ToString().ToLower().Contains(textSearch.ToLower())
                                    || c.Order.User.Email.ToLower().Contains(textSearch.ToLower()));
            return result;
        }

        private async Task<int> getPagesCount(IQueryable<Payment> paymentList)
        {
            var tagsCount = await paymentList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        public IActionResult CustomerInformation(Guid id)
        {
            Guid orderId = _paymentService.GetById(id).OrderId;
            Guid userId = _orderService.GetById(orderId).UserId;
            var user = _userService.GetById(userId);
            if (user != null)
            {
                var model = Mapper.Map<UserViewModel>(user);
                return View(model);
            }
            else
                return Json(new { success = false });

        }
        #endregion

        #region Filter
        public IActionResult Filter()
        {
            var model = new PaymentFilterViewModel();
            loadPaymentType(model);
            loadPaymentStatus(model);
            loadCurrency(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Filter(PaymentFilterViewModel model)
        {
            var result = JsonConvert.SerializeObject(model);
            return Json(new { success = true, result });
        }

        private void loadPaymentType(PaymentFilterViewModel model)
        {
            model.PaymentTypeList = ListHelper.GetEnumItems<PaymentType>(withSelecteItems: true);
        }

        private void loadPaymentStatus(PaymentFilterViewModel model)
        {
            model.PaymentStatusList = ListHelper.GetEnumItems<PaymentStatus>(withSelecteItems: true);
        }

        private void loadCurrency(PaymentFilterViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }
        #endregion

        #region Change Payment To Paid
        [HttpPost]
        public async Task<IActionResult> GetPaymentOrderItem(Guid paymentId)
        {
            var payment = _paymentService.GetById(paymentId);

            if (payment != null && (payment.PaymentStatus == PaymentStatus.Failed || payment.PaymentStatus == PaymentStatus.Waiting))
            {
                var order = _orderService.GetById(payment.OrderId);

                if (order != null)
                {
                    var ordrerItemList = await _orderItemService.GetAll().Where(a => a.OrderId == order.Id).ToListAsync();

                    var result = string.Empty;

                    result = ordrerItemList.Select(i => i.OrderItemNo.ToString()).Aggregate((i, j) => i + ", " + j);

                    return Json(new { success = true, result });
                }
                else
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        [HttpPost]
        public async Task<IActionResult> ChangePaymentToPaid(Guid paymentId)
        {
            var currentUser = _userService.GetById(CurrentUser.UserId);

            if (currentUser != null && (currentUser.UserType == UserType.Admin || currentUser.UserType == UserType.SubAdmin))
            {
                var payment = _paymentService.GetById(paymentId);
                if (payment != null && (payment.PaymentStatus == PaymentStatus.Failed || payment.PaymentStatus == PaymentStatus.Waiting))
                {
                    var order = _orderService.GetById(payment.OrderId);

                    if (order != null)
                    {
                        List<ProductKey> previousProductKey = new List<ProductKey>();

                        var ordrerItemList = _orderItemService.GetAll().Where(a => a.OrderId == order.Id).AsEnumerable();

                        foreach (var orderItem in ordrerItemList)
                        {
                            var productUser = _productUserService.GetById(orderItem.ProductUserId);

                            var currentProductOrderCount = ordrerItemList.Where(a => a.ProductUserId == productUser.Id).Sum(a => a.Quantity);

                            var product = _productService.GetById(productUser.ProductId);

                            if (productUser != null)
                            {
                                if (orderItem.OrderStatus == OrderStatus.Failed && productUser.Stock < orderItem.Quantity)
                                    return Json(new { success = false, message = "There is not enough stock for the product(s)" });
                                else
                                {
                                    if (orderItem.OrderStatus == OrderStatus.Failed && (productUser.IsUnlimited == null || productUser.IsUnlimited == false))
                                        productUser.Stock = productUser.Stock - orderItem.Quantity;

                                    if (product.ProductType == ProductType.Digital && productUser.ProductUserType != ProductUserType.VariablePriceProduct && productUser.ProductUserType != ProductUserType.PreOrderProduct)
                                    {
                                        if (orderItem.ProductKeyId == null || orderItem.ProductKeyId == Guid.Empty)
                                        {
                                            var productKey = await _productKeyService.GetAll().Where(a => a.ProductUserId == productUser.Id && a.IsExpired == false).ToListAsync();
                                            if (productKey.Any())
                                            {
                                                if (previousProductKey.Count() > 0)
                                                    productKey = productKey.Except(previousProductKey).ToList();

                                                var currentProductKey = productKey.FirstOrDefault();
                                                if (currentProductKey != null)
                                                {
                                                    orderItem.ProductKeyId = currentProductKey.Id;
                                                    currentProductKey.IsExpired = true;
                                                    previousProductKey.Add(currentProductKey);
                                                }
                                                else
                                                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
                                            }
                                            else if (productKey.Count() == 0 && !product.IsPreorder)
                                                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
                                        }
                                    }
                                }
                            }
                            else
                                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
                        }

                        updatePayment(payment, PaymentStatus.Paid);
                        order.IsConfirm = true;
                        await paymentSuccessUpdateOrderItem(order, payment);
                        _uow.Save();

                        return Json(new { success = true, message = "Payment was successfully marked as paid" });
                    }
                    else
                        return Json(new { success = false, message = BaseResource.AnErrorOccurred });
                }
                else
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        private void updatePayment(Payment payment, PaymentStatus paymentStatus)
        {
            if (payment != null)
                payment.PaymentStatus = paymentStatus;

            if (paymentStatus == PaymentStatus.InPerson || paymentStatus == PaymentStatus.Paid)
                payment.ConfirmDate = DateTime.UtcNow;
        }

        private async Task paymentSuccessUpdateOrderItem(Order order, Payment payment)
        {
            var generalOrderList = getGeneralOrders(order, payment, OrderStatus.Paid);

            var user = _userService.GetById(order.UserId);

            if ((user.IsVerified && user.VerificationStatus == VerificationStatus.Accepted) || order.NeedToVerification == false)
                await addOrderConversationService(order.OrderItems, order.UserId);

            _entityHelper.SendFinalPayEmail(order, payment, generalOrderList, HttpContext);
        }

        private List<GeneralOrderViewModel> getGeneralOrders(Order order, Payment payment, OrderStatus orderStatus)
        {
            var productUserPriceHistoryList = _productUserPriceHistoryService.GetAll().Include(a => a.ProductUser).Include(a => a.ProductUser.User).Include(a => a.ProductUser.Product);

            var orderItemTemp1 = order.OrderItems.Join(productUserPriceHistoryList, a => a.ProductUserPriceHistoryId, b => b.Id, (first, second) => new
            {
                OrderItemId = first.Id,
                ProductUserId = first.ProductUserId,
                PriceDiscountId = first.PriceDiscountId,
                ProductKeyId = first.ProductKeyId,
                OrderItemNo = first.OrderItemNo,
                Quantity = first.Quantity,
                Date = first.CreatedDate,
                Title = first.ProductUser.Product.EnglishTitle,
                Code = first.ProductUser.Product.Code,
                ProductId = first.ProductUser.Product.Id,
                ProductType = first.ProductUser.Product.ProductType,
                SellerUserName = first.ProductUser.User.UserName,
                SellerEmail = first.ProductUser.User.Email,
                SellerName = first.ProductUser.User.EnglishName,
                DeliveryTime = first.ProductUser.DeliveryTime,
                Stock = first.ProductUser.Stock,
                Unlimited = first.ProductUser.IsUnlimited,
                Price = second.Price,
                OrginalPrice = second.Price,
                Currency = second.Currency,
            });

            var orderItemList = _orderItemService.GetAll().ToList();

            orderItemList = orderItemList.Join(orderItemTemp1, a => a.Id, b => b.OrderItemId, (first, second) => first).ToList();

            orderItemList = orderItemList.Select(c => { c.OrderStatus = orderStatus; return c; }).ToList();

            var generalModel = Mapper.Map<List<GeneralOrderViewModel>>(orderItemTemp1);

            calculationGeneralOrdersPrice(generalModel, order, payment);

            generalModel = generalModel.Select(c => { c.Currency = payment.Currency; return c; }).ToList();

            return generalModel;
        }

        private void calculationGeneralOrdersPrice(List<GeneralOrderViewModel> generalOrderList, Order order, Payment payment)
        {
            var couponItemList = _couponItemService.GetAll().Include(a => a.Coupon).AsEnumerable();
            var generalCouponOrderItem = _couponOrderItemService.GetAll();

            foreach (var orderItem in generalOrderList)
            {
                float price = 0;
                float finalPrice = 0;

                var oldOrderItem = _orderItemService.GetById(orderItem.OrderItemId);

                if (payment.Currency != orderItem.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(orderItem.Currency, payment.Currency);
                    if (currencyExchange != null)
                        price = orderItem.Price * currencyExchange.Rate;
                }
                else
                    price = orderItem.Price;

                if (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty)
                {
                    var priceDiscountRate = _priceDiscountService.GetById(orderItem.PriceDiscountId).Rate;
                    price = price - (price * priceDiscountRate) / 100;
                }

                finalPrice = price * orderItem.Quantity;

                var couponOrderItem = generalCouponOrderItem.Where(a => a.OrderItemId == orderItem.OrderItemId);
                if (couponOrderItem.Any())

                {
                    var couponList = couponItemList.Join(couponOrderItem, a => a.Id, b => b.CouponItemsId, (first, second) => new
                    {
                        OrderItemId = first.Id,
                        Coupon = first.Coupon,
                        Quantity = second.Quantity,
                    }).AsEnumerable();

                    if (couponList.Any())
                    {
                        bool isCashDelivery = couponList.Where(a => a.Coupon.CouponType == CouponType.InPersonPayment).Any();

                        if (!isCashDelivery)
                            oldOrderItem.OrderStatus = OrderStatus.Paid;
                        else
                            oldOrderItem.OrderStatus = OrderStatus.InPerson;

                        foreach (var coupon in couponList)
                        {
                            if (coupon.Coupon.IsPercentage)
                            {
                                if (coupon.Coupon.CouponType == CouponType.Discount)
                                    finalPrice = finalPrice - (price * (coupon.Coupon.Rate * coupon.Quantity)) / 100;
                                else
                                {
                                    float cashDeliveryAmount = (finalPrice * coupon.Coupon.Rate) / 100;
                                    finalPrice = finalPrice - cashDeliveryAmount;
                                }
                            }
                            else
                            {
                                if (coupon.Coupon.CouponType == CouponType.Discount)
                                {
                                    if (payment.Currency != coupon.Coupon.Currency)
                                    {
                                        var currencyExchange = _entityHelper.CurrencyExchange(coupon.Coupon.Currency, payment.Currency);
                                        if (currencyExchange != null)
                                        {
                                            float newRate = coupon.Coupon.Rate * currencyExchange.Rate;
                                            finalPrice = finalPrice - (newRate * coupon.Quantity);
                                        }
                                        else
                                            finalPrice = finalPrice - (coupon.Coupon.Rate * coupon.Quantity);
                                    }
                                    else
                                        finalPrice = finalPrice - (coupon.Coupon.Rate * coupon.Quantity);
                                }
                                else
                                {
                                    if (payment.Currency != coupon.Coupon.Currency)
                                    {
                                        var currencyExchange = _entityHelper.CurrencyExchange(coupon.Coupon.Currency, payment.Currency);
                                        if (currencyExchange != null)
                                        {
                                            float newRate = coupon.Coupon.Rate * currencyExchange.Rate;
                                            float cashDeliveryAmount = newRate;
                                            finalPrice = finalPrice - cashDeliveryAmount;
                                        }
                                        else
                                        {
                                            float cashDeliveryAmount = coupon.Coupon.Rate;
                                            finalPrice = finalPrice - cashDeliveryAmount;
                                        }
                                    }
                                    else
                                    {
                                        float cashDeliveryAmount = coupon.Coupon.Rate * coupon.Quantity;
                                        finalPrice = finalPrice - cashDeliveryAmount;
                                    }
                                }
                            }
                        }
                    }
                    else
                        oldOrderItem.OrderStatus = OrderStatus.Paid;
                }
                else
                    oldOrderItem.OrderStatus = OrderStatus.Paid;

                orderItem.Price = _entityHelper.ConvertFloatValueToTwoDigit(price);
                orderItem.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(finalPrice);
                orderItem.OrginalPrice = _entityHelper.ConvertFloatValueToTwoDigit(orderItem.OrginalPrice);
            }
        }

        private async Task addOrderConversationService(ICollection<OrderItem> orderItemList, Guid userId)
        {
            if (orderItemList.Any())
            {
                foreach (var orderItem in orderItemList)
                {
                    var existConversation = _conversationService.GetAll().Where(a => a.OrderItemId == orderItem.Id).FirstOrDefault();
                    if (existConversation == null)
                    {
                        var code = await setConversationCode();

                        var newConversation = new Conversation
                        {
                            Id = Guid.NewGuid(),
                            CreatorId = userId,
                            CreatedDate = DateTime.Now,
                            OrderItemId = orderItem.Id,
                            ProductUserId = orderItem.ProductUserId,
                            Code = code
                        };

                        _conversationService.Add(newConversation);
                    }
                }
            }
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
        #endregion
    }
}
