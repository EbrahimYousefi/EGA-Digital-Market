using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Threading.Tasks;
using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using Agrin2.Helper.UIHelper.List;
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
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.Resource.Resource.Customer.Sale.Payment;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Chat;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Sale;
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
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Sale
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
    public class OrderController : BaseController
    {
        private IUserService _userService;
        private IUserAddressService _userAddressService;
        private IUserBlockHistoryService _userBlockHistoryService;
        private IProductUserService _productUserService;
        private IPriceDiscountService _priceDiscountService;
        private IProductService _productService;
        private IProductKeyService _productKeyService;
        private IDocumentService _documentService;
        private IProductUserBlackListService _productUserBlackListService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private IOrderService _orderService;
        private IOrderItemService _orderItemService;
        private IOrderItemRefundService _orderItemRefundService;
        private ICommentService _commentService;
        private IPaymentService _paymentService;
        private ICouponService _couponService;
        private ICouponItemService _couponItemService;
        private ICouponOrderItemService _couponOrderItemService;
        private IProfitRangeService _profitRangeService;
        private IProfitRangeHistoryService _profitRangeHistoryService;
        private IWithdrawalHistoryService _withdrawalHistoryService;
        private IWithdrawalPaymentTypesService _withdrawalPaymentTypesService;
        private IWithdrawalOrderItemHistoryService _withdrawalOrderItemHistoryService;
        private IWithdrawalCostService _withdrawalCostService;
        private INotificationsService _notificationsService;
        private IClientIP _clientIP;
        private IEntityHelper _entityHelper;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderService;
        private IWalletUserAccountService _walletUserAccountService;
        private IUserHub _userHub;
        private IUnitOfWork _uow;

        private readonly IMemoryCache _cache;

        public OrderController(
            IUserService userService,
            IUserAddressService userAddressService,
            IUserBlockHistoryService userBlockHistoryService,
            IProductUserService productUserService,
            IPriceDiscountService priceDiscountService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IProductService productService,
            IProductKeyService productKeyService,
            IDocumentService documentService,
            IProductUserBlackListService productUserBlackListService,
            IOrderItemService orderItemService,
            IOrderItemRefundService orderItemRefundService,
            IOrderService orderService,
            ICommentService commentService,
            IPaymentService paymentService,
            ICouponItemService couponItemService,
            ICouponOrderItemService couponOrderItemService,
            ICouponService couponService,
            IProfitRangeService profitRangeService,
            IProfitRangeHistoryService profitRangeHistoryService,
            IWithdrawalHistoryService withdrawalHistoryService,
            IWithdrawalPaymentTypesService withdrawalPaymentTypesService,
            IWithdrawalCostService withdrawalCostService,
            IWithdrawalOrderItemHistoryService withdrawalOrderItemHistoryService,
            INotificationsService notificationsService,
            IClientIP clientIP,
            IEntityHelper entityHelper,
            IEmailSender emailSender,
            IViewRenderServices viewRenderService,
            IWalletUserAccountService walletUserAccountService,
            IUserHub userHub,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow,
            IMemoryCache cache) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _userAddressService = userAddressService;
            _userBlockHistoryService = userBlockHistoryService;
            _productUserService = productUserService;
            _priceDiscountService = priceDiscountService;
            _orderService = orderService;
            _orderItemService = orderItemService;
            _orderItemRefundService = orderItemRefundService;
            _commentService = commentService;
            _paymentService = paymentService;
            _couponService = couponService;
            _couponItemService = couponItemService;
            _couponOrderItemService = couponOrderItemService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _profitRangeHistoryService = profitRangeHistoryService;
            _productService = productService;
            _productKeyService = productKeyService;
            _documentService = documentService;
            _productUserBlackListService = productUserBlackListService;
            _profitRangeService = profitRangeService;
            _withdrawalHistoryService = withdrawalHistoryService;
            _withdrawalPaymentTypesService = withdrawalPaymentTypesService;
            _withdrawalCostService = withdrawalCostService;
            _withdrawalOrderItemHistoryService = withdrawalOrderItemHistoryService;
            _notificationsService = notificationsService;
            _clientIP = clientIP;
            _entityHelper = entityHelper;
            _emailSender = emailSender;
            _walletUserAccountService = walletUserAccountService;
            _viewRenderService = viewRenderService;
            _userHub = userHub;
            _uow = uow;
            _cache = cache;
        }

        #region Index
        public IActionResult Index(Guid? productUserId)
        {
            return View(model: productUserId);
        }

        public async Task<ActionResult> List(Guid? productUserId, int pageNumber = 1, string filterParameters = null, string textSearch = null)
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var orderItemList = _orderItemService.GetAll().Include(a => a.CouponOrderItems).Include(a => a.PriceDiscount).Include(a => a.ProductUser).Include(a => a.ProductUser.Product).Include(a => a.ProductUserPriceHistory).Include(a => a.Order).Include(a => a.Order.Payments).Include(a => a.Order.User).OrderByDescending(a => a.OrderItemNo).AsQueryable();
            if (productUserId != null && productUserId != Guid.Empty)
                orderItemList = orderItemList.Where(a => a.ProductUserId == productUserId);
            if (user.UserType == UserType.Seller)
                orderItemList = orderItemList.Where(a => a.ProductUser.UserId == user.Id);

            if (!string.IsNullOrEmpty(filterParameters))
                orderItemList = productUserOrdersFilter(filterParameters, orderItemList);

            var pagesCount = await getOrdersPagesCount(orderItemList);
            orderItemList = orderItemList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.OrderItemNo);

            var result = getProductUserOrderValues(orderItemList, user.UserType, pageNumber);

            var awroGridNuilder = new Agrin2GridBuilder<OrderViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private List<OrderViewModelList> getProductUserOrderValues(IQueryable<OrderItem> orderItemList, UserType userType, int pageNumber)
        {
            var result = new List<OrderViewModelList>();

            bool canRefund = false;
            if (userType == UserType.SubAdmin)
            {
                var userRoles = _entityHelper.GetUserRoles(CurrentUser.UserId);
                if (userRoles.Contains("/Admin/Order/Refund"))
                    canRefund = true;
            }

            foreach (var orderItem in orderItemList)
            {
                float price = 0;
                float finalPrice = 0;

                float cashDeliveryAmount = 0;
                float couponRateValue = 0;
                string couponCode = "N/A";
                bool hasCoupon = false;
                bool couponBySum = false;
                var couponCurrency = Currency.USD;

                var model = Mapper.Map<OrderViewModelList>(orderItem);
                model.Email = orderItem.Order.User.Email;
                model.CanRefund = canRefund;
                model.UserType = userType;
                model.PaymentType = orderItem.Order.Payments.FirstOrDefault().PaymentType;

                model.PaymentMethodCommission = orderItem.Order.CommissionAmount;

                model.Currency = orderItem.Order.Payments.FirstOrDefault().Currency;
                model.EnglishTitle = orderItem.ProductUser.Product.EnglishTitle;
                model.WithdrawalTime = orderItem.ProductUser.Product.WithdrawalTime;


                if (model.UserType == UserType.Seller)
                    model.SellerEmail = Resource.Resource.Admin.BaseResource.SoldByYou;
                else
                {
                    var seller = _userService.GetById(orderItem.ProductUser.UserId);
                    model.SellerEmail = seller.Email;
                }

                price = orderItem.ProductUserPriceHistory.Price;

                if (model.Currency != orderItem.ProductUserPriceHistory.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(orderItem.ProductUserPriceHistory.Currency, model.Currency);
                    if (currencyExchange != null)
                        price = price * currencyExchange.Rate;
                }

                if (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty)
                    price = price - (price * orderItem.PriceDiscount.Rate) / 100;

                finalPrice = price * orderItem.Quantity;

                finalPrice += orderItem.AdditionalPrice;

                if (orderItem.CouponOrderItems.Count() > 0)
                {
                    hasCoupon = true;

                    foreach (var couponOrder in orderItem.CouponOrderItems)
                    {
                        var couponId = _couponItemService.GetById(couponOrder.CouponItemsId).CouponId;
                        var coupon = _couponService.GetById(couponId);

                        couponCode = coupon.CouponCode;
                        couponCurrency = coupon.Currency;

                        if (coupon.IsPercentage)
                        {
                            couponRateValue = coupon.Rate;

                            if (coupon.CouponType == CouponType.InPersonPayment)
                                cashDeliveryAmount += (finalPrice * coupon.Rate) / 100;
                            finalPrice = finalPrice - (price * (coupon.Rate * couponOrder.Quantity)) / 100;
                        }
                        else
                        {
                            couponBySum = true;

                            if (model.Currency != coupon.Currency)
                            {
                                var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, model.Currency);
                                if (currencyExchange != null)
                                {
                                    float newRate = coupon.Rate * currencyExchange.Rate;

                                    couponRateValue = newRate;

                                    finalPrice = finalPrice - (newRate * couponOrder.Quantity);
                                    if (coupon.CouponType == CouponType.InPersonPayment)
                                        cashDeliveryAmount += newRate * couponOrder.Quantity;
                                }
                                else
                                {
                                    couponRateValue = coupon.Rate;

                                    finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);
                                    if (coupon.CouponType == CouponType.InPersonPayment)
                                        cashDeliveryAmount += coupon.Rate * couponOrder.Quantity;
                                }

                            }
                            else
                            {
                                couponRateValue = coupon.Rate;

                                finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);
                                if (coupon.CouponType == CouponType.InPersonPayment)
                                    cashDeliveryAmount += coupon.Rate * couponOrder.Quantity;
                            }
                        }
                    }
                }

                finalPrice = _entityHelper.ConvertFloatValueToTwoDigit(finalPrice);
                model.Price = finalPrice;
                model.BasePrice = _entityHelper.ConvertFloatValueToTwoDigit(price);
                model.RemainingPrice = _entityHelper.ConvertFloatValueToTwoDigit(cashDeliveryAmount);

                model.DiscountPriceValue = _entityHelper.ConvertFloatValueToTwoDigit(((price * model.Quantity) + orderItem.AdditionalPrice) - finalPrice);
                model.CouponCurrency = couponCurrency;
                model.CouponRateValue = couponRateValue;
                model.HasCoupon = hasCoupon;
                model.CouponCode = couponCode;
                model.CouponBySum = couponBySum;

                model.RemainingWithdrawalTime = (int)(model.WithdrawalTime - (DateTime.Now - model.OrderDate).TotalDays);

                if ((model.RemainingWithdrawalTime >= 0) && (model.OrderStatus == OrderStatus.Paid || (model.OrderStatus == OrderStatus.InPerson)) && model.OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal && model.IsNotSatisfy == false)
                {
                    if (model.RemainingWithdrawalTime > 0)
                        model.RemainingWithdrawalTimeValue = model.RemainingWithdrawalTime.ToString() + " day (s)";
                    if (model.RemainingWithdrawalTime == 0)
                    {
                        var withdrawalDate = model.OrderDate.AddDays(model.WithdrawalTime);

                        var hours = (int)(withdrawalDate - DateTime.Now).TotalHours;
                        var minutes = (int)(withdrawalDate - DateTime.Now).TotalMinutes;
                        var seconds = (int)(withdrawalDate - DateTime.Now).TotalSeconds;

                        if (hours > 0)
                            model.RemainingWithdrawalTimeValue = hours.ToString() + " hour (s)";
                        else if (minutes > 0 && hours <= 0)
                            model.RemainingWithdrawalTimeValue = minutes.ToString() + " minute (s)";
                        else if (seconds > 0 && minutes <= 0)
                            model.RemainingWithdrawalTimeValue = seconds.ToString() + " second (s)";
                        else
                            model.RemainingWithdrawalTimeValue = "Can withdrawal now!";
                    }
                }
                else if ((model.RemainingWithdrawalTime < 0) && (model.OrderStatus == OrderStatus.Paid || (model.OrderStatus == OrderStatus.InPerson)) && model.OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal && model.IsNotSatisfy == false)
                    model.RemainingWithdrawalTimeValue = Resource.Resource.Admin.BaseResource.CanWithdrawalNow;
                else if (((model.RemainingWithdrawalTime < 0) && (model.OrderStatus == OrderStatus.Paid || (model.OrderStatus == OrderStatus.InPerson))) && (model.OrderWithdrawalStatus == OrderWithdrawalStatus.WaitingForSpecificWithdrawal || model.OrderWithdrawalStatus == OrderWithdrawalStatus.WaitingForAllWithdrawal) && model.IsNotSatisfy == false)
                    model.RemainingWithdrawalTimeValue = Resource.Resource.Admin.BaseResource.Withdrawing;
                else if (((model.RemainingWithdrawalTime < 0) && (model.OrderStatus == OrderStatus.Paid || (model.OrderStatus == OrderStatus.InPerson))) && (model.OrderWithdrawalStatus == OrderWithdrawalStatus.Accepted) && model.IsNotSatisfy == false)
                    model.RemainingWithdrawalTimeValue = Resource.Resource.Admin.BaseResource.Withdrawn;
                else
                    model.RemainingWithdrawalTimeValue = "N/A";

                model.CommissionAmountValue = _entityHelper.ConvertFloatValueToTwoDigit((model.Price * model.PaymentMethodCommission) / 100);

                var profitRangeHistory = _profitRangeHistoryService.GetById(orderItem.ProfitRangeHistoryId);
                if (profitRangeHistory != null)
                {
                    var profitRange = _profitRangeService.GetById(profitRangeHistory.ProfitRangeId);
                    if (profitRange != null)
                    {
                        if (profitRange.IsPercentage)
                            model.WebSiteProfit = profitRangeHistory.Rate.ToString() + "%";
                        else
                        {
                            var profit = profitRangeHistory.Rate;

                            if (model.Currency != profitRange.Currency)
                            {
                                var currencyExchange = _entityHelper.CurrencyExchange(profitRange.Currency, model.Currency);
                                if (currencyExchange != null)
                                    profit = profit * currencyExchange.Rate;

                                profit = _entityHelper.ConvertFloatValueToTwoDigit(profit);
                                model.WebSiteProfit = profit.ToString() + " " + model.Currency;
                            }
                            else
                                model.WebSiteProfit = profitRangeHistory.Rate.ToString() + " " + model.Currency;
                        }
                    }
                    else
                        model.WebSiteProfit = "N/A";
                }
                else
                    model.WebSiteProfit = "N/A";

                result.Add(model);
            }

            return result;
        }

        private async Task<int> getOrdersPagesCount(IQueryable<OrderItem> orderItemList)
        {
            var newsCount = await orderItemList.CountAsync();
            var pagesCount = newsCount / ElementsCountPerPage + (newsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        private static IQueryable<OrderItem> productUserOrdersFilter(string filterParameters, IQueryable<OrderItem> result)
        {
            var filterModel = JsonConvert.DeserializeObject<OrderFilterViewModel>(filterParameters);

            //if (filterModel != null)
            //{
            //    if (!string.IsNullOrEmpty(filterModel.EnglishTitle))
            //        result = result.Where(c => c.EnglishTitle.ToLower().Contains(filterModel.EnglishTitle.ToLower())).ToList();
            //    if (filterModel.OrderOrderNo != null)
            //        result = result.Where(c => c.OrderItemNo.Equals(filterModel.OrderOrderNo)).ToList();
            //    if (!string.IsNullOrEmpty(filterModel.Email))
            //        result = result.Where(c => c.Email.ToLower().Contains(filterModel.Email.ToLower())).ToList();
            //    if (filterModel.FromCreateDate != null && filterModel.ToCreateDate == null)
            //        result = result.Where(c => c.OrderDate >= filterModel.FromCreateDate).ToList();
            //    if (filterModel.ToCreateDate != null && filterModel.FromCreateDate == null)
            //        result = result.Where(c => c.OrderDate <= filterModel.ToCreateDate).ToList();
            //    if (filterModel.ToCreateDate != null && filterModel.FromCreateDate != null)
            //        result = result.Where(c => c.OrderDate <= filterModel.ToCreateDate && c.OrderDate >= filterModel.FromCreateDate).ToList();
            //    if (!filterModel.OrderStatus.Equals(null))
            //        result = result.Where(a => a.OrderStatus == filterModel.OrderStatus).ToList();
            //    if (!filterModel.PaymentType.Equals(null))
            //        result = result.Where(a => a.PaymentType == filterModel.PaymentType).ToList();
            //    if (!filterModel.Currency.Equals(null))
            //        result = result.Where(a => a.Currency == filterModel.Currency).ToList();
            //    if (filterModel.FromPrice != null && filterModel.ToPrice == null)
            //        result = result.Where(c => c.Price >= filterModel.FromPrice).ToList();
            //    if (filterModel.ToPrice != null && filterModel.FromPrice == null)
            //        result = result.Where(c => c.Price <= filterModel.ToPrice).ToList();
            //    if (filterModel.ToPrice != null && filterModel.FromPrice != null)
            //        result = result.Where(c => c.Price <= filterModel.ToPrice && c.Price >= filterModel.FromPrice).ToList();
            //}

            return result;
        }

        private static List<OrderViewModelList> productUserOrdersTextFilter(string textSearch, List<OrderViewModelList> result)
        {
            result = result.Where(c => c.EnglishTitle.ToLower().Contains(textSearch.ToLower())
                                          || c.Email.ToLower().Contains(textSearch.ToLower())
                                          || c.SellerEmail.ToLower().Contains(textSearch.ToLower())
                                          || c.OrderItemNo.ToString().ToLower().Contains(textSearch.ToLower())
                                          || c.Price.ToString().ToLower().Contains(textSearch.ToLower())
                                          || c.PaymentType.ToString().ToLower().Contains(textSearch.ToLower())
                                          || c.CouponCode.ToString().ToLower().Contains(textSearch.ToLower())).ToList();
            return result;
        }
        #endregion

        #region Filter
        public IActionResult Filter()
        {
            var model = new OrderFilterViewModel();
            loadPaymentType(model);
            loadPaymentStatus(model);
            loadCurrency(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Filter(OrderFilterViewModel model)
        {
            var result = JsonConvert.SerializeObject(model);
            return Json(new { success = true, result });
        }

        private void loadPaymentType(OrderFilterViewModel model)
        {
            model.PaymentTypeList = ListHelper.GetEnumItems<PaymentType>(withSelecteItems: true);
        }

        private void loadPaymentStatus(OrderFilterViewModel model)
        {
            model.OrderStatusList = ListHelper.GetEnumItems<OrderStatus>(withSelecteItems: true);
        }

        private void loadCurrency(OrderFilterViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }
        #endregion

        #region Annual Profit
        public IActionResult AnnualProfit()
        {
            var model = new AnnualProfitViewModel();
            var order = _orderItemService.GetAll().OrderBy(a => a.CreatedDate);
            if (order.Any())
            {
                model.FromCreateDate = order.FirstOrDefault().CreatedDate;
                model.ToCreateDate = order.LastOrDefault().CreatedDate.AddDays(1);
            }
            else
            {
                model.FromCreateDate = DateTime.Now;
                model.ToCreateDate = DateTime.Now;
            }
            model.Currency = Currency.USD;
            model.UserType = _userService.GetById(CurrentUser.UserId).UserType;
            loadAnnualProfitCurrency(model);
            calculationAnnualProfit(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult AnnualProfit(AnnualProfitViewModel model)
        {
            if (ModelState.IsValid)
            {
                calculationAnnualProfit(model);
                var filterModel = new OrderFilterViewModel()
                {
                    FromCreateDate = model.FromCreateDate,
                    ToCreateDate = model.ToCreateDate
                };
                var result = JsonConvert.SerializeObject(filterModel);
                return Json(new { success = true, model, result });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void calculationAnnualProfit(AnnualProfitViewModel model)
        {
            var orderItemList = (model.UserType == UserType.Admin || model.UserType == UserType.SubAdmin) ? _orderItemService.GetAll().Include(a => a.ProductUser).Where(a => a.CreatedDate >= model.FromCreateDate && a.CreatedDate <= model.ToCreateDate) : _orderItemService.GetAll().Include(a => a.ProductUser).Where(a => a.ProductUser.UserId == CurrentUser.UserId && a.CreatedDate >= model.FromCreateDate && a.CreatedDate <= model.ToCreateDate);
            if (orderItemList.Any())
            {
                float totalSales = 0;
                float sellerProfit = 0;
                float availableWithdrawals = 0;
                float sellerDebt = 0;
                foreach (var orderItem in orderItemList)
                {
                    if (orderItem.OrderStatus == OrderStatus.Paid || orderItem.OrderStatus == OrderStatus.InPerson)
                        calculationProfitDetail(model, ref totalSales, ref sellerProfit, ref availableWithdrawals, orderItem);
                    else if (orderItem.OrderStatus == OrderStatus.Refunded && orderItem.OrderWithdrawalStatus == OrderWithdrawalStatus.Accepted)
                    {
                        sellerDebt = calculationSellerDebt(model, sellerDebt, orderItem);
                        model.IsWithdrawalRefunded = true;
                    }
                }

                model.SiteProfit = _entityHelper.ConvertFloatValueToTwoDigit(totalSales - sellerProfit);
                model.TotalSale = _entityHelper.ConvertFloatValueToTwoDigit(totalSales);
                model.SellerProfit = _entityHelper.ConvertFloatValueToTwoDigit(sellerProfit);

                float refundFee = calculationSellersReunded(model.Currency, orderItemList);

                model.SellerRefundFee = _entityHelper.ConvertFloatValueToTwoDigit(refundFee);
                model.SellerDebt = _entityHelper.ConvertFloatValueToTwoDigit(sellerDebt + refundFee);

                float newAvailableWithdrawalsCost = calculationWithdrawalsCost(orderItemList.Where(a => a.OrderStatus == OrderStatus.InPerson && a.OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal && a.IsNotSatisfy == false), availableWithdrawals, model.Currency);
                model.AllAvailableWithdrawals = newAvailableWithdrawalsCost;

                calculationWithdrawalsHistory(model);
                model.AllAvailableWithdrawals = _entityHelper.ConvertFloatValueToTwoDigit(model.AllAvailableWithdrawals);

                if (model.AllAvailableWithdrawals <= 0)
                    model.AllAvailableWithdrawals = 0;
            }
        }

        private float calculationWithdrawalsCost(IEnumerable<OrderItem> orderItems, float availableWithdrawals, Currency currency)
        {
            float newAvailableWithdrawalsCost = 0;

            var couponItemList = _couponItemService.GetAll().Include(a => a.Coupon).Where(a => a.Coupon.CouponType == CouponType.InPersonPayment).AsEnumerable();

            var generalCouponOrderItem = _couponOrderItemService.GetAll();

            foreach (var orderItem in orderItems)
            {
                var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == orderItem.ProductUserId).FirstOrDefault();

                if (productUser.Product.WithdrawalTime <= (DateTime.Now - orderItem.CreatedDate).TotalDays)
                {

                    float price = 0;

                    var productUserPrice = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);

                    var payment = _paymentService.GetAll().Where(a => a.OrderId == orderItem.OrderId).FirstOrDefault();

                    if (payment.Currency != currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(currency, payment.Currency);
                        if (currencyExchange != null)
                            price = productUserPrice.Price * currencyExchange.Rate;
                    }
                    else
                        price = productUserPrice.Price;

                    if (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty)
                    {
                        var priceDiscountRate = _priceDiscountService.GetById((Guid)orderItem.PriceDiscountId).Rate;
                        price = price - (price * priceDiscountRate) / 100;
                    }

                    price = price * orderItem.Quantity;
                    price = price + setAdditionalPriceCurrency(payment.Currency, orderItem, orderItem.AdditionalPrice);

                    var couponOrderItem = generalCouponOrderItem.Where(a => a.OrderItemId == orderItem.Id);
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
                            foreach (var coupon in couponList)
                            {
                                if (coupon.Coupon.IsPercentage)
                                {
                                    if (coupon.Coupon.CouponType == CouponType.InPersonPayment)
                                        newAvailableWithdrawalsCost += (price * coupon.Coupon.Rate) / 100;
                                }
                                else
                                {
                                    if (coupon.Coupon.CouponType == CouponType.InPersonPayment)
                                    {
                                        if (payment.Currency != coupon.Coupon.Currency)
                                        {
                                            var currencyExchange = _entityHelper.CurrencyExchange(coupon.Coupon.Currency, payment.Currency);
                                            if (currencyExchange != null)
                                            {
                                                float newRate = coupon.Coupon.Rate * currencyExchange.Rate;
                                                newAvailableWithdrawalsCost += newRate;
                                            }
                                            else
                                                newAvailableWithdrawalsCost += coupon.Coupon.Rate;
                                        }
                                        else
                                            newAvailableWithdrawalsCost += coupon.Coupon.Rate * coupon.Quantity;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return availableWithdrawals - newAvailableWithdrawalsCost;
        }

        private void calculationWithdrawalsHistory(AnnualProfitViewModel model)
        {
            float totalDebtPaid = 0;
            float waitingWithdrawal = 0;
            var user = _userService.GetById(CurrentUser.UserId);
            var withdrawalsHistoryList = _withdrawalHistoryService.GetAll().Where(a => a.WithdrawalStatus != WithdrawalStatus.Rejected);
            if (user.UserType == UserType.Seller)
                withdrawalsHistoryList = withdrawalsHistoryList.Where(a => a.UserId == user.Id);

            if (withdrawalsHistoryList.Any())
            {
                foreach (var withdrawalItem in withdrawalsHistoryList)
                {
                    if (withdrawalItem.Currency != model.Currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(withdrawalItem.Currency, model.Currency);
                        if (currencyExchange != null)
                        {
                            float exchangewithdrawalItemAmount = withdrawalItem.Amount * currencyExchange.Rate;

                            float exchangewithdrawalItemCost = 0;
                            if (withdrawalItem.WithdrawalCost != 0)
                                exchangewithdrawalItemCost = (float)(withdrawalItem.WithdrawalCost * currencyExchange.Rate);

                            float exchangewithdrawalItemReciveDebt = 0;
                            if (withdrawalItem.ReceiveDebt != null && withdrawalItem.ReceiveDebt != 0)
                                exchangewithdrawalItemReciveDebt = (float)(withdrawalItem.ReceiveDebt * currencyExchange.Rate);

                            if (withdrawalItem.WithdrawalStatus == WithdrawalStatus.Accepted)
                            {
                                model.TotalWithdrawalsPrevious += exchangewithdrawalItemAmount - exchangewithdrawalItemCost;
                                model.TotalWithdrawalsPreviousCost += exchangewithdrawalItemCost;
                                totalDebtPaid += exchangewithdrawalItemReciveDebt;
                            }
                            else if (withdrawalItem.WithdrawalStatus == WithdrawalStatus.Waiting)
                            {
                                waitingWithdrawal += exchangewithdrawalItemAmount;
                                totalDebtPaid += exchangewithdrawalItemReciveDebt;
                            }
                        }
                    }
                    else
                    {
                        if (withdrawalItem.WithdrawalStatus == WithdrawalStatus.Accepted)
                        {
                            model.TotalWithdrawalsPrevious += (float)(withdrawalItem.Amount - withdrawalItem.WithdrawalCost);
                            model.TotalWithdrawalsPreviousCost += (float)(withdrawalItem.WithdrawalCost);
                            if (withdrawalItem.ReceiveDebt != null && withdrawalItem.ReceiveDebt != 0)
                                totalDebtPaid += (float)withdrawalItem.ReceiveDebt;
                        }
                        else if (withdrawalItem.WithdrawalStatus == WithdrawalStatus.Waiting)
                        {
                            waitingWithdrawal += withdrawalItem.Amount;
                            totalDebtPaid += (float)withdrawalItem.ReceiveDebt;
                        }
                    }
                }

                model.SellerDebt = model.SellerDebt - totalDebtPaid;
                if (model.SellerDebt < 0)
                    model.SellerDebt = 0;
            }

            model.SellerDebt = _entityHelper.ConvertFloatValueToTwoDigit(model.SellerDebt);
            model.WaitingWithdrawalConfirmation = _entityHelper.ConvertFloatValueToTwoDigit(waitingWithdrawal);
            model.AllAvailableWithdrawals = _entityHelper.ConvertFloatValueToTwoDigit(model.AllAvailableWithdrawals - model.SellerDebt);
            model.TotalWithdrawalsPreviousCost = _entityHelper.ConvertFloatValueToTwoDigit(model.TotalWithdrawalsPreviousCost);
            model.TotalWithdrawalsPrevious = _entityHelper.ConvertFloatValueToTwoDigit(model.TotalWithdrawalsPrevious);
        }

        private void calculationProfitDetail(AnnualProfitViewModel model, ref float totalSales, ref float sellerProfit, ref float availableWithdrawals, OrderItem orderItem)
        {
            var productUserPrice = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);
            var profitRangeHistory = _profitRangeHistoryService.GetAll().Include(a => a.ProfitRange).Where(a => a.Id == orderItem.ProfitRangeHistoryId).FirstOrDefault();
            float price = productUserPrice.Price;
            float orginalPrice = price;
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == productUserPrice.ProductUserId).FirstOrDefault();
            price = setPriceCurrency(model.Currency, orderItem, productUserPrice, price);
            price = price * orderItem.Quantity;
            price = price + setAdditionalPriceCurrency(model.Currency, orderItem, orderItem.AdditionalPrice);
            price = setPriceDiscount(orderItem, price);
            float sellerPrice = price;
            price = setTotalPriceCouponItem(orderItem, price, orginalPrice, model.Currency);
            totalSales += price;

            if (model.UserType == UserType.Seller)
                sellerPrice = setSellrPriceCouponItem(orderItem, sellerPrice, orginalPrice, model.UserType, false, model.Currency);
            else
                sellerPrice = setSellrPriceCouponItem(orderItem, price, orginalPrice, model.UserType, false, model.Currency);

            if ((sellerPrice < (orginalPrice * orderItem.Quantity)) || (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty) || (orderItem.AdditionalPrice != 0))
                sellerPrice = checkProductProfitRange(sellerPrice, model.Currency, profitRangeHistory, true);
            else
                sellerPrice = checkProductProfitRange(sellerPrice, model.Currency, profitRangeHistory, false);

            if (orderItem.OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal && orderItem.IsNotSatisfy == false && productUser.Product.WithdrawalTime <= (DateTime.Now - orderItem.CreatedDate).TotalDays)
            {
                availableWithdrawals += sellerPrice;
                model.AllOrderItemWithdrawalsList.Add(orderItem.Id);
            }

            sellerProfit += sellerPrice;
        }

        private float calculationSellerDebt(AnnualProfitViewModel model, float sellerDebt, OrderItem orderItem)
        {
            var productUserPrice = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);
            var profitRangeHistory = _profitRangeHistoryService.GetAll().Include(a => a.ProfitRange).Where(a => a.Id == orderItem.ProfitRangeHistoryId).FirstOrDefault();
            float withdrawalCost = 0;
            float price = productUserPrice.Price;
            float orginalPrice = price;
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == productUserPrice.ProductUserId).FirstOrDefault();
            price = setPriceCurrency(model.Currency, orderItem, productUserPrice, price);
            price = price * orderItem.Quantity;
            price = price + setAdditionalPriceCurrency(model.Currency, orderItem, orderItem.AdditionalPrice);
            price = setPriceDiscount(orderItem, price);
            float sellerPrice = price;
            price = setTotalPriceCouponItem(orderItem, price, orginalPrice, model.Currency);

            if (model.UserType == UserType.Seller)
                sellerPrice = setSellrPriceCouponItem(orderItem, sellerPrice, orginalPrice, model.UserType, false, model.Currency);
            else
                sellerPrice = setSellrPriceCouponItem(orderItem, price, orginalPrice, model.UserType, false, model.Currency);

            if ((sellerPrice < (orginalPrice * orderItem.Quantity)) || (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty) || (orderItem.AdditionalPrice != 0))
                sellerPrice = checkProductProfitRange(sellerPrice, model.Currency, profitRangeHistory, true);
            else
                sellerPrice = checkProductProfitRange(sellerPrice, model.Currency, profitRangeHistory, false);

            sellerDebt += sellerPrice;
            var withDrawalHistory = _withdrawalHistoryService.GetAll().Where(a => a.OrderItemId == orderItem.Id).FirstOrDefault();
            if (withDrawalHistory != null)
            {
                if (model.Currency != withDrawalHistory.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(withDrawalHistory.Currency, model.Currency);
                    if (currencyExchange != null)
                        withdrawalCost = (float)(withDrawalHistory.WithdrawalCost * currencyExchange.Rate);
                    sellerDebt = sellerDebt - withdrawalCost;
                }
                else
                    sellerDebt = (float)(sellerDebt - withDrawalHistory.WithdrawalCost);
            }

            float cashDeliveryAmount = calculateSingleOrderInPersonCoupon(orderItem, model.Currency, orginalPrice);
            sellerDebt -= cashDeliveryAmount;

            return sellerDebt;
        }

        private float calculationSellersReunded(Currency currency, IEnumerable<OrderItem> orderItems)
        {
            float totalRefundFee = 0;
            var refundedList = _orderItemRefundService.GetAll().Where(a => a.RefundStatus == RefundStatus.Refunded).AsEnumerable();
            refundedList = refundedList.Join(orderItems, a => a.OrderItemId, b => b.Id, (first, second) => first).AsEnumerable();
            if (refundedList.Any())
            {
                foreach (var refundItem in refundedList)
                {
                    float refundFee = (float)refundItem.RefundFee;
                    if (refundItem.Currency != currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange((Currency)refundItem.Currency, currency);
                        if (currencyExchange != null)
                            refundFee = refundFee * currencyExchange.Rate;
                    }
                    totalRefundFee += refundFee;
                    refundFee = 0;
                }
            }

            return totalRefundFee;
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

        private float setSellrPriceCouponItem(OrderItem orderItem, float price, float orginalPrice, UserType userType, bool forWithdrawal, Currency currency)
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
                        if (!forWithdrawal)
                        {
                            if (userType == UserType.Seller)
                            {
                                if (coupon.UserId == CurrentUser.UserId)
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
                            else
                            {
                                if (coupon.UserId != orderItem.ProductUser.UserId)
                                {
                                    if (coupon.IsPercentage)
                                        price = price + (orginalPrice * (coupon.Rate * couponOrder.Quantity)) / 100;
                                    else
                                    {
                                        if (currency != coupon.Currency)
                                        {
                                            var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                                            if (currencyExchange != null)
                                            {
                                                float newRate = coupon.Rate * currencyExchange.Rate;
                                                price = price + (newRate * couponOrder.Quantity);
                                            }
                                            else
                                                price = price + (coupon.Rate * couponOrder.Quantity);
                                        }
                                        else
                                            price = price + (coupon.Rate * couponOrder.Quantity);
                                    }
                                }
                            }
                        }
                        else if (forWithdrawal)
                        {
                            if (coupon.UserId != CurrentUser.UserId)
                            {
                                if (coupon.IsPercentage)
                                    price = price + (orginalPrice * (coupon.Rate * couponOrder.Quantity)) / 100;
                                else
                                {
                                    if (currency != coupon.Currency)
                                    {
                                        var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                                        if (currencyExchange != null)
                                        {
                                            float newRate = coupon.Rate * currencyExchange.Rate;
                                            price = price + (newRate * couponOrder.Quantity);
                                        }
                                        else
                                            price = price + (coupon.Rate * couponOrder.Quantity);
                                    }
                                    else
                                        price = price + (coupon.Rate * couponOrder.Quantity);
                                }
                            }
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
                        price = price / (1 + (profitRangeHistory.Rate / 100));
                }
                else
                    price = price / (1 + (profitRangeHistory.Rate / 100));
            }

            return price;
        }

        private void loadAnnualProfitCurrency(AnnualProfitViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }

        private float calculateSingleOrderInPersonCoupon(OrderItem orderItem, Currency currency, float finalPrice)
        {
            float cashDeliveryAmount = 0;

            var couponOrderItem = _couponOrderItemService.GetAll().Where(a => a.OrderItemId == orderItem.Id);
            if (couponOrderItem.Any())
            {
                foreach (var couponOrder in couponOrderItem)
                {
                    var couponId = _couponItemService.GetById(couponOrder.CouponItemsId).CouponId;
                    var coupon = _couponService.GetById(couponId);
                    if (coupon.CouponType == CouponType.InPersonPayment)
                    {
                        if (coupon.IsPercentage)
                            cashDeliveryAmount += (finalPrice * coupon.Rate) / 100;
                        else
                        {
                            if (currency != coupon.Currency)
                            {
                                var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                                if (currencyExchange != null)
                                {
                                    float newRate = coupon.Rate * currencyExchange.Rate;
                                    cashDeliveryAmount += newRate * couponOrder.Quantity;
                                }
                                else
                                    cashDeliveryAmount += coupon.Rate * couponOrder.Quantity;
                            }
                            else
                                cashDeliveryAmount += coupon.Rate * couponOrder.Quantity;
                        }
                    }
                }
            }

            return cashDeliveryAmount;
        }
        #endregion

        #region Refund
        public IActionResult Refund(Guid id)
        {
            var existOrderItemRefund = _orderItemRefundService.GetAll().Where(a => a.OrderItemId == id).FirstOrDefault();
            if (existOrderItemRefund != null)
                return Json(new { success = false, message = OrderResource.RefundRequsetSent });

            var orderItem = _orderItemService.GetById(id);
            var order = _orderService.GetById(orderItem.OrderId);

            var orderItemRefund = new OrderItemRefund
            {
                Id = Guid.NewGuid(),
                OrderItemId = id,
                UserId = order.UserId,
                RefundStatus = RefundStatus.Waiting,
                CreatedDate = DateTime.Now
            };
            _orderItemRefundService.Add(orderItemRefund);
            sendRefundRequsetNotification(order.UserId, orderItem.OrderItemNo, orderItemRefund.Id);
            sendRefundRequsetEmail(order.UserId);
            _uow.Save();
            return Json(new { success = true, message = OrderResource.SentRefundRequest });
        }

        private void sendRefundRequsetNotification(Guid customerId, int orderItemNumber, Guid orderItemId)
        {
            var model = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = customerId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.CustomerRefundOrderTitle, orderItemNumber.ToString()),
                Message = String.Format(NotificationMessageResource.CustomerRefundOrderMessage, orderItemNumber.ToString()),
                NotificationType = NotificationType.Typical,
                EntityType = EntityType.CustomerRefundList,
                RelatedId = orderItemId,
            };
            _notificationsService.SendNotification(model);
        }

        private void sendRefundRequsetEmail(Guid customerId)
        {
            var user = _userService.GetById(customerId);
            var callBackUrl = Url.Action("RefundList", "Order", values: new { Area = "Customer" }, protocol: Request.Scheme);
            var model = new RefundRequestEmailViewModel
            {
                Name = user.UserName,
                RefundHistoryPageLink = callBackUrl
            };

            var viewHtml = _viewRenderService.RenderToStringAsync("RefundRequestEmail", model);
            _emailSender.SendEmailAsync(user.Email, "Refund of purchased product has been requested", viewHtml.Result, null);
        }

        public IActionResult RefundList()
        {
            return View();
        }

        public async Task<ActionResult> GetRefundList(int pageNumber = 1, string filterParameters = null)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                if (user.UserType == UserType.Admin || user.UserType == UserType.SubAdmin)
                {
                    var orderItemRefundList = _orderItemRefundService.GetAll().Include(a => a.OrderItem).Include(a => a.User).OrderByDescending(a => a.CreatedDate).AsQueryable();
                    var pagesCount = getOrdersItemRefundPagesCount(orderItemRefundList);
                    orderItemRefundList = orderItemRefundList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
                    var result = new List<AdminRefundViewModelList>();
                    getOrderItemRefundValues(orderItemRefundList, result);
                    if (!string.IsNullOrEmpty(filterParameters))
                    {
                        result = refundFilter(filterParameters, result);
                    }
                    var awroGridNuilder = new Agrin2GridBuilder<AdminRefundViewModelList>(result, ElementsCountPerPage, pageNumber);
                    var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
                    return Json(new { dataSource, pagesCount });
                }
                else
                {
                    var orderItemRefundList = _orderItemRefundService.GetAll().Include(a => a.User).Include(a => a.OrderItem.ProductUser).Where(a => a.OrderItem.ProductUser.UserId == CurrentUser.UserId).OrderByDescending(a => a.CreatedDate).AsQueryable();
                    var pagesCount = getOrdersItemRefundPagesCount(orderItemRefundList);
                    orderItemRefundList = orderItemRefundList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
                    var result = new List<AdminRefundViewModelList>();
                    getOrderItemRefundValues(orderItemRefundList, result);
                    if (!string.IsNullOrEmpty(filterParameters))
                    {
                        result = refundFilter(filterParameters, result);
                    }
                    var awroGridNuilder = new Agrin2GridBuilder<AdminRefundViewModelList>(result, ElementsCountPerPage, pageNumber);
                    var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
                    return Json(new { dataSource, pagesCount });
                }
            }
            else
                return Json(new { success = false });
        }

        private static List<AdminRefundViewModelList> refundFilter(string filterParameters, List<AdminRefundViewModelList> result)
        {
            result = result.Where(c => c.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.EnglishTitle.ToLower().Contains(filterParameters.ToLower())
                                          || c.UserEmail.ToString().ToLower().Contains(filterParameters.ToLower())
                                          || c.OrderItemOrderItemNo.ToString().ToLower().Contains(filterParameters.ToLower())
                                          || c.RefundStatus.ToString().ToLower().Contains(filterParameters.ToLower())).ToList();
            return result;
        }

        private int getOrdersItemRefundPagesCount(IQueryable<OrderItemRefund> models)
        {
            var tagsCount = models.Count();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        private void getOrderItemRefundValues(IQueryable<OrderItemRefund> orderItemRefundList, List<AdminRefundViewModelList> result)
        {
            foreach (var orderItemRefund in orderItemRefundList)
            {
                var model = Mapper.Map<AdminRefundViewModelList>(orderItemRefund);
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

            model.Price = _entityHelper.ConvertFloatValueToTwoDigit(finalPrice);
        }

        public IActionResult AcceptRefund(Guid id)
        {
            var model = new AcceptRefundViewModel();
            model.Id = id;
            loadCurrency(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult AcceptRefund(AcceptRefundViewModel model)
        {
            if (ModelState.IsValid)
            {
                var orderItemRefund = _orderItemRefundService.GetById(model.Id);
                if (orderItemRefund != null)
                {
                    if (orderItemRefund.RefundStatus != RefundStatus.InProgress)
                        return Json(new { success = false, message = OrderResource.InvalidRefund });

                    orderItemRefund.RefundStatus = RefundStatus.Refunded;
                    orderItemRefund.Currency = (Currency)model.Currency;
                    orderItemRefund.RefundFee = model.RefundFee;
                    var orderItem = _orderItemService.GetById(orderItemRefund.OrderItemId);
                    if (orderItem != null)
                    {
                        orderItem.OrderStatus = OrderStatus.Refunded;

                        var order = _orderService.GetById(orderItem.OrderId);
                        if (order != null)
                        {
                            var orderUser = _userService.GetById(order.UserId);
                            if (orderUser != null && orderUser.IsVerified == false)
                            {
                                paymentUpdateProductUser(orderItem);
                                paymentUpdateProductKey(orderItem);
                            }
                        }
                    }

                    var payment = _paymentService.GetAll().Where(a => a.OrderId == orderItem.OrderId).FirstOrDefault();

                    Guid sellerId = _productUserService.GetById(orderItem.ProductUserId).UserId;
                    deledteAllComment(orderItem);
                    sendRefundAcceptNotification(orderItemRefund.UserId, sellerId, orderItem.OrderItemNo, (float)model.RefundFee, (Currency)model.Currency, model.Id);
                    var refundModel = new RefundAcceptEmailViewModel();
                    setRefundAcceptEmailModelValue(orderItemRefund, orderItem, refundModel);
                    sendRefundAcceptEmail(refundModel);

                    if (payment != null && payment.PaymentType == PaymentType.Wallet)
                        addAmountToWalletBalance(orderItemRefund.UserId, refundModel.Total, refundModel.Currency);

                    _uow.Save();
                    return Json(new { success = true, message = OrderResource.RefundAcceptSuccessfully });
                }
                return Json(new { success = false, message = OrderResource.InvalidRefund });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void paymentUpdateProductUser(OrderItem orderItem)
        {
            var productUser = _productUserService.GetById(orderItem.ProductUserId);
            if (productUser != null && (productUser.IsUnlimited == false || productUser.IsUnlimited == null))
                productUser.Stock = productUser.Stock + orderItem.Quantity;
        }

        private void paymentUpdateProductKey(OrderItem orderItem)
        {
            if (orderItem.ProductKeyId != null && orderItem.ProductKeyId != Guid.Empty)
            {
                var productKey = _productKeyService.GetById((Guid)orderItem.ProductKeyId);
                if (productKey != null)
                    productKey.IsExpired = false;

                orderItem.ProductKeyId = null;
            }
        }

        private void deledteAllComment(OrderItem orderItem)
        {
            var commemt = _commentService.GetAll().Where(a => a.OrderItemId == orderItem.Id);
            if (commemt.Any())
            {
                foreach (var commentItem in commemt)
                {
                    _commentService.Delete(commentItem);
                }
            }
        }

        private void loadCurrency(AcceptRefundViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }

        private void sendRefundAcceptNotification(Guid customerId, Guid sellerId, int orderItemNumber, float refundFeeCost, Currency currency, Guid refundItemId)
        {
            var customerNotification = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = customerId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.CustomerAcceptReturnRequestTitle, orderItemNumber.ToString()),
                Message = String.Format(NotificationMessageResource.CustomerAcceptReturnRequestMessage, orderItemNumber.ToString()),
                NotificationType = NotificationType.Typical,
                EntityType = EntityType.CustomerRefundList,
                RelatedId = refundItemId,
            };
            _notificationsService.SendNotification(customerNotification);

            var sellerNotification = new SendNotificationViewModel
            {
                Id = Guid.NewGuid(),
                From = CurrentUser.UserId,
                To = sellerId,
                Date = DateTime.UtcNow,
                Title = String.Format(NotificationMessageResource.SellerRefundProductTitle, orderItemNumber.ToString()),
                Message = String.Format(NotificationMessageResource.SellerRefundProductMessage, orderItemNumber.ToString(), refundFeeCost, currency),
                NotificationType = NotificationType.AdminMessage,
                EntityType = EntityType.RefundList,
                RelatedId = refundItemId,
            };
            _notificationsService.SendNotification(sellerNotification);
        }

        private void setRefundAcceptEmailModelValue(OrderItemRefund orderItemRefund, OrderItem orderItem, RefundAcceptEmailViewModel model)
        {
            loadRefundAcceptListOfModel(orderItemRefund, orderItem, model);
            loadRefundAcceptModelPrice(orderItem, model);
        }

        private void loadRefundAcceptListOfModel(OrderItemRefund orderItemRefund, OrderItem orderItem, RefundAcceptEmailViewModel model)
        {
            var customer = _userService.GetById(orderItemRefund.UserId);
            model.PaymentType = _paymentService.GetAll().Where(a => a.OrderId == orderItem.OrderId).FirstOrDefault().PaymentType;
            model.Currency = _paymentService.GetAll().Where(a => a.OrderId == orderItem.OrderId).FirstOrDefault().Currency;
            model.OrderItemNo = orderItem.OrderItemNo;
            model.UserEmail = customer.Email;
            model.UserName = customer.UserName;
            model.Date = orderItemRefund.CreatedDate;
            var callBackUrl = Url.Action("RefundList", "Order", values: new { Area = "Customer" }, protocol: Request.Scheme);
            model.RefundHistoryPageLink = callBackUrl;
            model.PaymentMethodNumber = orderItemRefund.PaymentMethodNumber;
        }

        private void loadRefundAcceptModelPrice(OrderItem orderItem, RefundAcceptEmailViewModel model)
        {
            float price = 0;
            float finalPrice = 0;
            float cashDeliveryAmount = 0;

            var productUserPrice = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == productUserPrice.ProductUserId).FirstOrDefault();
            price = productUserPrice.Price;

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

            model.OrderRefund.Price = _entityHelper.ConvertFloatValueToTwoDigit(price);
            model.OrderRefund.Quantity = orderItem.Quantity;
            model.OrderRefund.ProductTitle = productUser.Product.EnglishTitle;
            model.OrderRefund.SellerUserName = _userService.GetById(productUser.UserId).EnglishName;
            model.Total = _entityHelper.ConvertFloatValueToTwoDigit(finalPrice);
        }

        private void sendRefundAcceptEmail(RefundAcceptEmailViewModel model)
        {
            var viewHtml = _viewRenderService.RenderToStringAsync("RefundAcceptEmail", model);
            _emailSender.SendEmailAsync(model.UserEmail, "Refund of purchased product has been done", viewHtml.Result, null);
        }

        private void addAmountToWalletBalance(Guid userId, float amount, Currency currency)
        {
            if (currency != Currency.USD)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.USD);
                if (currencyExchange != null)
                    amount = amount * currencyExchange.Rate;
            }

            var walletUserAccount = _walletUserAccountService.GetAll().Where(a => a.UserId == userId).FirstOrDefault();
            if (walletUserAccount != null)
                walletUserAccount.CurrentAmount = walletUserAccount.CurrentAmount + amount;
        }

        [HttpPost]
        public IActionResult AcceptVerificationRefundRequest(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                user.IsVerified = false;
                user.VerificationStatus = VerificationStatus.Waiting;
                var waitingOrderItemList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == user.Id && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson) && a.Order.NeedToVerification == true);
                if (waitingOrderItemList.Any())
                {
                    int counter = 0;

                    foreach (var orderItem in waitingOrderItemList)
                    {
                        var existOrderItemRefund = _orderItemRefundService.GetAll().Where(a => a.OrderItemId == orderItem.Id).FirstOrDefault();
                        if (existOrderItemRefund == null)
                        {
                            counter++;

                            var orderItemRefund = new OrderItemRefund
                            {
                                Id = Guid.NewGuid(),
                                OrderItemId = orderItem.Id,
                                UserId = user.Id,
                                RefundStatus = RefundStatus.Waiting,
                                CreatedDate = DateTime.Now
                            };

                            _orderItemRefundService.Add(orderItemRefund);

                            sendRefundRequsetNotification(user.Id, orderItem.OrderItemNo, orderItemRefund.Id);
                            sendRefundRequsetEmail(user.Id);
                        }

                        _uow.Save();
                    }

                    if (counter == 0)
                        return Json(new { success = false, message = OrderResource.RefundRequsetSent });
                }
                return Json(new { success = true, message = OrderResource.SentRefundRequest });
            }
            else
                return Json(new { success = false, message = UserResource.InvalidUser });
        }

        [HttpPost]
        public IActionResult RejectVerificationRefundRequest(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                user.IsVerified = false;
                user.VerificationStatus = VerificationStatus.Waiting;
                _uow.Save();
                return Json(new { success = true, message = UserResource.RequsestReject });
            }
            else
                return Json(new { success = false, message = UserResource.InvalidUser });
        }

        public IActionResult RequestToRefund()
        {
            return View();
        }

        public async Task<ActionResult> RequestToRefundList(int pageNumber = 1, string filterParameters = null)
        {
            var userRefundList = _userService.GetAll().Where(a => a.IsVerified == false && a.VerificationStatus == VerificationStatus.RequestToRefund);

            if (!string.IsNullOrEmpty(filterParameters))
                userRefundList = userFilter(filterParameters, userRefundList);

            var pagesCount = await getPagesCount(userRefundList);

            userRefundList = userRefundList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);

            var result = Mapper.Map<List<RequestToRefundViewModelList>>(userRefundList);
            var awroGridNuilder = new Agrin2GridBuilder<RequestToRefundViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private async Task<int> getPagesCount(IQueryable<User> userList)
        {
            var userCount = await userList.CountAsync();
            var pagesCount = userCount / ElementsCountPerPage + (userCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        private static IQueryable<User> userFilter(string filterParameters, IQueryable<User> userList)
        {
            userList = userList.Where(c => c.Email.Equals(filterParameters.ToLower())
                                        || c.UserName.ToLower().Contains(filterParameters.ToLower()));
            return userList;
        }

        public IActionResult RequestToRefundDetail(Guid id)
        {
            var user = _userService.GetById(id);

            if (user != null && user.IsVerified == false)
            {
                var waitingOrderItemList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == id && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson) && a.Order.NeedToVerification == true);
                if (waitingOrderItemList.Any())
                {
                    var model = new RequestToRefundDetailViewModel();
                    model.Currency = Currency.USD;
                    model.Email = user.Email;
                    model.UserId = user.Id;
                    loadRequestToRefundDetailModel(model, waitingOrderItemList);
                    model.Amount = _entityHelper.ConvertFloatValueToTwoDigit(model.Amount);

                    return View(model);
                }
                else
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        private void loadRequestToRefundDetailModel(RequestToRefundDetailViewModel model, IQueryable<OrderItem> orderItemList)
        {
            model.OrderItemNoList.AddRange(orderItemList.Select(a => a.OrderItemNo));

            var paymentList = _paymentService.GetAll().AsEnumerable();

            var orderItemListPayment = paymentList.Join(orderItemList, a => a.OrderId, b => b.Order.Id, (first, second) => first).AsEnumerable();
            var newOrderItemListPayment = orderItemListPayment.GroupBy(a => a.OrderId).Select(a => a.First()).ToList();
            float totalAmount = 0;

            foreach (var item in newOrderItemListPayment)
            {
                float price = item.Total;

                if (item.Currency != model.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(item.Currency, model.Currency);
                    if (currencyExchange != null)
                        price = price * currencyExchange.Rate;
                }

                totalAmount += price;
            }

            model.Amount = totalAmount;
            loadRequestToRefundDetailProductContent(model, orderItemList);
        }

        private void loadRequestToRefundDetailProductContent(RequestToRefundDetailViewModel model, IQueryable<OrderItem> orderItemList)
        {
            var productList = _productService.GetAll();

            var orderItemListProductUser = orderItemList.Join(productList, a => a.ProductUser.ProductId, b => b.Id, (first, second) => new
            {
                first.Quantity,
                ProductContent = second.EnglishTitle
            }).AsEnumerable();

            var productListDistinct = orderItemListProductUser.GroupBy(g => g.ProductContent).AsEnumerable();

            var productListWithQuantity = productListDistinct.Select(a => new
            {
                ProductContent = a.Key,
                Quantity = a.Sum(b => b.Quantity),
            }).AsEnumerable();

            model.ProductsList = Mapper.Map<List<WithdrawalHistoryProductViewModel>>(productListWithQuantity);
        }
        #endregion

        #region Withdrawal
        [HttpGet]
        [AllowAnonymous]
        [Authorization(Type = AuthorizationType.SellerUser)]
        public IActionResult WithdrawalOrder(string modelParameters, float amount, Currency currency, float sellerDept = 0, float totalProfit = 0)
        {
            var orderIdList = JsonConvert.DeserializeObject<List<Guid>>(modelParameters);
            var model = new WithdrawalHistoryViewModel();
            setWithdrawalHistoryCode(model);
            loadCurrencyType(model);
            loadWithdrawalPaymentType(model);
            model.Amount = amount;
            model.OrderItemIds = orderIdList;
            model.Date = DateTime.Now;
            model.UserId = CurrentUser.UserId;
            model.Currency = currency;
            model.ReceiveDebt = sellerDept;
            model.TotalProfit = _entityHelper.ConvertFloatValueToTwoDigit(model.Amount + model.ReceiveDebt);
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [Authorization(Type = AuthorizationType.SellerUser)]
        public IActionResult WithdrawalOrder(WithdrawalHistoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                var newModel = new AnnualProfitViewModel();
                newModel.Currency = Currency.USD;

                renewCalculateWithdrawalOrder(newModel, model.OrderItemIds);

                if (!newModel.HasWithdrawalOrder)
                    return Json(new { success = false, message = BaseResource.AnErrorOccurred });

                if (newModel.SellerDebt >= newModel.CurrentAvailableWithdrawals)
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.DebtAmountMmoreThanProfit });

                if (newModel.CurrentAvailableWithdrawals <= 0)
                    return Json(new { success = false, message = Resource.Resource.Admin.BaseResource.YouCannotWithdrawalProfit });

                float currentDeptAmount = 0;

                if (newModel.SellerDebt > 0)
                    currentDeptAmount = renewCalculateSellerDept(newModel);

                if (model.Currency != Currency.USD)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(Currency.USD, (Currency)model.Currency);
                    if (currencyExchange != null)
                        newModel.CurrentAvailableWithdrawals = _entityHelper.ConvertFloatValueToTwoDigit(newModel.CurrentAvailableWithdrawals * currencyExchange.Rate);
                }

                if (model.Amount > newModel.CurrentAvailableWithdrawals || model.ReceiveDebt != currentDeptAmount)
                {
                    var user = _userService.GetById(CurrentUser.UserId);

                    if (user != null)
                    {
                        var userBlockHistory = new UserBlockHistory
                        {
                            Id = Guid.NewGuid(),
                            UserId = user.Id,
                            BockReason = "Has changed the withdrawal amount",
                            CreatedDate = DateTime.Now,
                        };

                        _userBlockHistoryService.Add(userBlockHistory);

                        user.IsSuspended = true;
                        _uow.Save();
                        signOut(user.EnglishName, user.Email);
                        _userHub.SignOutUser(user.Id.ToString());
                    }

                    return Json(new { success = false, isSuspended = true, message = BaseResource.AnErrorOccurred });
                }

                var obj = Mapper.Map<WithdrawalHistory>(model);

                obj.Ip = _clientIP.GetClientIPAddress(HttpContext);

                setWithdrawalOrderItem(model, obj);
                setSellerWithdrawalCost(model, obj);

                obj.ReceiveDebt = currentDeptAmount;
                obj.Amount = newModel.CurrentAvailableWithdrawals;
                obj.CreatedDate = DateTime.UtcNow;
                obj.Date = DateTime.UtcNow;

                _withdrawalHistoryService.Add(obj);
                sendRequestWithdrawalNotification(obj.WithdrawalNo, obj.Amount, model.Id);
                _uow.Save();
                return Json(new { success = true, message = OrderResource.WithdrawaSuccessMessage });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void signOut(string name, string email)
        {
            setAccountEmail(name, email);
            ExpirCookie(HttpContext, "uS");
            ExpirCookie(HttpContext, "uL");
            ExpirCookie(HttpContext, "uT");
            ExpirCookie(HttpContext, "GuestUser");
        }

        private void setAccountEmail(string name, string email)
        {
            var callBackUrl = Url.Action("Index", "Contacts", values: new { Area = "" }, protocol: Request.Scheme);

            var model = new AccountEmailViewModel
            {
                Email = email,
                Name = name,
                PageLink = callBackUrl
            };

            sendAccountEmail(model, "AccountSuspendedEmail", "Your Account Has Been Suspended");
        }

        private void sendAccountEmail(AccountEmailViewModel model, string viewName, string emailTitle)
        {
            var viewHtml = _viewRenderService.RenderToStringAsync(viewName, model);
            _emailSender.SendEmailAsync(model.Email, emailTitle, viewHtml.Result, null);
        }

        private void renewCalculateWithdrawalOrder(AnnualProfitViewModel model, List<Guid> orderItemIds)
        {
            var allSellerOrderItemList = _orderItemService.GetAll().Include(a => a.ProductUser).Where(a => a.ProductUser.UserId == CurrentUser.UserId).AsEnumerable();

            var orderItemList = allSellerOrderItemList.Join(orderItemIds, a => a.Id, b => b, (first, second) => first).AsEnumerable();
            orderItemList = orderItemList.Where(a => a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson && a.OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal).AsEnumerable();
            if (orderItemList.Any())
            {
                model.HasWithdrawalOrder = true;

                float totalSales = 0;
                float sellerProfit = 0;
                float availableWithdrawals = 0;
                float sellerDebt = 0;
                foreach (var orderItem in orderItemList)
                {
                    if (orderItem.OrderStatus == OrderStatus.Paid || orderItem.OrderStatus == OrderStatus.InPerson)
                        calculationProfitDetail(model, ref totalSales, ref sellerProfit, ref availableWithdrawals, orderItem);
                }

                foreach (var orderItem in allSellerOrderItemList)
                {
                    if (orderItem.OrderStatus == OrderStatus.Refunded && orderItem.OrderWithdrawalStatus == OrderWithdrawalStatus.Accepted)
                    {
                        sellerDebt = calculationSellerDebt(model, sellerDebt, orderItem);
                        model.IsWithdrawalRefunded = true;
                    }
                }

                model.SiteProfit = _entityHelper.ConvertFloatValueToTwoDigit(totalSales - sellerProfit);
                model.TotalSale = _entityHelper.ConvertFloatValueToTwoDigit(totalSales);
                model.SellerProfit = _entityHelper.ConvertFloatValueToTwoDigit(sellerProfit);

                float refundFee = calculationSellersReunded(model.Currency, allSellerOrderItemList);

                model.SellerRefundFee = _entityHelper.ConvertFloatValueToTwoDigit(refundFee);
                model.SellerDebt = _entityHelper.ConvertFloatValueToTwoDigit(sellerDebt + refundFee);

                float newAvailableWithdrawalsCost = calculationWithdrawalsCost(orderItemList.Where(a => a.OrderStatus == OrderStatus.InPerson && a.OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal), availableWithdrawals, model.Currency);
                model.AllAvailableWithdrawals = newAvailableWithdrawalsCost;
                model.CurrentAvailableWithdrawals = newAvailableWithdrawalsCost;

                calculationWithdrawalsHistory(model);
                model.AllAvailableWithdrawals = _entityHelper.ConvertFloatValueToTwoDigit(model.AllAvailableWithdrawals);
                model.CurrentAvailableWithdrawals = _entityHelper.ConvertFloatValueToTwoDigit(model.CurrentAvailableWithdrawals);

                if (model.AllAvailableWithdrawals <= 0)
                    model.AllAvailableWithdrawals = 0;
            }
            else
                model.HasWithdrawalOrder = false;
        }

        private float renewCalculateSellerDept(AnnualProfitViewModel model)
        {
            float currentDeptAmount = _entityHelper.ConvertFloatValueToTwoDigit(model.SellerDebt);

            for (int i = 1; i <= currentDeptAmount; i++)
            {
                if (model.CurrentAvailableWithdrawals > currentDeptAmount / i)
                {
                    model.CurrentAvailableWithdrawals = model.CurrentAvailableWithdrawals - currentDeptAmount / i;
                    currentDeptAmount /= i;
                    break;
                }
                else
                    continue;
            }

            model.CurrentAvailableWithdrawals = _entityHelper.ConvertFloatValueToTwoDigit(model.CurrentAvailableWithdrawals);
            currentDeptAmount = _entityHelper.ConvertFloatValueToTwoDigit(currentDeptAmount);

            return currentDeptAmount;
        }

        private void setWithdrawalOrderItem(WithdrawalHistoryViewModel model, WithdrawalHistory obj)
        {
            if (model.OrderItemIds.Count() == 1)
            {
                obj.OrderItemId = model.OrderItemIds.FirstOrDefault();
                var orderItem = _orderItemService.GetById((Guid)obj.OrderItemId);
                if (orderItem != null)
                    orderItem.OrderWithdrawalStatus = OrderWithdrawalStatus.WaitingForSpecificWithdrawal;
            }
            else
            {
                foreach (var item in model.OrderItemIds)
                {
                    var orderItem = _orderItemService.GetById(item);
                    if (orderItem != null)
                    {
                        orderItem.OrderWithdrawalStatus = OrderWithdrawalStatus.WaitingForAllWithdrawal;

                        var withdrawalOrderItemHistory = new WithdrawalOrderItemHistory
                        {
                            Id = Guid.NewGuid(),
                            CreatedDate = DateTime.UtcNow,
                            OrderItemId = orderItem.Id,
                            WithdrawalHistoryId = obj.Id
                        };

                        _withdrawalOrderItemHistoryService.Add(withdrawalOrderItemHistory);
                    }
                }
            }
        }

        private void setSellerWithdrawalCost(WithdrawalHistoryViewModel model, WithdrawalHistory obj)
        {
            var withdrawalCost = _withdrawalCostService.GetAll().Include(a => a.WithdrawalPaymentTypes).Where(a => a.WithdrawalPaymentTypesId == model.WithdrawalPaymentTypesId).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
            if (withdrawalCost != null)
            {
                float currentExchangeRate = withdrawalCost.ExchangeRate;
                float currentWithdrawalCostAmount = withdrawalCost.Amount;
                if (withdrawalCost.Currency != model.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(withdrawalCost.Currency, (Currency)model.Currency);
                    if (currencyExchange != null)
                    {
                        currentExchangeRate = currentExchangeRate * currencyExchange.Rate;
                        currentWithdrawalCostAmount = currentWithdrawalCostAmount * currencyExchange.Rate;
                    }
                }
                float amountDifference = model.Amount / currentWithdrawalCostAmount;
                float currentWithdrawalCost = amountDifference * currentExchangeRate;
                float finalCost = model.Amount - currentWithdrawalCost;
                finalCost = _entityHelper.ConvertFloatValueToTwoDigit(finalCost);
                obj.WithdrawalCost = finalCost;
            }
        }

        public IActionResult WithdrawalCurrencyExchange(Currency fromCurrency, Currency toCurrency, float amount, float sellerDept = 0, float totalProfit = 0)
        {
            var currencyExchange = _entityHelper.CurrencyExchange(fromCurrency, toCurrency);
            if (currencyExchange != null)
            {
                amount = amount * currencyExchange.Rate;
                sellerDept = sellerDept * currencyExchange.Rate;
                totalProfit = totalProfit * currencyExchange.Rate;

                amount = _entityHelper.ConvertFloatValueToTwoDigit(amount);
                sellerDept = _entityHelper.ConvertFloatValueToTwoDigit(sellerDept);
                totalProfit = _entityHelper.ConvertFloatValueToTwoDigit(totalProfit);

                totalProfit = amount + sellerDept;

                return Json(new { success = true, amount = amount, sellerDept, totalProfit });
            }
            else
                return Json(new { success = false });
        }

        private void setWithdrawalHistoryCode(WithdrawalHistoryViewModel model)
        {
            var existNo = _withdrawalHistoryService.GetAll().AsEnumerable().Select(b => b.WithdrawalNo);
            if (existNo.Any())
                model.WithdrawalNo = _withdrawalHistoryService.GetAll().AsEnumerable().Select(b => b.WithdrawalNo).Max() + 1;
            else
                model.WithdrawalNo = 1001;
        }

        private void loadCurrencyType(WithdrawalHistoryViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumItems<Currency>(withSelecteItems: true);
        }

        private void loadWithdrawalPaymentType(WithdrawalHistoryViewModel model)
        {
            var withdrawalPaymentTypes = _withdrawalPaymentTypesService.GetAll();
            model.WithdrawalPaymentTypeList = withdrawalPaymentTypes.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private void sendRequestWithdrawalNotification(int withdrawalNumber, float withdrawalAmount, Guid withdrawalId)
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
                    Title = String.Format(NotificationMessageResource.SellerRequestWithdrawalTitle, withdrawalNumber.ToString()),
                    Message = String.Format(NotificationMessageResource.SellerRequestWithdrawalMessage, withdrawalNumber.ToString(), withdrawalAmount),
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.WithdrawalHistory,
                    RelatedId = withdrawalId,
                };
                _notificationsService.SendNotification(model);
            }

            var subAdminUser = _entityHelper.GetUserIdByRoleTitle("Withdrawal");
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
                            Title = String.Format(NotificationMessageResource.SellerRequestWithdrawalTitle, withdrawalNumber.ToString()),
                            Message = String.Format(NotificationMessageResource.SellerRequestWithdrawalMessage, withdrawalNumber.ToString(), withdrawalAmount),
                            NotificationType = NotificationType.Typical,
                            EntityType = EntityType.WithdrawalHistory,
                            RelatedId = withdrawalId,
                        };
                        _notificationsService.SendNotification(model);
                    }
                }
            }
        }

        [HttpPost]
        public IActionResult CalculateSingleWithdrawalOrder(Guid orderItemId, float price, float remainingPrice, float basePrice, Currency currency, float currentDeptAmount = 0, Currency currentDeptCurrency = Currency.USD)
        {
            float totalProfit;
            var user = _userService.GetById(CurrentUser.UserId);
            var orderItem = _orderItemService.GetById(orderItemId);

            float amount = calculationProfitDetail(user.UserType, currency, orderItem);

            amount = amount - remainingPrice;

            totalProfit = amount;

            if (currency != currentDeptCurrency)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(currentDeptCurrency, currency);
                if (currencyExchange != null)
                    currentDeptAmount = currentDeptAmount * currencyExchange.Rate;
            }

            currentDeptAmount = _entityHelper.ConvertFloatValueToTwoDigit(currentDeptAmount);

            if (currentDeptAmount >= amount)
            {
                string message = Resource.Resource.Admin.BaseResource.DebtAmountMmoreThanProfit;

                return Json(new { success = false, message = message.ToUpper() });
            }

            for (int i = 1; i <= currentDeptAmount; i++)
            {
                if (amount > currentDeptAmount / i)
                {
                    amount = amount - currentDeptAmount / i;
                    currentDeptAmount /= i;
                    break;
                }
                else
                    continue;
            }

            amount = _entityHelper.ConvertFloatValueToTwoDigit(amount);
            totalProfit = _entityHelper.ConvertFloatValueToTwoDigit(totalProfit);
            currentDeptAmount = _entityHelper.ConvertFloatValueToTwoDigit(currentDeptAmount);

            return Json(new { success = true, amount, currentDeptAmount, totalProfit });
        }

        private float calculationProfitDetail(UserType userType, Currency currency, OrderItem orderItem)
        {
            var productUserPrice = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);
            var profitRangeHistory = _profitRangeHistoryService.GetAll().Include(a => a.ProfitRange).Where(a => a.Id == orderItem.ProfitRangeHistoryId).FirstOrDefault();
            float price = productUserPrice.Price;
            float orginalPrice = price;
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == productUserPrice.ProductUserId).FirstOrDefault();
            price = setPriceCurrency(currency, orderItem, productUserPrice, price);
            price = price * orderItem.Quantity;
            price = price + setAdditionalPriceCurrency(currency, orderItem, orderItem.AdditionalPrice);
            price = setPriceDiscount(orderItem, price);
            float sellerPrice = price;
            price = setTotalPriceCouponItem(orderItem, price, orginalPrice, currency);

            if (userType == UserType.Seller)
                sellerPrice = setSellrPriceCouponItem(orderItem, sellerPrice, orginalPrice, userType, false, currency);
            else
                sellerPrice = setSellrPriceCouponItem(orderItem, price, orginalPrice, userType, false, currency);

            if ((sellerPrice < (orginalPrice * orderItem.Quantity)) || (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty) || (orderItem.AdditionalPrice != 0))
                sellerPrice = checkProductProfitRange(sellerPrice, currency, profitRangeHistory, true);
            else
                sellerPrice = checkProductProfitRange(sellerPrice, currency, profitRangeHistory, false);

            return sellerPrice;
        }

        [HttpPost]
        public IActionResult GetWithdrawalPaymentType()
        {
            var withdrawalPaymentTypes = _withdrawalPaymentTypesService.GetAll().OrderByDescending(a => a.CreatedDate).Select(a => new { a.Id, a.Title });
            return Json(new { success = true, withdrawalPaymentTypes });
        }

        [HttpPost]
        public IActionResult CheckWithdrawalCost(Guid withdrawalPaymentTypeId, float amount, Currency currency)
        {
            string withdrawalCostMessage = string.Empty;
            string sellerWithdrawalCostMessage = string.Empty;
            string paymentMethodText = string.Empty;

            var withdrawalCost = _withdrawalCostService.GetAll().Include(a => a.WithdrawalPaymentTypes).Where(a => a.WithdrawalPaymentTypesId == withdrawalPaymentTypeId).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
            if (withdrawalCost != null)
            {
                float currentExchangeRate = withdrawalCost.ExchangeRate;
                float currentWithdrawalCostAmount = withdrawalCost.Amount;
                if (withdrawalCost.Currency != currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(withdrawalCost.Currency, currency);
                    if (currencyExchange != null)
                    {
                        currentExchangeRate = currentExchangeRate * currencyExchange.Rate;
                        currentWithdrawalCostAmount = currentWithdrawalCostAmount * currencyExchange.Rate;
                    }
                }
                withdrawalCostMessage = String.Format(OrderResource.WithdrawalCostPaymentType, withdrawalCost.WithdrawalPaymentTypes.Title, currentWithdrawalCostAmount, currency, currentExchangeRate, currency);
                float amountDifference = amount / currentWithdrawalCostAmount;
                float currentWithdrawalCost = amountDifference * currentExchangeRate;
                float finalCost = amount - currentWithdrawalCost;
                finalCost = _entityHelper.ConvertFloatValueToTwoDigit(finalCost);
                sellerWithdrawalCostMessage = String.Format(OrderResource.SellerWithdrawalCost, amount, currency, finalCost, currency);

                if (!string.IsNullOrEmpty(withdrawalCost.WithdrawalPaymentTypes.Description))
                    paymentMethodText = withdrawalCost.WithdrawalPaymentTypes.Description.ToUpper();
            }

            return Json(new { success = true, withdrawalCostMessage, sellerWithdrawalCostMessage, paymentMethodText });
        }
        #endregion

        #region Sales Analysis
        public IActionResult SalesAnalysis()
        {
            var model = new SalesAnalysisViewModel();
            var user = _userService.GetById(CurrentUser.UserId);
            model.UserType = user.UserType;
            loadTopList(model);
            loadSalesHistory(model);
            return View(model);
        }

        private void loadSalesHistory(SalesAnalysisViewModel model)
        {
            var orderItem = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid);
            var orderItemRefund = _orderItemRefundService.GetAll().Where(a => a.RefundStatus == RefundStatus.Refunded);

            if (model.UserType == UserType.Seller)
            {
                var productUserList = _productUserService.GetAll().Where(a => a.UserId == CurrentUser.UserId && a.CurrentStatus == Status.Accepted);
                orderItem = orderItem.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, second) => first);
                orderItemRefund = orderItemRefund.Join(orderItem, a => a.OrderItemId, b => b.Id, (first, second) => first);
            }

            if (orderItem.Any())
            {
                var dateTimeNow = DateTime.Now;

                model.TotalSales = orderItem.Count();
                model.TotalRefunds = orderItemRefund.Count();

                model.DaySales = orderItem.Where(a => a.CreatedDate.Date == dateTimeNow.Date).Count();
                model.DayRefunds = orderItemRefund.Where(a => a.CreatedDate.Date == dateTimeNow.Date).Count();

                model.WeeklySale = orderItem.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddDays(-7)).Count();

                model.MonthlySales = orderItem.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddMonths(-1)).Count();
                model.MonthlyRefunds = orderItemRefund.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddMonths(-1)).Count();

                model.YearSales = orderItem.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddYears(-1)).Count();
                model.YearRefunds = orderItemRefund.Where(a => a.CreatedDate <= dateTimeNow && a.CreatedDate >= dateTimeNow.AddYears(-1)).Count();
            }
        }

        private void loadTopList(SalesAnalysisViewModel model)
        {
            model.TopList.Add(new SelectListItem("5", "5", true));
            model.TopList.Add(new SelectListItem("10", "10", false));
            model.TopList.Add(new SelectListItem("50", "50", false));
            model.TopList.Add(new SelectListItem("100", "100", false));
        }

        public IActionResult TopSeller()
        {
            return View();
        }

        public async Task<ActionResult> TopSellerList(int count, int pageNumber = 1, string filterParameters = null)
        {
            var userList = _userService.GetAll().AsEnumerable();

            var orderItemList = _orderItemService.GetAll().Include(a => a.ProductUser).Where(a => a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson).AsEnumerable().GroupBy(a => a.ProductUser.UserId);

            var topSellerList = orderItemList.Join(userList, a => a.Key, a => a.Id, (first, second) => new
            {
                Id = second.Id,
                Email = second.Email,
                Mobile = second.MobileCode + "" + second.Mobile,
                UserName = second.UserName,
                NumberOfSales = first.Count(),
            });

            var pagesCount = 1;

            topSellerList = topSellerList.OrderByDescending(c => c.NumberOfSales).Take(count > 0 ? count : 5);
            var result = Mapper.Map<List<TopSellerViewModelList>>(topSellerList);
            var awroGridNuilder = new Agrin2GridBuilder<TopSellerViewModelList>(result, count > 0 ? count : 5, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        public IActionResult TopCustomer()
        {
            return View();
        }

        public async Task<ActionResult> TopCustomerList(int count, int pageNumber = 1, string filterParameters = null)
        {
            var userList = _userService.GetAll().AsEnumerable();

            var orderItemList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson).AsEnumerable().GroupBy(a => a.Order.UserId);

            var topCustomerList = orderItemList.Join(userList, a => a.Key, a => a.Id, (first, second) => new
            {
                Id = second.Id,
                Email = second.Email,
                Mobile = second.MobileCode + "" + second.Mobile,
                UserName = second.UserName,
                NumberOfPurchases = first.Count()
            });

            var pagesCount = 1;

            topCustomerList = topCustomerList.OrderByDescending(c => c.NumberOfPurchases).Take(count > 0 ? count : 5);
            var result = Mapper.Map<List<TopCustomerViewModelList>>(topCustomerList);
            var awroGridNuilder = new Agrin2GridBuilder<TopCustomerViewModelList>(result, count > 0 ? count : 5, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        [HttpPost]
        public IActionResult WeeklyRefund()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            var dayOfWeek = new List<string>();
            var dayOfWeekRefund = new List<int>();

            var orderItem = _orderItemService.GetAll();
            var orderItemRefund = _orderItemRefundService.GetAll().Where(a => a.RefundStatus == RefundStatus.Refunded);

            if (user.UserType == UserType.Seller)
            {
                var productUserList = _productUserService.GetAll().Where(a => a.UserId == CurrentUser.UserId);
                orderItem = orderItem.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, second) => first);
                orderItemRefund = orderItemRefund.Join(orderItem, a => a.OrderItemId, b => b.Id, (first, second) => first);
            }

            var dateTimeNow = DateTime.Now;

            for (int i = 6; i >= 0; i--)
            {
                dayOfWeek.Add(dateTimeNow.AddDays(-i).ToString("ddd"));
                var dayRefundCount = orderItemRefund.Where(a => a.CreatedDate.Date == dateTimeNow.AddDays(-i).Date).Count();
                dayOfWeekRefund.Add(dayRefundCount);
            }

            return Json(new { success = true, lables = dayOfWeek, dataset = dayOfWeekRefund });
        }

        [HttpPost]
        public IActionResult YearlyRefund()
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var monthOfYear = new List<string>();
            var monthOfYearRefund = new List<int>();

            var orderItem = _orderItemService.GetAll();
            var orderItemRefund = _orderItemRefundService.GetAll().Where(a => a.RefundStatus == RefundStatus.Refunded);

            if (user.UserType == UserType.Seller)
            {
                var productUserList = _productUserService.GetAll().Where(a => a.UserId == CurrentUser.UserId);
                orderItem = orderItem.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, second) => first);
                orderItemRefund = orderItemRefund.Join(orderItem, a => a.OrderItemId, b => b.Id, (first, second) => first);
            }

            var dateTimeNow = DateTime.Now;

            for (int i = 11; i >= 0; i--)
            {
                monthOfYear.Add(dateTimeNow.AddMonths(-i).ToString("MMM", CultureInfo.InvariantCulture));
                var dayRefundCount = orderItemRefund.Where(a => a.CreatedDate <= dateTimeNow.AddMonths(-i) && a.CreatedDate >= dateTimeNow.AddMonths(-(i + 1))).Count();
                monthOfYearRefund.Add(dayRefundCount);
            }

            return Json(new { success = true, lables = monthOfYear, dataset = monthOfYearRefund });
        }

        [HttpPost]
        public IActionResult WeeklySale()
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var dayOfWeek = new List<string>();
            var dayOfWeekSale = new List<int>();

            var orderItem = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid);

            if (user.UserType == UserType.Seller)
            {
                var productUserList = _productUserService.GetAll().Where(a => a.UserId == CurrentUser.UserId);
                orderItem = orderItem.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, second) => first);
            }

            var dateTimeNow = DateTime.Now;

            for (int i = 6; i >= 0; i--)
            {
                dayOfWeek.Add(dateTimeNow.AddDays(-i).ToString("ddd"));
                var daySaleCount = orderItem.Where(a => a.CreatedDate.Date == dateTimeNow.AddDays(-i).Date).Count();
                dayOfWeekSale.Add(daySaleCount);
            }

            return Json(new { success = true, lables = dayOfWeek, dataset = dayOfWeekSale });
        }

        [HttpPost]
        public IActionResult YearlySale()
        {
            var user = _userService.GetById(CurrentUser.UserId);

            var monthOfYear = new List<string>();
            var monthOfYearSale = new List<int>();

            var orderItem = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid);
            if (user.UserType == UserType.Seller)
            {
                var productUserList = _productUserService.GetAll().Where(a => a.UserId == CurrentUser.UserId);
                orderItem = orderItem.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, second) => first);
            }

            var dateTimeNow = DateTime.Now;

            for (int i = 11; i >= 0; i--)
            {
                monthOfYear.Add(dateTimeNow.AddMonths(-i).ToString("MMM", CultureInfo.InvariantCulture));
                var monthSaleCount = orderItem.Where(a => a.CreatedDate <= dateTimeNow.AddMonths(-i) && a.CreatedDate >= dateTimeNow.AddMonths(-(i + 1))).Count();
                monthOfYearSale.Add(monthSaleCount);
            }

            return Json(new { success = true, lables = monthOfYear, dataset = monthOfYearSale });
        }
        #endregion

        #region Customer
        public IActionResult SatisfyOrderItem(Guid id)
        {
            var orderDetail = _orderItemService.GetById(id);
            if (orderDetail != null && orderDetail.IsNotSatisfy)
            {
                orderDetail.IsNotSatisfy = false;
                _uow.Save();
                return Json(new { success = true, message = Resource.Resource.Admin.BaseResource.SatisfyOrderSuccessfully });
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        public IActionResult CustomerOrder(Guid userId)
        {
            return View(model: userId);
        }

        public async Task<ActionResult> CustomerOrderList(Guid userId, int pageNumber = 1, string filterParameters = null)
        {
            var user = _userService.GetById(userId);
            if (user != null)
            {
                var orderItemList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == userId).OrderByDescending(a => a.CreatedDate).AsQueryable();
                var pagesCount = await getCustomerPageCount(orderItemList);
                orderItemList = orderItemList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);

                var result = loadCustomerOredrModel(orderItemList);

                var awroGridNuilder = new Agrin2GridBuilder<CustomerOrderList>(result, ElementsCountPerPage, pageNumber);
                var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
                return Json(new { dataSource, pagesCount });
            }
            else
                return Json(new { success = false });
        }

        private async Task<int> getCustomerPageCount(IQueryable<OrderItem> orderItemList)
        {
            var orderCount = await orderItemList.CountAsync();
            var pagesCount = orderCount / ElementsCountPerPage + (orderCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        private List<CustomerOrderList> loadCustomerOredrModel(IQueryable<OrderItem> orderItemList)
        {
            var user = _userService.GetAll();

            var userOrder = orderItemList.Join(user, a => a.Order.UserId, b => b.Id, (first, second) => new
            {
                first.Id,
                first.OrderItemNo,
                first.ProductUserId,
                first.ProductUserPriceHistoryId,
                first.Quantity,
                first.PriceDiscountId,
                first.AdditionalPrice,
                OrderId = first.Order.Id,
                CustomerEmail = second.Email
            });

            var productUser = _productUserService.GetAll().Include(a => a.User).Include(a => a.Product).AsQueryable();

            var userOrderProductUser = productUser.Join(userOrder, a => a.Id, b => b.ProductUserId, (first, second) => new
            {
                SellerEmail = first.User.Email,
                ProductTitle = first.Product.EnglishTitle,
                second.Id,
                second.OrderItemNo,
                second.ProductUserId,
                second.OrderId,
                second.CustomerEmail,
                second.ProductUserPriceHistoryId,
                second.Quantity,
                second.PriceDiscountId,
                second.AdditionalPrice,
            });

            var payment = _paymentService.GetAll();

            var paymentUserOrderProductUser = payment.Join(userOrderProductUser, a => a.OrderId, b => b.OrderId, (first, second) => new
            {
                first.PaymentStatus,
                first.PaymentType,
                first.Currency,
                PurchaseDate = first.ConfirmDate,
                second.Id,
                second.OrderItemNo,
                second.ProductUserId,
                second.OrderId,
                second.CustomerEmail,
                second.SellerEmail,
                second.ProductTitle,
                second.ProductUserPriceHistoryId,
                second.Quantity,
                second.PriceDiscountId,
                second.AdditionalPrice,
            });

            var productPrice = _productUserPriceHistoryService.GetAll();

            var productPricePaymentUserOrderProductUser = productPrice.Join(paymentUserOrderProductUser, a => a.Id, b => b.ProductUserPriceHistoryId, (first, second) => new
            {
                ProductCurrency = first.Currency,
                OrginalPrice = first.Price,
                second.Id,
                second.OrderItemNo,
                second.ProductUserId,
                second.OrderId,
                second.CustomerEmail,
                second.SellerEmail,
                second.ProductTitle,
                second.ProductUserPriceHistoryId,
                second.PaymentStatus,
                second.PaymentType,
                second.Currency,
                second.PurchaseDate,
                second.Quantity,
                second.PriceDiscountId,
                second.AdditionalPrice,
            });

            var model = Mapper.Map<List<CustomerOrderList>>(productPricePaymentUserOrderProductUser);

            loadCustomerOredrPrice(model);

            return model;
        }

        private void loadCustomerOredrPrice(List<CustomerOrderList> orderItemList)
        {
            foreach (var orderItem in orderItemList)
            {
                float price = 0;
                float finalPrice = 0;
                float cashDeliveryAmount = 0;

                price = orderItem.OrginalPrice;

                if (orderItem.Currency != orderItem.ProductCurrency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(orderItem.ProductCurrency, orderItem.Currency);
                    if (currencyExchange != null)
                        price = price * currencyExchange.Rate;
                }

                if (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty)
                {
                    var priceDiscount = _priceDiscountService.GetById(orderItem.PriceDiscountId);
                    if (priceDiscount != null)
                        price = price - (price * priceDiscount.Rate) / 100;

                }

                finalPrice = price * orderItem.Quantity;
                finalPrice = finalPrice + orderItem.AdditionalPrice;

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
                            finalPrice = finalPrice - (price * (coupon.Rate * couponOrder.Quantity)) / 100;
                        }
                        else
                        {
                            if (orderItem.Currency != coupon.Currency)
                            {
                                var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, orderItem.Currency);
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

                orderItem.PayedAmount = _entityHelper.ConvertFloatValueToTwoDigit(finalPrice);
                orderItem.RemainingPrice = _entityHelper.ConvertFloatValueToTwoDigit(cashDeliveryAmount);
            }
        }

        public IActionResult TransactionInformation(Guid id)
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

        private void loadProduct(OrderItem orderItem, ChatOrderItemDetailViewModel model)
        {
            var productUser = _productUserService.GetById(orderItem.ProductUserId);
            var order = _orderService.GetById(orderItem.OrderId);
            var payment = _paymentService.GetAll().Where(a => a.OrderId == order.Id).FirstOrDefault();
            var user = _userService.GetById(order.UserId);
            var product = _productService.GetById(productUser.ProductId);

            model.ProductUserCode = productUser.Code;
            model.ProductUserType = (ProductUserType)productUser.ProductUserType;
            model.HasParameters = (productUser.HasParameters && !string.IsNullOrEmpty(productUser.ParametersValue)) ? true : false;
            model.ProductUserId = productUser.Id;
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
            finalPrice += orderItem.AdditionalPrice;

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

        public IActionResult ShowOrderItemCustomerParameters(Guid id)
        {
            var orderItem = _orderItemService.GetById(id);
            var model = new List<ProductUserParametersViewModel>();

            if (orderItem != null && !string.IsNullOrEmpty(orderItem.ProductUserParameters))
            {
                model = JsonConvert.DeserializeObject<List<ProductUserParametersViewModel>>(orderItem.ProductUserParameters);
                model = model.Where(a => !string.IsNullOrEmpty(a.EnteredValue)).ToList();
            }

            return View(model);
        }
        #endregion

        #region Seller's Debet Details
        public IActionResult SeeSellersDebet()
        {
            return View();
        }

        public IActionResult GetSellersDebet()
        {
            return View();
        }

        public async Task<IActionResult> GetSellersDebetList(int pageNumber = 1, string filterParameters = null)
        {
            var sellerList = _userService.GetAll().Where(a => a.UserType == UserType.Seller);

            var models = new List<SellerDebetViewModelList>();

            foreach (var sellerItem in sellerList)
            {
                var result = sellerProfitDetail(sellerItem.Id);

                var model = new SellerDebetViewModelList
                {
                    SellerEmail = sellerItem.Email,
                    TotalSale = result.TotalSale,
                    SellerDebt = result.SellerDebt,
                    Currency = Currency.USD,
                };

                models.Add(model);
            }

            models = models.Where(a => a.SellerDebt > 0).OrderByDescending(a => a.SellerDebt).ToList();

            if (!string.IsNullOrEmpty(filterParameters))
                models = sellerDebetFilter(filterParameters, models);

            var pagesCount = getOrdersPagesCount(models);
            models = models.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.SellerDebt).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<SellerDebetViewModelList>(models, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static List<SellerDebetViewModelList> sellerDebetFilter(string textSearch, List<SellerDebetViewModelList> result)
        {
            result = result.Where(c => c.SellerEmail.ToLower().Contains(textSearch.ToLower())
                                    || c.SellerDebt.ToString().ToLower().Contains(textSearch.ToLower())).ToList();
            return result;
        }

        private int getOrdersPagesCount(List<SellerDebetViewModelList> models)
        {
            var tagsCount = models.Count();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Seller's Profit Details
        public IActionResult SeeSellersProfit()
        {
            return View();
        }

        public IActionResult GetSellersProfit()
        {
            return View();
        }

        public async Task<IActionResult> GetSellersProfitList(int pageNumber = 1, string filterParameters = null)
        {
            var sellerList = _userService.GetAll().Where(a => a.UserType == UserType.Seller);

            var models = new List<SellerProfitViewModelList>();

            foreach (var sellerItem in sellerList)
            {
                var result = sellerProfitDetail(sellerItem.Id);

                var model = new SellerProfitViewModelList
                {
                    SellerEmail = sellerItem.Email,
                    TotalSale = result.TotalSale,
                    SellerProfit = result.SellerProfit,
                    Currency = Currency.USD,
                };

                models.Add(model);
            }

            models = models.Where(a => a.SellerProfit > 0).OrderByDescending(a => a.SellerProfit).ToList();

            if (!string.IsNullOrEmpty(filterParameters))
                models = sellerProfitFilter(filterParameters, models);

            var pagesCount = getOrdersPagesCount(models);
            models = models.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.SellerProfit).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<SellerProfitViewModelList>(models, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static List<SellerProfitViewModelList> sellerProfitFilter(string textSearch, List<SellerProfitViewModelList> result)
        {
            result = result.Where(c => c.SellerEmail.ToLower().Contains(textSearch.ToLower())
                                    || c.SellerProfit.ToString().ToLower().Contains(textSearch.ToLower())).ToList();
            return result;
        }

        private int getOrdersPagesCount(List<SellerProfitViewModelList> models)
        {
            var tagsCount = models.Count();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Seller's Site Profit Details
        public IActionResult SeeSellersSiteProfit()
        {
            return View();
        }

        public IActionResult GetSellersSiteProfit()
        {
            return View();
        }

        public async Task<IActionResult> GetSellersSiteProfitList(int pageNumber = 1, string filterParameters = null)
        {
            var sellerList = _userService.GetAll().Where(a => a.UserType == UserType.Seller);

            var models = new List<SellerSiteProfitViewModelList>();

            foreach (var sellerItem in sellerList)
            {
                var result = sellerProfitDetail(sellerItem.Id);

                var model = new SellerSiteProfitViewModelList
                {
                    SellerEmail = sellerItem.Email,
                    TotalSale = result.TotalSale,
                    SiteProfit = result.SiteProfit,
                    Currency = Currency.USD,
                };

                models.Add(model);
            }

            models = models.Where(a => a.SiteProfit > 0).OrderByDescending(a => a.SiteProfit).ToList();

            if (!string.IsNullOrEmpty(filterParameters))
                models = sellerSiteProfitFilter(filterParameters, models);

            var pagesCount = getOrdersPagesCount(models);
            models = models.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.SiteProfit).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<SellerSiteProfitViewModelList>(models, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static List<SellerSiteProfitViewModelList> sellerSiteProfitFilter(string textSearch, List<SellerSiteProfitViewModelList> result)
        {
            result = result.Where(c => c.SellerEmail.ToLower().Contains(textSearch.ToLower())
                                    || c.SiteProfit.ToString().ToLower().Contains(textSearch.ToLower())).ToList();
            return result;
        }

        private int getOrdersPagesCount(List<SellerSiteProfitViewModelList> models)
        {
            var tagsCount = models.Count();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Seller's Withdrawal Details
        public IActionResult SeeSellersWithdrawal()
        {
            return View();
        }

        public IActionResult GetSellersWithdrawal()
        {
            return View();
        }

        public async Task<IActionResult> GetSellersWithdrawalList(int pageNumber = 1, string filterParameters = null)
        {
            var sellerList = _userService.GetAll().Where(a => a.UserType == UserType.Seller);

            var models = new List<SellerWithdrawalViewModelList>();

            foreach (var sellerItem in sellerList)
            {
                var result = sellerProfitDetail(sellerItem.Id);

                var model = new SellerWithdrawalViewModelList
                {
                    SellerEmail = sellerItem.Email,
                    TotalSale = result.TotalSale,
                    AvailableWithdrawals = result.AvailableWithdrawals,
                    Currency = Currency.USD,
                };

                models.Add(model);
            }

            models = models.Where(a => a.AvailableWithdrawals > 0).OrderByDescending(a => a.AvailableWithdrawals).ToList();

            if (!string.IsNullOrEmpty(filterParameters))
                models = sellerWithdrawalFilter(filterParameters, models);

            var pagesCount = getOrdersPagesCount(models);
            models = models.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.AvailableWithdrawals).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<SellerWithdrawalViewModelList>(models, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static List<SellerWithdrawalViewModelList> sellerWithdrawalFilter(string textSearch, List<SellerWithdrawalViewModelList> result)
        {
            result = result.Where(c => c.SellerEmail.ToLower().Contains(textSearch.ToLower())
                                    || c.AvailableWithdrawals.ToString().ToLower().Contains(textSearch.ToLower())).ToList();
            return result;
        }

        private int getOrdersPagesCount(List<SellerWithdrawalViewModelList> models)
        {
            var tagsCount = models.Count();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Seller's Withdrawal/Profit/Debet
        public SellerProfitViewModel sellerProfitDetail(Guid sellerId)
        {
            var model = new SellerProfitViewModel();

            getSellerProfit(sellerId, Currency.USD, model);

            return model;
        }

        private void getSellerProfit(Guid sellerId, Currency currency, SellerProfitViewModel model)
        {
            float availableWithdrawals = 0;

            var productUser = _productUserService.GetAll().Where(a => a.UserId == sellerId);
            var orderItemList = _orderItemService.GetAll().Include(a => a.ProductUser).AsQueryable();
            orderItemList = orderItemList.Join(productUser, a => a.ProductUserId, b => b.Id, (first, second) => first);
            if (orderItemList.Any())
            {
                float totalSales = 0;
                float SellerProfit = 0;
                float sellerDebt = 0;

                foreach (var orderItem in orderItemList)
                {
                    if (orderItem.OrderStatus == OrderStatus.Paid || orderItem.OrderStatus == OrderStatus.InPerson)
                    {
                        var productUserPrice = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);
                        var profitRangeHistory = _profitRangeHistoryService.GetAll().Include(a => a.ProfitRange).Where(a => a.Id == orderItem.ProfitRangeHistoryId).FirstOrDefault();
                        var currentProductUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == productUserPrice.ProductUserId).FirstOrDefault();
                        float price = productUserPrice.Price;
                        float orginalPrice = price;
                        price = setPriceCurrency(currency, orderItem, productUserPrice, price);
                        price = price * orderItem.Quantity;
                        price = price + setAdditionalPriceCurrency(currency, orderItem, orderItem.AdditionalPrice);
                        price = setPriceDiscount(orderItem, price);
                        float sellerPrice = price;
                        price = setTotalPriceCouponItem(orderItem, price, orginalPrice, currency);
                        totalSales += price;
                        sellerPrice = setSellrPriceCouponItem(orderItem, sellerPrice, orginalPrice, sellerId, currency);

                        if ((sellerPrice < (orginalPrice * orderItem.Quantity)) || (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty) || (orderItem.AdditionalPrice != 0))
                            sellerPrice = checkProductProfitRange(sellerPrice, currency, profitRangeHistory, true);
                        else
                            sellerPrice = checkProductProfitRange(sellerPrice, currency, profitRangeHistory, false);

                        if (orderItem.OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal && orderItem.IsNotSatisfy == false && currentProductUser.Product.WithdrawalTime <= (DateTime.Now - orderItem.CreatedDate).TotalDays)
                            availableWithdrawals += sellerPrice;

                        SellerProfit += sellerPrice;
                    }
                    else if (orderItem.OrderStatus == OrderStatus.Refunded && orderItem.OrderWithdrawalStatus == OrderWithdrawalStatus.Accepted)
                    {
                        sellerDebt = calculationSellerDebt(model, sellerDebt, orderItem, sellerId, currency);
                    }
                }

                float newAvailableWithdrawalsCost = calculationWithdrawalsCost(orderItemList.Where(a => a.OrderStatus == OrderStatus.InPerson && a.OrderWithdrawalStatus == OrderWithdrawalStatus.NoWithdrawal), availableWithdrawals, currency);

                model.TotalSale = _entityHelper.ConvertFloatValueToTwoDigit(totalSales);
                model.SellerProfit = _entityHelper.ConvertFloatValueToTwoDigit(SellerProfit);
                float refundFee = calculationSellersRefunded(currency, orderItemList);
                model.SellerRefundFee = _entityHelper.ConvertFloatValueToTwoDigit(refundFee);
                model.SiteProfit = _entityHelper.ConvertFloatValueToTwoDigit(model.TotalSale - model.SellerProfit);
                model.SellerDebt = _entityHelper.ConvertFloatValueToTwoDigit(sellerDebt + refundFee);

                calculationWithdrawalsHistory(model, currency, sellerId);

                model.AvailableWithdrawals = _entityHelper.ConvertFloatValueToTwoDigit(newAvailableWithdrawalsCost - model.SellerDebt);

                if (model.AvailableWithdrawals < 0)
                    model.AvailableWithdrawals = 0;
            }
        }

        private float calculationSellerDebt(SellerProfitViewModel model, float sellerDebt, OrderItem orderItem, Guid sellerId, Currency currency)
        {
            var productUserPrice = _productUserPriceHistoryService.GetById(orderItem.ProductUserPriceHistoryId);
            var profitRangeHistory = _profitRangeHistoryService.GetAll().Include(a => a.ProfitRange).Where(a => a.Id == orderItem.ProfitRangeHistoryId).FirstOrDefault();
            float withdrawalCost = 0;
            float price = productUserPrice.Price;
            float orginalPrice = price;
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == productUserPrice.ProductUserId).FirstOrDefault();
            price = setPriceCurrency(currency, orderItem, productUserPrice, price);
            price = price * orderItem.Quantity;
            price = price + setAdditionalPriceCurrency(currency, orderItem, orderItem.AdditionalPrice);
            price = setPriceDiscount(orderItem, price);
            float sellerPrice = price;
            price = setTotalPriceCouponItem(orderItem, price, orginalPrice, currency);

            sellerPrice = setSellrPriceCouponItem(orderItem, sellerPrice, orginalPrice, sellerId, currency);

            if ((sellerPrice < (orginalPrice * orderItem.Quantity)) || (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty) || (orderItem.AdditionalPrice != 0))
                sellerPrice = checkProductProfitRange(sellerPrice, currency, profitRangeHistory, true);
            else
                sellerPrice = checkProductProfitRange(sellerPrice, currency, profitRangeHistory, false);

            sellerDebt += sellerPrice;

            var withDrawalHistory = _withdrawalHistoryService.GetAll().Where(a => a.OrderItemId == orderItem.Id).FirstOrDefault();
            if (withDrawalHistory != null)
            {
                if (currency != withDrawalHistory.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(withDrawalHistory.Currency, currency);
                    if (currencyExchange != null)
                        withdrawalCost = (float)(withDrawalHistory.WithdrawalCost * currencyExchange.Rate);
                    sellerDebt = sellerDebt - withdrawalCost;
                }
                else
                    sellerDebt = (float)(sellerDebt - withDrawalHistory.WithdrawalCost);
            }

            float cashDeliveryAmount = calculateSingleOrderInPersonCoupon(orderItem, currency, orginalPrice);
            sellerDebt -= cashDeliveryAmount;

            return sellerDebt;
        }

        private float calculationSellersRefunded(Currency currency, IEnumerable<OrderItem> orderItems)
        {
            float totalRefundFee = 0;
            var refundedList = _orderItemRefundService.GetAll().Where(a => a.RefundStatus == RefundStatus.Refunded).AsEnumerable();
            refundedList = refundedList.Join(orderItems, a => a.OrderItemId, b => b.Id, (first, second) => first).AsEnumerable();
            if (refundedList.Any())
            {
                foreach (var refundItem in refundedList)
                {
                    float refundFee = (float)refundItem.RefundFee;
                    if (refundItem.Currency != currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange((Currency)refundItem.Currency, currency);
                        if (currencyExchange != null)
                            refundFee = refundFee * currencyExchange.Rate;
                    }

                    totalRefundFee += refundFee;
                    refundFee = 0;
                }
            }
            return totalRefundFee;
        }

        private void calculationWithdrawalsHistory(SellerProfitViewModel model, Currency currency, Guid sellerId)
        {
            float totalDebtPaid = 0;

            var withdrawalsHistoryList = _withdrawalHistoryService.GetAll().Where(a => a.WithdrawalStatus != WithdrawalStatus.Rejected);

            withdrawalsHistoryList = withdrawalsHistoryList.Where(a => a.UserId == sellerId);

            if (withdrawalsHistoryList.Any())
            {
                foreach (var withdrawalItem in withdrawalsHistoryList)
                {
                    if (withdrawalItem.Currency != currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(withdrawalItem.Currency, currency);
                        if (currencyExchange != null)
                        {
                            float exchangewithdrawalItemAmount = withdrawalItem.Amount * currencyExchange.Rate;

                            float exchangewithdrawalItemCost = 0;
                            if (withdrawalItem.WithdrawalCost != 0)
                                exchangewithdrawalItemCost = (float)(withdrawalItem.WithdrawalCost * currencyExchange.Rate);

                            float exchangewithdrawalItemReciveDebt = 0;
                            if (withdrawalItem.ReceiveDebt != null && withdrawalItem.ReceiveDebt != 0)
                                exchangewithdrawalItemReciveDebt = (float)(withdrawalItem.ReceiveDebt * currencyExchange.Rate);

                            if (withdrawalItem.WithdrawalStatus == WithdrawalStatus.Accepted)
                            {
                                totalDebtPaid += exchangewithdrawalItemReciveDebt;
                            }
                            else if (withdrawalItem.WithdrawalStatus == WithdrawalStatus.Waiting)
                            {
                                totalDebtPaid += exchangewithdrawalItemReciveDebt;
                            }
                        }
                    }
                    else
                    {
                        if (withdrawalItem.WithdrawalStatus == WithdrawalStatus.Accepted)
                        {
                            if (withdrawalItem.ReceiveDebt != null && withdrawalItem.ReceiveDebt != 0)
                                totalDebtPaid += (float)withdrawalItem.ReceiveDebt;
                        }
                        else if (withdrawalItem.WithdrawalStatus == WithdrawalStatus.Waiting)
                        {
                            totalDebtPaid += (float)withdrawalItem.ReceiveDebt;
                        }
                    }
                }

                model.SellerDebt = model.SellerDebt - totalDebtPaid;
                if (model.SellerDebt < 0)
                    model.SellerDebt = 0;
            }

            model.SellerDebt = _entityHelper.ConvertFloatValueToTwoDigit(model.SellerDebt);
        }
        #endregion
    }
}