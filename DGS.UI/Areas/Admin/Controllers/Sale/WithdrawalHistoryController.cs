using Agrin2.Data;
using Agrin2.Helper.UIHelper.Form;
using Agrin2.Helper.UIHelper.Gird;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Communication;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource.Admin.Sale.Order;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Sale
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.TypicalUser)]
    public class WithdrawalHistoryController : BaseController
    {
        private IUserService _userService;
        private IProductUserService _productUserService;
        private IProductService _productService;
        private IPriceDiscountService _priceDiscountService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private IOrderItemService _orderItemService;
        private IPaymentService _paymentService;
        private ICouponService _couponService;
        private ICouponItemService _couponItemService;
        private ICouponOrderItemService _couponOrderItemService;
        private IProfitRangeHistoryService _profitRangeHistoryService;
        private IWithdrawalHistoryService _withdrawalHistoryService;
        private IWithdrawalCostService _withdrawalCostService;
        private IWithdrawalOrderItemHistoryService _withdrawalOrderItemHistoryService;
        private INotificationsService _notificationsService;
        private IEntityHelper _entityHelper;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderService;
        private IUnitOfWork _uow;

        public WithdrawalHistoryController(
            IUserService userService,
            IProductUserService productUserService,
            IProductService productService,
            IPriceDiscountService priceDiscountService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IOrderItemService orderItemService,
            IPaymentService paymentService,
            ICouponItemService couponItemService,
            ICouponOrderItemService couponOrderItemService,
            ICouponService couponService,
            IProfitRangeHistoryService profitRangeHistoryService,
            IWithdrawalHistoryService withdrawalHistoryService,
            IWithdrawalCostService withdrawalCostService,
            IWithdrawalOrderItemHistoryService withdrawalOrderItemHistoryService,
            INotificationsService notificationsService,
            IEntityHelper entityHelper,
            IEmailSender emailSender,
            IViewRenderServices viewRenderService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _productUserService = productUserService;
            _productService = productService;
            _priceDiscountService = priceDiscountService;
            _orderItemService = orderItemService;
            _paymentService = paymentService;
            _couponService = couponService;
            _couponItemService = couponItemService;
            _couponOrderItemService = couponOrderItemService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _profitRangeHistoryService = profitRangeHistoryService;
            _withdrawalHistoryService = withdrawalHistoryService;
            _withdrawalCostService = withdrawalCostService;
            _withdrawalOrderItemHistoryService = withdrawalOrderItemHistoryService;
            _notificationsService = notificationsService;
            _entityHelper = entityHelper;
            _emailSender = emailSender;
            _viewRenderService = viewRenderService;
            _uow = uow;
        }

        #region Index
        public IActionResult Index(Guid? sellerId, WithdrawalStatus? withdrawalStatus)
        {
            var model = new WithdrawalHistoryIndexViewModel
            {
                SellerId = sellerId,
                WithdrawalStatus = withdrawalStatus
            };

            return View(model);
        }

        public async Task<ActionResult> List(Guid? sellerId, WithdrawalStatus? withdrawalStatus, int pageNumber = 1, string filterParameters = null)
        {
            var withdrawalList = _withdrawalHistoryService.GetAll().Include(a => a.User).Include(a => a.WithdrawalPaymentTypes).OrderByDescending(c => c.Date).AsQueryable();
            var user = _userService.GetById(CurrentUser.UserId);
            if (user.UserType == UserType.Seller)
                withdrawalList = withdrawalList.Where(a => a.UserId == CurrentUser.UserId);

            if (sellerId != null && sellerId != Guid.Empty)
                withdrawalList = withdrawalList.Where(a => a.UserId == sellerId);

            if (withdrawalStatus != null)
                withdrawalList = withdrawalList.Where(a => a.WithdrawalStatus == withdrawalStatus);

            if (!string.IsNullOrEmpty(filterParameters))
            {
                withdrawalList = withdrawalFilter(filterParameters, withdrawalList);
            }
            var pagesCount = await getPagesCount(withdrawalList);
            withdrawalList = withdrawalList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.Date);
            var result = Mapper.Map<List<WithdrawalHistoryViewModelList>>(withdrawalList);
            var awroGridNuilder = new Agrin2GridBuilder<WithdrawalHistoryViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private static IQueryable<WithdrawalHistory> withdrawalFilter(string filterParameters, IQueryable<WithdrawalHistory> withdrawalList)
        {
            withdrawalList = withdrawalList.Where(c => c.Amount.ToString().Equals(filterParameters.ToLower())
                                          || c.WithdrawalNo.ToString().Contains(filterParameters.ToLower())
                                          || c.User.UserName.ToLower().Contains(filterParameters.ToLower())
                                          || c.User.Email.ToLower().Contains(filterParameters.ToLower()));
            return withdrawalList;
        }

        private async Task<int> getPagesCount(IQueryable<WithdrawalHistory> withdrawalList)
        {
            var tagsCount = await withdrawalList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }

        public IActionResult AcceptWithdrawalList(WithdrawalStatus id)
        {
            return View(model: id);
        }
        #endregion

        #region Detail
        public IActionResult Detail(Guid id)
        {
            var withdrawalHistory = _withdrawalHistoryService.GetAll().Where(a => a.Id == id).Include(a => a.WithdrawalPaymentTypes).FirstOrDefault();
            var model = Mapper.Map<WithdrawalHistoryDetailViewModel>(withdrawalHistory);

            var seller = _userService.GetById(withdrawalHistory.UserId);

            model.UserEmail = seller.Email;
            model.SellerId = seller.Id;

            model.UserType = _userService.GetById(CurrentUser.UserId).UserType;

            if (withdrawalHistory.OrderItemId != null && withdrawalHistory.OrderItemId != Guid.Empty)
                setSingleWithdrawalOrderModel(withdrawalHistory, model);
            else
                loadWithdrawalHistoryModel(model);

            if (model.SiteProfit <= 0)
                model.SiteProfit = 0;

            if (model.WithdrawalCost <= 0)
                model.WithdrawalCost = 0;

            model.Amount = _entityHelper.ConvertFloatValueToTwoDigit((float)(model.TotalProfit));
            model.AmountToPaid = _entityHelper.ConvertFloatValueToTwoDigit((float)(model.Amount - model.ReceiveDebt - model.WithdrawalCost));

            return View(model);
        }

        public IActionResult AcceptWithdrawal(Guid id)
        {
            var withdrawalHistory = _withdrawalHistoryService.GetById(id);
            var model = Mapper.Map<AcceptWithdrawalViewModel>(withdrawalHistory);
            return View(model);
        }

        [HttpPost]
        public IActionResult AcceptWithdrawal(AcceptWithdrawalViewModel model)
        {
            if (ModelState.IsValid)
            {
                var withdrawalHistory = _withdrawalHistoryService.GetById(model.Id);
                if (withdrawalHistory != null)
                {
                    withdrawalHistory.WithdrawalStatus = WithdrawalStatus.Accepted;
                    withdrawalHistory.TransactionId = model.TransactionId;
                    var withdrawalEmail = Mapper.Map<WithdrawalConfirmEmailViewModel>(withdrawalHistory);
                    setWithdrawalEmailModelValue(withdrawalHistory, withdrawalEmail);
                    setWithdrawalOrderItem(withdrawalHistory, OrderWithdrawalStatus.Accepted, withdrawalEmail);
                    SendWithdrawalInvoiceEmail(withdrawalEmail);
                    sendWithdrawalNotification(withdrawalHistory.WithdrawalNo, withdrawalHistory.UserId, null, false, model.Id);
                    _uow.Save();
                    return Json(new { success = true, message = OrderResource.WithdrawalAcceptSuccessfully });
                }
                else
                    return Json(new { success = false, message = OrderResource.InvalidWithdrawal });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });

        }

        private void setWithdrawalEmailModelValue(WithdrawalHistory withdrawalHistory, WithdrawalConfirmEmailViewModel withdrawalEmail)
        {
            var user = _userService.GetById(withdrawalHistory.UserId);
            var withdrawalCost = _withdrawalCostService.GetAll().Include(a => a.WithdrawalPaymentTypes).Where(a => a.WithdrawalPaymentTypesId == withdrawalHistory.WithdrawalPaymentTypesId).OrderByDescending(a => a.CreatedDate).FirstOrDefault();

            withdrawalEmail.WithdrawalCostAmount = withdrawalCost.Amount;
            withdrawalEmail.WithdrawalCostExchangeRate = withdrawalCost.ExchangeRate;
            withdrawalEmail.UserEmail = user.Email;
            withdrawalEmail.UserName = user.UserName;
            withdrawalEmail.WithdrawalPaymentTypesTitle = withdrawalCost.WithdrawalPaymentTypes.Title;
        }

        public IActionResult RejectWithdrawal(Guid id)
        {
            var withdrawalHistory = _withdrawalHistoryService.GetById(id);
            var model = Mapper.Map<RejectWithdrawalViewModel>(withdrawalHistory);
            return View(model);
        }

        [HttpPost]
        public IActionResult RejectWithdrawal(RejectWithdrawalViewModel model)
        {
            if (ModelState.IsValid)
            {
                var withdrawalHistory = _withdrawalHistoryService.GetById(model.Id);
                if (withdrawalHistory != null)
                {
                    withdrawalHistory.WithdrawalStatus = WithdrawalStatus.Rejected;
                    withdrawalHistory.Message = model.Message;
                    setWithdrawalOrderItem(withdrawalHistory, OrderWithdrawalStatus.NoWithdrawal, null);
                    sendWithdrawalNotification(withdrawalHistory.WithdrawalNo, withdrawalHistory.UserId, model.Message, true, model.Id);
                    _uow.Save();
                    return Json(new { success = true, message = OrderResource.WithdrawalRejectSuccessfully });
                }
                else
                    return Json(new { success = false, message = OrderResource.InvalidWithdrawal });
            }
            else
                return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult SellerWithdrawalHistory(Guid id)
        {
            return View(model: id);
        }

        private void setWithdrawalOrderItem(WithdrawalHistory withdrawalHistory, OrderWithdrawalStatus withdrawalStatus, WithdrawalConfirmEmailViewModel model)
        {
            if (withdrawalHistory.OrderItemId != null && withdrawalHistory.OrderItemId != Guid.Empty)
            {
                var orderItem = _orderItemService.GetById((Guid)withdrawalHistory.OrderItemId);
                orderItem.OrderWithdrawalStatus = withdrawalStatus;
                if (withdrawalStatus == OrderWithdrawalStatus.Accepted)
                {
                    model.OrderItemList.Add(calculateOrderProfit(orderItem, withdrawalHistory.Currency, withdrawalHistory.UserId));
                    model.RequestType = OrderResource.EmailRequestTypeSingleMessage;
                }
            }
            else
            {
                var withdrawalOrderItemHistoryList = _withdrawalOrderItemHistoryService.GetAll().Where(a => a.WithdrawalHistoryId == withdrawalHistory.Id).AsEnumerable();
                if (withdrawalOrderItemHistoryList.Any())
                {
                    var orderItemList = _orderItemService.GetAll().Include(a => a.ProductUser).Where(a => a.ProductUser.UserId == withdrawalHistory.UserId && (a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid)).AsEnumerable();

                    if (orderItemList.Any())
                    {
                        orderItemList = orderItemList.Join(withdrawalOrderItemHistoryList, a => a.Id, b => b.OrderItemId, (first, second) => first).AsEnumerable();
                        if (orderItemList.Any())
                        {
                            foreach (var orderItem in orderItemList)
                            {
                                orderItem.OrderWithdrawalStatus = withdrawalStatus;
                                if (withdrawalStatus == OrderWithdrawalStatus.Accepted)
                                {
                                    model.OrderItemList.Add(calculateOrderProfit(orderItem, withdrawalHistory.Currency, withdrawalHistory.UserId));
                                    model.RequestType = OrderResource.EmailRequestTypeMultiMessage;
                                }
                            }
                        }
                    }
                }
            }
        }

        private void sendWithdrawalNotification(int withdrawalNumber, Guid sellerId, string message, bool reject, Guid withdrawalId)
        {
            if (reject)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = sellerId,
                    Date = DateTime.UtcNow,
                    Title = NotificationMessageResource.AdminRejectWithdrawalTitle,
                    Message = String.Format(message, withdrawalNumber.ToString()),
                    NotificationType = NotificationType.AdminMessage,
                    EntityType = EntityType.WithdrawalHistory,
                    RelatedId = withdrawalId,
                };
                _notificationsService.SendNotification(model);
            }
            else
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = sellerId,
                    Date = DateTime.UtcNow,
                    Title = NotificationMessageResource.AdminAcceptWithdrawalTitle,
                    Message = String.Format(NotificationMessageResource.AdminAcceptWithdrawalMessage, withdrawalNumber.ToString()),
                    NotificationType = NotificationType.AdminMessage,
                    EntityType = EntityType.WithdrawalHistory,
                    RelatedId = withdrawalId,
                };
                _notificationsService.SendNotification(model);
            }
        }

        private WithdrawalConfirmOrderEmailViewModel calculateOrderProfit(OrderItem orderItem, Currency currency, Guid sellerId)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == orderItem.ProductUserId).FirstOrDefault();

            float sellerPrice = 0;
            float totalSale = 0;

            calculateSingleOrderProfit(currency, sellerId, ref totalSale, ref sellerPrice, orderItem, true);

            var model = new WithdrawalConfirmOrderEmailViewModel
            {
                ProductUserId = productUser.Id,
                EnglishTitle = productUser.Product.EnglishTitle,
                Price = _entityHelper.ConvertFloatValueToTwoDigit(sellerPrice),
                Currency = currency
            };

            return model;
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
            price = _entityHelper.ConvertFloatValueToTwoDigit(price);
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
            price = _entityHelper.ConvertFloatValueToTwoDigit(price);
            return price;
        }

        private void SendWithdrawalInvoiceEmail(WithdrawalConfirmEmailViewModel model)
        {
            model.Total = _entityHelper.ConvertFloatValueToTwoDigit(model.Amount - model.WithdrawalCost);

            var viewHtml = _viewRenderService.RenderToStringAsync("WithdrawalInvoiceEmail", model);
            _emailSender.SendEmailAsync(model.UserEmail, "Withdrawal Invoice", viewHtml.Result, null);
        }

        private void setSingleWithdrawalOrderModel(WithdrawalHistory withdrawalHistory, WithdrawalHistoryDetailViewModel model)
        {
            var orderItem = _orderItemService.GetById((Guid)withdrawalHistory.OrderItemId);
            if (orderItem != null)
            {
                float totalSales = 0;
                float sellerProfit = 0;

                calculateSingleOrderProfit(model.Currency, model.SellerId, ref totalSales, ref sellerProfit, orderItem, false);

                totalSales = _entityHelper.ConvertFloatValueToTwoDigit(totalSales);
                sellerProfit = _entityHelper.ConvertFloatValueToTwoDigit(sellerProfit);

                model.SiteProfit = _entityHelper.ConvertFloatValueToTwoDigit(totalSales - sellerProfit);

                loadSigelOrderProductContent(model, orderItem);
            }
        }

        private void loadSigelOrderProductContent(WithdrawalHistoryDetailViewModel model, OrderItem orderItem)
        {
            model.OrderNo = orderItem.OrderItemNo;
            var productUser = _productUserService.GetById(orderItem.ProductUserId);
            var product = _productService.GetById(productUser.ProductId);

            var productDetail = new WithdrawalHistoryProductViewModel
            {
                ProductContent = product.EnglishTitle,
                Quantity = orderItem.Quantity,
            };

            model.ProductsList.Add(productDetail);
        }

        private void loadWithdrawalHistoryModel(WithdrawalHistoryDetailViewModel model)
        {
            var withdrawalOrderItemHistoryList = _withdrawalOrderItemHistoryService.GetAll().Where(a => a.WithdrawalHistoryId == model.Id).AsEnumerable();
            if (withdrawalOrderItemHistoryList.Any())
            {
                var orderItemList = _orderItemService.GetAll().Include(a => a.ProductUser).Where(a => a.ProductUser.UserId == model.SellerId && (a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid)).AsEnumerable();

                if (orderItemList.Any())
                {
                    orderItemList = orderItemList.Join(withdrawalOrderItemHistoryList, a => a.Id, b => b.OrderItemId, (first, second) => first).AsEnumerable();
                    if (orderItemList.Any())
                    {
                        loadProductContent(model, orderItemList);
                        loadSiteProfit(model, orderItemList);
                    }
                }
            }
        }

        private void loadProductContent(WithdrawalHistoryDetailViewModel model, IEnumerable<OrderItem> orderItemList)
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

        private void loadSiteProfit(WithdrawalHistoryDetailViewModel model, IEnumerable<OrderItem> orderItemList)
        {
            float totalSales = 0;
            float sellerProfit = 0;

            foreach (var orderItem in orderItemList)
            {
                if (orderItem.OrderStatus == OrderStatus.Paid || orderItem.OrderStatus == OrderStatus.InPerson)
                    calculateSingleOrderProfit(model.Currency, model.SellerId, ref totalSales, ref sellerProfit, orderItem, false);
            }

            model.SiteProfit = _entityHelper.ConvertFloatValueToTwoDigit(totalSales - sellerProfit);
        }

        private void calculateSingleOrderProfit(Currency currency, Guid sellerId, ref float totalSales, ref float sellerProfit, OrderItem orderItem, bool inEmail)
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


            sellerProfit += sellerPrice;

            if (inEmail && orderItem.OrderStatus == OrderStatus.InPerson)
            {
                float cashDeliveryAmount = calculateSingleOrderInPersonCoupon(orderItem, currency, orginalPrice);
                sellerProfit -= cashDeliveryAmount;
            }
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

            return cashDeliveryAmount;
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
                {
                    price = price / (1 + (profitRangeHistory.Rate / 100));
                }
            }

            return price;
        }
        #endregion
    }
}
