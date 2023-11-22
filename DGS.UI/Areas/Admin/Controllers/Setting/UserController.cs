using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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
using DGS.Core.Services.Chat;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Review;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Admin.Commudity.Category;
using DGS.Resource.Resource.Admin.Setting.User;
using DGS.Resource.Resource.Notifications.NotificationMessage;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Areas.Admin.ViewModels.Setting;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Attributes;
using DGS.UI.Controllers;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SignalR.Signals.User;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Notifications;
using DGS.UI.ViewModels.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Newtonsoft.Json;
using static DGS.UI.Attributes.AdminAuthorizationAttribute;
using static DGS.UI.Attributes.AuthorizationAttribute;

namespace DGS.UI.Areas.Admin.Controllers.Setting
{
    [Area("Admin")]
    [SiteSetting]
    [SetLanguage]
    [AdminAuthorization(Type = AdminAuthorizationType.AdminUser)]
    public class UserController : BaseController
    {
        private IUserService _userService;
        private IRolesService _rolesService;
        private ICountryService _countryService;
        private IUserAddressService _userAddressService;
        private IUserBlockHistoryService _userBlockHistoryService;
        private IUserLoginActivityService _userLoginActivityService;
        private IPermissionService _permissionService;
        private INotificationsService _notificationsService;
        private IDocumentService _documentService;
        private IProductUserService _productUserService;
        private IOrderItemService _orderItemService;
        private ICommentService _commentService;
        private IPriceDiscountService _priceDiscountService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private IPaymentService _paymentService;
        private IOrderItemRefundService _orderItemRefundService;
        private ICouponService _couponService;
        private IProfitRangeService _profitRangeService;
        private IProfitRangeHistoryService _profitRangeHistoryService;
        private ICouponItemService _couponItemService;
        private ICouponOrderItemService _couponOrderItemService;
        private IProductCategoryService _productCategoryService;
        private IViewRenderServices _viewRenderServices;
        private IWithdrawalHistoryService _withdrawalHistoryService;
        private IConversationService _conversationService;
        private IEntityHelper _entityHelper;
        private IEmailSender _emailSender;
        private IUserHub _userHub;
        private IUnitOfWork _uow;
        public UserController(
            IUserService userService,
            IRolesService rolesService,
            ICountryService countryService,
            IUserAddressService userAddressService,
            IUserBlockHistoryService userBlockHistoryService,
            IUserLoginActivityService userLoginActivityService,
            IProfitRangeService profitRangeService,
            IProfitRangeHistoryService profitRangeHistoryService,
            IPermissionService permissionService,
            INotificationsService notificationsService,
            IOrderItemRefundService orderItemRefundService,
            IDocumentService documentService,
            IProductUserService productUserService,
            IProductCategoryService productCategoryService,
            IOrderItemService orderItemService,
            ICommentService commentService,
            IWithdrawalHistoryService withdrawalHistoryService,
            IConversationService conversationService,
            IPriceDiscountService priceDiscountService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IPaymentService paymentService,
            ICouponItemService couponItemService,
            ICouponOrderItemService couponOrderItemService,
            IViewRenderServices viewRenderServices,
            ICouponService couponService,
            IEntityHelper entityHelper,
            IEmailSender emailSender,
            IUserHub userHub,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, httpContextAccessor)
        {
            _userService = userService;
            _userBlockHistoryService = userBlockHistoryService;
            _rolesService = rolesService;
            _countryService = countryService;
            _userAddressService = userAddressService;
            _userLoginActivityService = userLoginActivityService;
            _permissionService = permissionService;
            _notificationsService = notificationsService;
            _documentService = documentService;
            _orderItemRefundService = orderItemRefundService;
            _productUserService = productUserService;
            _orderItemService = orderItemService;
            _commentService = commentService;
            _withdrawalHistoryService = withdrawalHistoryService;
            _conversationService = conversationService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _priceDiscountService = priceDiscountService;
            _paymentService = paymentService;
            _couponService = couponService;
            _couponItemService = couponItemService;
            _couponOrderItemService = couponOrderItemService;
            _profitRangeService = profitRangeService;
            _profitRangeHistoryService = profitRangeHistoryService;
            _productCategoryService = productCategoryService;
            _viewRenderServices = viewRenderServices;
            _entityHelper = entityHelper;
            _emailSender = emailSender;
            _userHub = userHub;
            _uow = uow;
        }

        #region Index
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> List(int pageNumber = 1, string filterParameters = null, string textSearch = null)
        {
            var usersList = _userService.GetAll().OrderByDescending(a => a.CreatedDate).AsQueryable();
            if (!string.IsNullOrEmpty(textSearch))
            {
                usersList = userTextFilter(textSearch, usersList);
            }
            if (!string.IsNullOrEmpty(filterParameters))
            {
                usersList = userFilter(filterParameters, usersList);
            }
            var pagesCount = await getPagesCount(usersList);

            usersList = usersList.OrderByDescending(a => a.CreatedDate).AsQueryable();

            usersList = usersList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<UserViewModelList>>(usersList);
            var awroGridNuilder = new Agrin2GridBuilder<UserViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private IQueryable<User> userFilter(string filterParameters, IQueryable<User> result)
        {
            var filterModel = JsonConvert.DeserializeObject<UserFilterViewModel>(filterParameters);
            if (filterModel != null)
            {
                if (!string.IsNullOrEmpty(filterModel.UserName))
                    result = result.Where(c => c.UserName.ToLower().Contains(filterModel.UserName.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.EnglishName))
                    result = result.Where(c => c.EnglishName.ToLower().Contains(filterModel.EnglishName.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.KurdishName))
                    result = result.Where(c => c.KurdishName.ToLower().Contains(filterModel.KurdishName.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.ArabicName))
                    result = result.Where(c => c.ArabicName.ToLower().Contains(filterModel.ArabicName.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.Email))
                    result = result.Where(c => c.Email.ToLower().Contains(filterModel.Email.ToLower()));
                if (!string.IsNullOrEmpty(filterModel.Mobile))
                    result = result.Where(c => c.Mobile.ToLower().Contains(filterModel.Mobile.ToLower()));
                if (!filterModel.UserType.Equals(null))
                    result = result.Where(a => a.UserType == filterModel.UserType);
                if (filterModel.UserRoleId != null && filterModel.UserRoleId != Guid.Empty)
                {
                    var permissions = _permissionService.GetAll().Where(c => c.RoleId == filterModel.UserRoleId);
                    result = result.Join(permissions, p => p.Id, c => c.UserId, (first, second) => first);
                }
            }
            return result;
        }

        private IQueryable<User> userTextFilter(string textSearch, IQueryable<User> result)
        {
            result = result.Where(c => c.EnglishName.ToLower().Contains(textSearch.ToLower())
                                     || c.ArabicName.ToLower().Contains(textSearch.ToLower())
                                     || c.KurdishName.ToLower().Contains(textSearch.ToLower())
                                     || c.Email.ToLower().Contains(textSearch.ToLower())
                                     || c.UserName.ToLower().Contains(textSearch.ToLower())
                                     || c.FamilyName.ToLower().Contains(textSearch.ToLower())
                                     || c.Mobile.ToLower().Contains(textSearch.ToLower())
                                     || c.Tell.ToLower().Contains(textSearch.ToLower())
                                     || c.TaxNumber.ToLower().Contains(textSearch.ToLower())
                                     || c.RegistrationNumber.ToLower().Contains(textSearch.ToLower())
                                     || c.MobileCode.ToLower().Contains(textSearch.ToLower()));
            return result;
        }

        private async Task<int> getPagesCount(IQueryable<User> usersList)
        {
            var tagsCount = await usersList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion

        #region Seller List
        public IActionResult SellerList()
        {
            return View();
        }

        public async Task<IActionResult> GetSellerList(int pageNumber = 1, string filterParameters = null)
        {
            var usersList = _userService.GetAll().Where(a => a.UserType == UserType.Seller);
            if (!string.IsNullOrEmpty(filterParameters))
            {
                usersList = userTextFilter(filterParameters, usersList);
            }
            var pagesCount = await getPagesCount(usersList);
            usersList = usersList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.UserName);
            var result = Mapper.Map<List<SellerViewModelList>>(usersList);
            var awroGridNuilder = new Agrin2GridBuilder<SellerViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        public IActionResult SellerDetail(Guid id)
        {
            var model = new SellerDetailViewModel();
            model.SellerId = id;
            var user = _userService.GetById(id);
            model.UserName = user.UserName;
            model.Email = user.Email;
            model.AvailableProducts = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted && a.UserId == id).Count();
            model.NumberOfSales = _orderItemService.GetAll().Include(a => a.ProductUser).Where(a => a.ProductUser.UserId == id).Sum(a => a.Quantity);
            model.NumberOfLike = _commentService.GetAll().Include(a => a.ProductUser).Where(a => a.CommentTypes == Core.DomainModels.Review.CommentType.Like && a.ProductUser.UserId == id).Count();
            model.NumberOfComplaint = _commentService.GetAll().Include(a => a.ProductUser).Where(a => a.CommentTypes == Core.DomainModels.Review.CommentType.Dislike && a.ProductUser.UserId == id).Count();
            laodCurrency(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult GetSellerProfitByCurrency(Currency currencyValue, Guid sellerId)
        {
            var model = new SellerProfitViewModel();
            getSellerProfit(sellerId, currencyValue, model);
            return Json(new { success = true, model });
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

        private float setPriceDiscount(OrderItem orderItem, float price)
        {
            if (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty)
            {
                var priceDiscountRate = _priceDiscountService.GetById((Guid)orderItem.PriceDiscountId).Rate;
                price = price - (price * priceDiscountRate) / 100;
            }

            return price;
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

        private void laodCurrency(SellerDetailViewModel model)
        {
            model.CurrencyList = ListHelper.GetEnumIntItems<Currency>(withSelectedItems: true);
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

        public IActionResult Emails()
        {
            return View();
        }

        public async Task<IActionResult> EmailList(int pageNumber = 1, string filterParameters = null)
        {
            var usersList = _userService.GetAll().Where(a => a.UserType == UserType.Seller);
            if (!string.IsNullOrEmpty(filterParameters))
            {
                usersList = userTextFilter(filterParameters, usersList);
            }
            var pagesCount = await getPagesCount(usersList);
            usersList = usersList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.UserName);
            var result = Mapper.Map<List<EmailViewModelList>>(usersList);
            var awroGridNuilder = new Agrin2GridBuilder<EmailViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        public async Task<IActionResult> CustomerEmailList(int pageNumber = 1, string filterParameters = null)
        {
            var usersList = _userService.GetAll().Where(a => a.UserType == UserType.Customer);
            if (!string.IsNullOrEmpty(filterParameters))
            {
                usersList = userTextFilter(filterParameters, usersList);
            }
            var pagesCount = await getPagesCount(usersList);
            usersList = usersList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.UserName);
            var result = Mapper.Map<List<EmailViewModelList>>(usersList);
            var awroGridNuilder = new Agrin2GridBuilder<EmailViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        #endregion

        #region Create/Edit
        public async Task<IActionResult> Create()
        {
            var model = new UserViewModel();
            loadUserType(model);
            loadUserRoles(model, false);
            laodCountries(model);
            await setUserCode(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserViewModel model)
        {
            ModelState.Remove("UserAddress.City");
            ModelState.Remove("UserAddress.HouseNumber");
            ModelState.Remove("UserAddress.State");
            ModelState.Remove("UserAddress.Street");
            ModelState.Remove("UserAddress.CountryTitle");
            ModelState.Remove("UserAddress.ZipCode");
            ModelState.Remove("UserAddress.CountryId");

            if (ModelState.IsValid)
            {
                await setUserCode(model);

                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });

                var existUserName = _userService.GetAll().Where(a => a.UserName == model.UserName).FirstOrDefault();
                if (existUserName != null)
                    return Json(new { success = false, message = UserResource.DuplicateUserName });

                var existMobile = _userService.GetAll().Where(a => a.Mobile == model.Mobile).FirstOrDefault();
                if (existMobile != null)
                    return Json(new { success = false, message = UserResource.DuplicateMobile });

                var existEmail = _userService.GetAll().Where(a => a.Email == model.Email).FirstOrDefault();
                if (existEmail != null)
                    return Json(new { success = false, message = UserResource.DuplicateEmail });

                if (model.UserType == UserType.Admin || model.UserType == UserType.SubAdmin)
                {
                    if (string.IsNullOrWhiteSpace(model.Password))
                        return Json(new { success = false, message = UserResource.PasswordRequired });
                    else
                    {
                        if (!model.ConfirmPassword.Equals(model.Password))
                            return Json(new { success = false, message = UserResource.PasswordDoesNotMatch });
                        else
                        {
                            var regex = Regex.Match(model.Password, @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$");
                            if (!regex.Success)
                                return Json(new { success = false, message = UserResource.PasswordComplexity });
                        }
                    }
                }

                var obj = Mapper.Map<User>(model);
                obj.Password = Encrypt(obj.Password);
                obj.CreatedDate = DateTime.Now;
                obj.IsConfirmed = true;
                _userService.Add(obj);
                if (model.UserType == UserType.SubAdmin)
                    addBasePermission(obj.Id);

                addUserPermission(model.UserRoles, obj.Id);
                if (model.UserAddress.CountryId != null && model.UserAddress.CountryId != Guid.Empty)
                    addUserDefaultAddress(model.UserAddress, obj.Id);

                _uow.Save();

                updateSiteMap();
                return Json(new { success = true, message = UserResource.UserSavedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public IActionResult Edit(Guid id)
        {
            var obj = _userService.GetById(id);
            var model = Mapper.Map<UserViewModel>(obj);
            model.Password = Decrypt(model.Password, false);
            model.ConfirmPassword = model.Password;
            model.IsEdit = true;
            model.CurrentUserName = model.UserName;
            model.CurrentMobile = model.Mobile;
            model.CurrentEmail = model.Email;
            loadUserType(model);
            loadUserRoles(model, true);
            loadUserDefaultAddress(model);
            laodCountries(model);
            return View("Create", model);
        }

        [HttpPost]
        public IActionResult Edit(UserViewModel model)
        {
            ModelState.Remove("UserAddress.City");
            ModelState.Remove("UserAddress.HouseNumber");
            ModelState.Remove("UserAddress.State");
            ModelState.Remove("UserAddress.Street");
            ModelState.Remove("UserAddress.CountryTitle");
            ModelState.Remove("UserAddress.ZipCode");
            ModelState.Remove("UserAddress.CountryId");

            if (ModelState.IsValid)
            {
                if (model.Code == 0)
                    return Json(new { success = false, zeroCode = true, message = BaseResource.AnErrorOccurred });


                if (model.UserType == UserType.Admin || model.UserType == UserType.SubAdmin)
                {
                    if (string.IsNullOrWhiteSpace(model.Password))
                        return Json(new { success = false, message = UserResource.PasswordRequired });
                    else
                    {
                        if (!model.ConfirmPassword.Equals(model.Password))
                            return Json(new { success = false, message = UserResource.PasswordDoesNotMatch });
                        else
                        {
                            var regex = Regex.Match(model.Password, @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[$@$!%*#?&])[A-Za-z\d$@$!%*#?&]{8,}$");
                            if (!regex.Success)
                                return Json(new { success = false, message = UserResource.PasswordComplexity });
                        }
                    }
                }

                var obj = _userService.GetById(model.Id);

                if (model.IsSuspended)
                    checkSuspendedUser(model.IsSuspended, obj.IsSuspended, obj.Id);

                setAccountEmail(model.IsSuspended, obj.IsSuspended, obj.EnglishName, obj.Email);

                Mapper.Map(model, obj);

                var existUserName = _userService.GetAll().Where(a => a.UserName == model.UserName).FirstOrDefault();
                if (existUserName != null && existUserName.UserName != model.CurrentUserName)
                    return Json(new { success = false, message = UserResource.DuplicateUserName });

                if (!string.IsNullOrWhiteSpace(model.Mobile))
                {
                    var existMobile = _userService.GetAll().Where(a => a.Mobile == model.Mobile).FirstOrDefault();
                    if (existMobile != null && existMobile.Mobile != model.CurrentMobile)
                        return Json(new { success = false, message = UserResource.DuplicateMobile });
                }

                var existEmail = _userService.GetAll().Where(a => a.Email == model.Email).FirstOrDefault();
                if (existEmail != null && existEmail.Email != model.CurrentEmail)
                    return Json(new { success = false, message = UserResource.DuplicateEmail });

                obj.Password = Encrypt(obj.Password);
                obj.IsConfirmed = true;
                updateUserPermission(model, obj);

                if (model.UserAddress.CountryId != null && model.UserAddress.CountryId != Guid.Empty)
                    updateUserDefaultAddress(model.UserAddress, obj.Id);

                _uow.Save();

                updateSiteMap();
                return Json(new { success = true, message = UserResource.UserEditedSuccessfully });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }
        #endregion

        #region Delete
        [HttpPost]
        public IActionResult Delete(Guid id)
        {
            var obj = _userService.GetById(id);
            if (obj != null)
            {
                try
                {
                    deleteUserAddress(obj);
                    deleteUserPermission(obj);
                    _userService.Delete(obj);
                    _uow.Save();
                    updateSiteMap();
                    return Json(new { success = true, message = UserResource.UserDeletedSuccessfully });
                }
                catch
                {
                    return Json(new { success = false, message = CategoryResource.YouCanNotDeleteThisitem });
                }
            }
            else
                return Json(new { success = false, message = BaseResource.AnErrorOccurred });
        }

        private void deleteUserPermission(User obj)
        {
            var userPermisions = _permissionService.GetAll().Where(a => a.UserId == obj.Id);
            if (userPermisions.Any())
            {
                foreach (var permissionItem in userPermisions)
                {
                    _permissionService.Delete(permissionItem);
                }
            }
        }

        private void deleteUserAddress(User obj)
        {
            var userAddreses = _userAddressService.GetAll().Where(a => a.UserId == obj.Id);
            if (userAddreses.Any())
            {
                foreach (var addressItem in userAddreses)
                {
                    _userAddressService.Delete(addressItem);
                }
            }
        }
        #endregion

        #region Start Selling
        public IActionResult RequestToBecomeSeller(bool inIndex)
        {
            return View(model: inIndex);
        }

        public async Task<IActionResult> RequestToBecomeSellerList(int pageNumber = 1, string filterParameters = null)
        {
            var usersList = _userService.GetAll().Where(a => a.RequestBecomeSeller == true);
            if (!string.IsNullOrEmpty(filterParameters))
            {
                usersList = userTextFilter(filterParameters, usersList);
            }
            var pagesCount = await getPagesCount(usersList);
            usersList = usersList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.UserName);
            var result = Mapper.Map<List<UserRequestViewModelList>>(usersList);
            var awroGridNuilder = new Agrin2GridBuilder<UserRequestViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        public IActionResult UserRequestDetail(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                var model = new UserRequestDetailViewModel();
                model.UserInformation = Mapper.Map<UserDetailViewModel>(user);
                loadUserAddresses(user, model);
                getUserDocuments(user, model);
                return View(model);
            }
            else
                return Json(new { success = false, message = BaseResource.UserNotFound });
        }

        [HttpPost]
        public async Task<IActionResult> AcceptRequestToSeller(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                user.UserType = UserType.Seller;
                if (user.RequestBecomeSellerType == SellerType.Individual)
                    user.SellerType = SellerType.Individual;
                else if (user.RequestBecomeSellerType == SellerType.Business)
                    user.SellerType = SellerType.Business;
                user.RequestBecomeSellerStatus = RequestBecomeSellerStatus.Accepted;
                sendRequestToBecomeSellerNotification(user.Id, true, null);
                sendRequestToBecomeSellerEmail(user);
                await setSellerConversation(user);
                _uow.Save();
                return Json(new { success = true, message = UserResource.RequsestAccept });
            }
            else
                return Json(new { success = false, message = UserResource.InvalidUser });
        }

        public IActionResult RejectUserRequestDetail(Guid id)
        {
            var user = _userService.GetById(id);
            var model = Mapper.Map<RejectUserRequestViewModel>(user);
            return View(model);
        }

        [HttpPost]
        public IActionResult RejectUserRequestDetail(RejectUserRequestViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.GetById(model.Id);
                if (user != null)
                {
                    user.RequestBecomeSellerStatus = RequestBecomeSellerStatus.Rejected;
                    user.SellerType = SellerType.None;
                    sendRequestToBecomeSellerNotification(user.Id, false, model.Message);
                    _uow.Save();
                    return Json(new { success = true, message = UserResource.RequsestReject });
                }
                else
                    return Json(new { success = false, message = UserResource.InvalidUser });
            }
            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void sendRequestToBecomeSellerNotification(Guid reciverId, bool accept, string message)
        {
            if (accept)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = reciverId,
                    Date = DateTime.UtcNow,
                    Title = NotificationMessageResource.BecomSellerAcceptTitle,
                    Message = NotificationMessageResource.BecomeSellerAcceptMessage,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.CustomerRequestToSellerList,
                    RelatedId = reciverId,
                };
                _notificationsService.SendNotification(model);
            }
            else
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = reciverId,
                    Date = DateTime.UtcNow,
                    Title = NotificationMessageResource.BecomeSellerRejectTitle,
                    Message = message,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.CustomerRequestToSellerList,
                    RelatedId = reciverId,
                };
                _notificationsService.SendNotification(model);
            }
        }

        private void sendRequestToBecomeSellerEmail(User user)
        {
            var model = new RequestBecomeSellerEmailViewModel
            {
                Name = user.UserName
            };

            var viewHtml = _viewRenderServices.RenderToStringAsync("RequestBecomeSellerEmail", model);
            _emailSender.SendEmailAsync(user.Email, "Request to become a seller", viewHtml.Result, null);
        }

        private void getUserDocuments(User user, UserRequestDetailViewModel model)
        {
            var personalDocumentList = _documentService.GetAll().Where(a => a.RelatedId == user.Id && a.DocumentType == DocumentType.UserPersonalFile).AsEnumerable();
            if (personalDocumentList.Any())
                model.UserPersonalFile = Mapper.Map<List<DocumentViewModel>>(personalDocumentList);

            if (user.RequestBecomeSellerType == SellerType.Individual)
            {
                var addressDocumentList = _documentService.GetAll().Where(a => a.RelatedId == user.Id && a.DocumentType == DocumentType.UserAddressFile).AsEnumerable();
                if (addressDocumentList.Any())
                    model.UserAddressFile = Mapper.Map<List<DocumentViewModel>>(addressDocumentList);
            }

            else if (user.RequestBecomeSellerType == SellerType.Business)
            {
                var businessDocumentList = _documentService.GetAll().Where(a => a.RelatedId == user.Id && a.DocumentType == DocumentType.UserBusinessFile).AsEnumerable();
                if (businessDocumentList.Any())
                    model.UserBusinessFile = Mapper.Map<List<DocumentViewModel>>(businessDocumentList);

                var certificateBusinessDocumentList = _documentService.GetAll().Where(a => a.RelatedId == user.Id && a.DocumentType == DocumentType.UserCertificateBusinessFile).AsEnumerable();
                if (businessDocumentList.Any())
                    model.UserCertificateBusinessFile = Mapper.Map<List<DocumentViewModel>>(certificateBusinessDocumentList);
            }
        }

        private void loadUserAddresses(User user, UserRequestDetailViewModel model)
        {
            var registeredAddress = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == user.Id && a.AddressType == AddressType.RegisteredAddress).FirstOrDefault();
            if (registeredAddress != null)
                model.UserRegisteredAddress = Mapper.Map<AddressViewModel>(registeredAddress);

            if (user.RequestBecomeSellerType == SellerType.Business)
            {
                var businessAddress = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == user.Id && a.AddressType == AddressType.BusinessAddress).FirstOrDefault();
                if (businessAddress != null)
                    model.UserBusinessAddress = Mapper.Map<AddressViewModel>(businessAddress);

                var residentialAddress = _userAddressService.GetAll().Include(a => a.Country).Where(a => a.UserId == user.Id && a.AddressType == AddressType.ResidentialAddress).FirstOrDefault();
                if (residentialAddress != null)
                    model.UserResidentialAddress = Mapper.Map<AddressViewModel>(residentialAddress);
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
        #endregion

        #region Verification Request
        public IActionResult VerificationRequest(bool inIndex)
        {
            return View(model: inIndex);
        }

        public async Task<IActionResult> VerificationRequestList(int pageNumber = 1, string filterParameters = null)
        {
            var usersList = _userService.GetAll().Where(a => a.VerificationStatus == VerificationStatus.Requested || a.VerificationStatus == VerificationStatus.Rejected || a.VerificationStatus == VerificationStatus.Accepted);
            if (!string.IsNullOrEmpty(filterParameters))
            {
                usersList = userTextFilter(filterParameters, usersList);
            }

            var pagesCount = await getPagesCount(usersList);
            usersList = usersList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderBy(c => c.UserName);
            var result = Mapper.Map<List<UserVerificationRequestViewModelList>>(usersList);
            var awroGridNuilder = new Agrin2GridBuilder<UserVerificationRequestViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        public IActionResult VerificationRequestDetails(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                var model = new VerificationRequestDetailsViewModel();
                model.UserInformation = Mapper.Map<UserDetailViewModel>(user);
                loadUserVerificationRequestDocuments(user, model);
                return View(model);
            }
            else
                return Json(new { success = false, message = BaseResource.UserNotFound });
        }

        [HttpPost]
        public async Task<IActionResult> AcceptVerificationRequest(Guid id)
        {
            var user = _userService.GetById(id);
            if (user != null)
            {
                user.IsVerified = true;
                user.VerificationStatus = VerificationStatus.Accepted;
                await addUserChatList(id);
                sendUserVerificationAccountNotificatio(user, null, true);
                setUserVerificationAccountEmail(user, null, true);
                _uow.Save();
                return Json(new { success = true, message = UserResource.RequsestAccept });
            }
            else
                return Json(new { success = false, message = UserResource.InvalidUser });
        }

        public IActionResult RejectVerificationRequest(Guid id)
        {
            var user = _userService.GetById(id);
            var model = Mapper.Map<RejectUserRequestViewModel>(user);
            return View(model);
        }

        [HttpPost]
        public IActionResult RejectVerificationRequest(RejectUserRequestViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.GetById(model.Id);
                if (user != null)
                {
                    user.IsVerified = false;
                    user.VerificationStatus = VerificationStatus.Rejected;
                    sendUserVerificationAccountNotificatio(user, model.Message, false);
                    setUserVerificationAccountEmail(user, model.Message, false);
                    _uow.Save();
                    return Json(new { success = true, message = UserResource.RequsestReject });
                }
                else
                    return Json(new { success = false, message = UserResource.InvalidUser });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        private void loadUserVerificationRequestDocuments(User user, VerificationRequestDetailsViewModel model)
        {
            var passportImage = _documentService.GetAll().Where(a => a.RelatedId == user.Id && a.DocumentType == DocumentType.UserPassportImage).FirstOrDefault();
            if (passportImage != null)
                model.UserPassportImage = Mapper.Map<DocumentViewModel>(passportImage);

            var selfiePhoto = _documentService.GetAll().Where(a => a.RelatedId == user.Id && a.DocumentType == DocumentType.UserSelfiePhoto).FirstOrDefault();
            if (selfiePhoto != null)
                model.UserSelfiePhoto = Mapper.Map<DocumentViewModel>(selfiePhoto);
        }

        private void sendUserVerificationAccountNotificatio(User user, string message, bool isAccept)
        {
            if (isAccept)
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = user.Id,
                    Date = DateTime.UtcNow,
                    Title = NotificationMessageResource.AccountHasBeenVerifiedTitle,
                    Message = NotificationMessageResource.AccountHasBeenVerifiedMessage,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.AccountVerification,
                    RelatedId = user.Id,
                };
                _notificationsService.SendNotification(model);
            }
            else
            {
                var model = new SendNotificationViewModel
                {
                    Id = Guid.NewGuid(),
                    From = CurrentUser.UserId,
                    To = user.Id,
                    Date = DateTime.UtcNow,
                    Title = NotificationMessageResource.AccountHasBeenRejectTitle,
                    Message = message,
                    NotificationType = NotificationType.Typical,
                    EntityType = EntityType.AccountVerification,
                    RelatedId = user.Id,
                };
                _notificationsService.SendNotification(model);
            }
        }

        private void setUserVerificationAccountEmail(User user, string message, bool isAccept)
        {
            if (isAccept)
            {
                var callBackUrl = Url.Action("Index", "Order", values: new { Area = "Customer" }, protocol: Request.Scheme);
                string title = NotificationMessageResource.AccountHasBeenVerifiedTitle;
                string viewName = "AcceptVerificationRequestEmail";

                var model = new VerifyAccountEmailViewModel
                {
                    Email = user.Email,
                    Name = user.UserName,
                    PageLink = callBackUrl
                };

                sendNotVerifiedAccountEmail(model, title, viewName);
            }
            else
            {
                var callBackUrl = Url.Action("Verify", "Account", values: new { Area = "Customer" }, protocol: Request.Scheme);
                string title = NotificationMessageResource.AccountHasBeenRejectTitle;
                string viewName = "RejectVerificationRequestEmail";

                var model = new VerifyAccountEmailViewModel
                {
                    Email = user.Email,
                    Name = user.UserName,
                    PageLink = callBackUrl,
                    Message = message
                };

                sendNotVerifiedAccountEmail(model, title, viewName);
            }
        }

        private void sendNotVerifiedAccountEmail(VerifyAccountEmailViewModel model, string title, string viewName)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync(viewName, model);
            _emailSender.SendEmailAsync(model.Email, title, viewHtml.Result, null);
        }

        private async Task addUserChatList(Guid userId)
        {
            var orderItemList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == userId && (a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson));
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
        #endregion

        #region Other Function
        [HttpPost]
        public IActionResult GetMobileCode(Guid id)
        {
            var country = _countryService.GetById(id);
            return Json(new { success = true, code = country.CountryCode });
        }

        public IActionResult LoginActivity(Guid id)
        {
            var model = new List<UserLoginActivityViewModel>();

            var loginActivityList = _userLoginActivityService.GetAll().Where(a => a.UserId == id).OrderByDescending(a => a.EnterDate).AsQueryable();
            if (loginActivityList.Any())
                model = Mapper.Map<List<UserLoginActivityViewModel>>(loginActivityList);

            return View(model);
        }

        private async Task setUserCode(UserViewModel model)
        {
            var existCode = _userService.GetAll().AsEnumerable().Select(b => b.Code);
            if (existCode.Any())
            {
                var code = _userService.GetAll().AsEnumerable().Select(b => b.Code).Max() + 1;
                var productCode = await _userService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();

                while (productCode != null)
                {
                    code += 1;
                    productCode = await _userService.GetAll().Where(a => a.Code == code).FirstOrDefaultAsync();
                }

                model.Code = code;
            }
            else
                model.Code = 10001;
        }

        private void loadUserRoles(UserViewModel model, bool editMode)
        {
            var roles = _rolesService.GetAll();
            model.RolesList = Mapper.Map<List<RolesViewModel>>(roles);
            if (editMode)
                model.UserRoles = _permissionService.GetAll().Where(r => r.UserId == model.Id).Select(r => r.RoleId).ToList();
        }

        private static void loadUserType(UserViewModel model)
        {
            model.UserTypeList = ListHelper.GetEnumItems<UserType>(withSelecteItems: true);
        }

        private void addUserPermission(List<Guid> UserRoles, Guid userId)
        {
            if (UserRoles != null)
            {
                if (UserRoles.Count() > 0)
                {
                    foreach (var item in UserRoles)
                    {
                        var permission = new Permission
                        {
                            UserId = userId,
                            RoleId = item,
                            Id = Guid.NewGuid()
                        };
                        _permissionService.Add(permission);
                    }
                }
            }
        }

        private void addBasePermission(Guid userId)
        {
            var baseRole = _rolesService.GetAll().Where(a => a.Title == "Base Roles").FirstOrDefault();
            if (baseRole != null)
            {
                var permission = new Permission
                {
                    UserId = userId,
                    RoleId = baseRole.Id,
                    Id = Guid.NewGuid()
                };
                _permissionService.Add(permission);
            }
        }

        private void updateUserPermission(UserViewModel model, User obj)
        {
            var recentUserPermission = _permissionService.GetAll().Where(r => r.UserId == model.Id).Select(r => r.RoleId).ToList();
            if (model.UserRoles != null)
            {
                var mustBeAddUserPermission = model.UserRoles.Except(recentUserPermission).ToList();
                addUserPermission(mustBeAddUserPermission, obj.Id);
                var mustBeRemoveUserPermission = recentUserPermission.Except(model.UserRoles).ToList();
                deleteUserPermission(mustBeRemoveUserPermission, obj.Id);
            }
            else
                deleteUserPermission(recentUserPermission, obj.Id);
        }

        private void deleteUserPermission(List<Guid> UserRoles, Guid userId)
        {
            foreach (var item in UserRoles)
            {
                var permissions = _permissionService.GetAll().Where(a => a.RoleId == item && a.UserId == userId).FirstOrDefault();
                _permissionService.Delete(permissions);
            }
        }

        public JsonResult CheckUserName(string username)
        {
            var userNameExist = _userService.GetAll().Where(a => a.UserName == username).SingleOrDefault();
            if (userNameExist != null)
                return Json(false);
            else
                return Json(true);
        }

        public JsonResult CheckMobile(string mobile)
        {
            var mobileExist = _userService.GetAll().Where(a => a.Mobile == mobile).SingleOrDefault();
            if (mobileExist != null)
                return Json(false);
            else
                return Json(true);
        }

        public JsonResult CheckEmail(string email)
        {
            var emailExist = _userService.GetAll().Where(a => a.Email == email).SingleOrDefault();
            if (emailExist != null)
                return Json(false);
            else
                return Json(true);
        }

        private void laodCountries(UserViewModel model)
        {
            var countries = _countryService.GetAll().OrderBy(a => a.Title).AsQueryable();
            model.CountryList = countries.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private void addUserDefaultAddress(AddressViewModel model, Guid userId)
        {
            var obj = Mapper.Map<UserAddress>(model);
            obj.AddressType = AddressType.DefaultAddress;
            obj.IsDefault = true;
            obj.CreatedDate = DateTime.Now;
            obj.UserId = userId;
            _userAddressService.Add(obj);
        }

        private void loadUserDefaultAddress(UserViewModel model)
        {
            var address = _userAddressService.GetAll().Where(a => a.UserId == model.Id && a.IsDefault == true && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (address != null)
                model.UserAddress = Mapper.Map<AddressViewModel>(address);
        }

        private void updateUserDefaultAddress(AddressViewModel model, Guid userId)
        {
            var obj = _userAddressService.GetAll().Where(a => a.UserId == userId && a.IsDefault == true && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
            if (obj != null)
            {
                Mapper.Map(model, obj);
                obj.UserId = userId;
                obj.IsDefault = true;
                obj.AddressType = AddressType.DefaultAddress;
            }
            else
                addUserDefaultAddress(model, userId);
        }

        private void checkSuspendedUser(bool newSuspendStatus, bool currentSuspendStatus, Guid receiverId)
        {
            if (newSuspendStatus == true && newSuspendStatus != currentSuspendStatus)
            {
                var userBlockHistory = new UserBlockHistory
                {
                    Id = Guid.NewGuid(),
                    UserId = receiverId,
                    BockReason = "Blocked by admin",
                    CreatedDate = DateTime.Now,
                };

                _userBlockHistoryService.Add(userBlockHistory);

                _userHub.SignOutUser(receiverId.ToString());
            }
        }

        private void setAccountEmail(bool newSuspendStatus, bool currentSuspendStatus, string name, string email)
        {
            if (newSuspendStatus != currentSuspendStatus && newSuspendStatus == true)
            {
                var callBackUrl = Url.Action("Index", "Contacts", values: new { Area = "" }, protocol: Request.Scheme);

                var model = new AccountEmailViewModel
                {
                    Email = email,
                    Name = name,
                    PageLink = callBackUrl
                };

                sendAccountEmail(model, "AccountSuspendedEmail", "Your account has been suspended");
            }
            else if (newSuspendStatus != currentSuspendStatus && newSuspendStatus == false)
            {
                var model = new AccountEmailViewModel
                {
                    Email = email,
                    Name = name,
                };

                sendAccountEmail(model, "AccountUnlockedEmail", "Your account has been unlocked");
            }
        }

        private void sendAccountEmail(AccountEmailViewModel model, string viewName, string emailTitle)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync(viewName, model);
            _emailSender.SendEmailAsync(model.Email, emailTitle, viewHtml.Result, null);
        }

        private void updateSiteMap()
        {
            _entityHelper.UpdatePanelSearch();
        }
        #endregion

        #region Filter
        public IActionResult Filter()
        {
            var model = new UserFilterViewModel();
            loadUserRoles(model);
            loadUserType(model);
            return View(model);
        }

        [HttpPost]
        public IActionResult Filter(UserFilterViewModel model)
        {
            var result = JsonConvert.SerializeObject(model);
            return Json(new { success = true, result });
        }

        private void loadUserRoles(UserFilterViewModel model)
        {
            var roles = _rolesService.GetAll();
            model.RoleList = roles.Select(a => new { a.Id, a.Title }).ConvertForDropdown();
        }

        private static void loadUserType(UserFilterViewModel model)
        {
            model.UserTypeList = ListHelper.GetEnumItems<UserType>(withSelecteItems: true);
        }
        #endregion

        #region Block History
        public IActionResult ShowBlockHistory(Guid id)
        {
            return View(model: id);
        }

        public IActionResult BlockHistory(Guid userId)
        {
            return View(model: userId);
        }

        public async Task<IActionResult> BlockHistoryList(Guid userId, int pageNumber = 1, string filterParameters = null)
        {
            var usersBlockHistoryList = _userBlockHistoryService.GetAll().Include(a => a.User).Where(a => a.UserId == userId).AsQueryable();

            if (!string.IsNullOrEmpty(filterParameters))
            {
                usersBlockHistoryList = userBlockHistoryTextFilter(filterParameters, usersBlockHistoryList);
            }

            var pagesCount = await getPagesCount(usersBlockHistoryList);

            usersBlockHistoryList = usersBlockHistoryList.Skip(ElementsCountPerPage * (pageNumber - 1)).Take(ElementsCountPerPage).OrderByDescending(c => c.CreatedDate);
            var result = Mapper.Map<List<BlockHistoryViewModelList>>(usersBlockHistoryList);

            result = result.Select(c => { c.BlockDate = c.CreatedDate.ToLocalTime().ToString(); return c; }).ToList();

            var awroGridNuilder = new Agrin2GridBuilder<BlockHistoryViewModelList>(result, ElementsCountPerPage, pageNumber);
            var dataSource = await awroGridNuilder.ConvertDataAsync(HttpContext);
            return Json(new { dataSource, pagesCount });
        }

        private IQueryable<UserBlockHistory> userBlockHistoryTextFilter(string textSearch, IQueryable<UserBlockHistory> result)
        {
            result = result.Where(c => c.BockReason.ToLower().Contains(textSearch.ToLower())
                                     || c.User.UserName.ToLower().Contains(textSearch.ToLower())
                                     || c.User.Email.ToLower().Contains(textSearch.ToLower()));
            return result;
        }

        private async Task<int> getPagesCount(IQueryable<UserBlockHistory> usersList)
        {
            var tagsCount = await usersList.CountAsync();
            var pagesCount = tagsCount / ElementsCountPerPage + (tagsCount % ElementsCountPerPage > 0 ? 1 : 0);
            return pagesCount;
        }
        #endregion
    }
}