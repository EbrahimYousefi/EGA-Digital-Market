using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Data;
using AutoMapper;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.Resource.Resource;
using DGS.Resource.Resource.Customer.Sale.Payment;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Customer.ViewModels.Setting;
using DGS.UI.Helper.APIHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Payment;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Commudity;
using DGS.UI.ViewModels.Sale;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;
using DGS.UI.Helper.SecurityHelper;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.Resource.Resource.EndUser.PaymentPage;
using DGS.Core.Services.Balance;
using System.IO;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.Helper.HttpHelper;
using DGS.Core.Services.Chat;
using DGS.Core.DomainModels.Chat;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using Agrin2.Helper.UIHelper.Form;
using DGS.Core.DomainModels.Balance;
using DGS.UI.Helper.SignalR.Signals.User;
using DGS.UI.Helper.SiteMap;
using System.Xml.Linq;
using DGS.UI.Attributes;
using DGS.UI.ViewModels.Setting;
using DGS.UI.Areas.Admin.ViewModels.Commudity;
using RestSharp;
using System.Text.RegularExpressions;

namespace DGS.UI.Controllers.Sale
{
    [SiteSetting]
    [SetLanguage]
    public class PaymentController : BaseController
    {
        private IUserService _userService;
        private IUserAddressService _userAddressService;
        private IUserBlockHistoryService _userBlockHistoryService;
        private IOrderService _orderService;
        private IOrderItemService _orderItemService;
        private IPaymentService _paymentService;
        private IPaymentMethodService _paymentMethodService;
        private IProductPaymentMethodService _productPaymentMethodService;
        private IProductService _productService;
        private IProductUserService _productUserService;
        private IProductUserPriceHistoryService _ProductUserPriceHistoryService;
        private IProductKeyService _productKeyService;
        private ICouponService _couponService;
        private ICouponItemService _couponItemService;
        private ICouponOrderItemService _couponOrderItemService;
        private IProfitRangeService _profitRangeService;
        private IProfitRangeHistoryService _profitRangeHistoryService;
        private IPriceDiscountService _priceDiscountService;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        private IPaymentsService _paymentsService;
        private IWalletUserAccountService _walletUserAccountService;
        private IWalletCodesService _walletCodesService;
        private IWalletAssignService _walletAssignService;
        private IWalletCountryService _walletCountryService;
        private IConversationService _conversationService;
        private IEntityHelper _entityHelper;
        private IDocumentHelper _documentHelper;
        private IClientIP _clientIP;
        private IUserHub _userHub;
        private ISiteMapHelper _siteMapHelper;
        private IPaymentTokenService _paymentTokenService;
        private IUnitOfWork _uow;
        public PaymentController(
            IUserService userService,
            IUserAddressService userAddressService,
            IUserBlockHistoryService userBlockHistoryService,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment,
            IPaymentsService paymentsService,
            IPaymentMethodService paymentMethodService,
            IProductPaymentMethodService productPaymentMethodService,
            IProductUserService productUserService,
            IProductUserPriceHistoryService ProductUserPriceHistoryService,
            IProductKeyService productKeyService,
            ICouponItemService couponItemService,
            ICouponService couponService,
            IDocumentService documentService,
            IProductService productService,
            IProfitRangeService profitRangeService,
            IProfitRangeHistoryService profitRangeHistoryService,
            IPriceDiscountService priceDiscountService,
            IProductTagService productTagService,
            IOrderService orderService,
            IOrderItemService orderItemService,
            ICouponOrderItemService couponOrderItemService,
            IPaymentService paymentService,
            IWalletUserAccountService walletUserAccountService,
            IWalletCodesService walletCodesService,
            IWalletAssignService walletAssignService,
            IWalletCountryService walletCountryService,
            IConversationService conversationService,
            IEntityHelper entityHelper,
            IViewRenderServices viewRenderServices,
            IEmailSender emailSender,
            IDocumentHelper documentHelper,
            IClientIP clientIP,
            IUserHub userHub,
            ISiteMapHelper siteMapHelper,
            IPaymentTokenService paymentTokenService,
            IHttpContextAccessor httpContextAccessor,
            IUnitOfWork uow) : base(userService, productUserService, productService, documentService, priceDiscountService, httpContextAccessor, productTagService, entityHelper)
        {
            _userService = userService;
            _userAddressService = userAddressService;
            _userBlockHistoryService = userBlockHistoryService;
            _settings = settings; ;
            _environment = environment;
            _paymentsService = paymentsService;
            _paymentMethodService = paymentMethodService;
            _productPaymentMethodService = productPaymentMethodService;
            _productService = productService;
            _ProductUserPriceHistoryService = ProductUserPriceHistoryService;
            _orderService = orderService;
            _orderItemService = orderItemService;
            _paymentService = paymentService;
            _walletUserAccountService = walletUserAccountService;
            _walletCodesService = walletCodesService;
            _walletAssignService = walletAssignService;
            _walletCountryService = walletCountryService;
            _productUserService = productUserService;
            _productKeyService = productKeyService;
            _couponItemService = couponItemService;
            _profitRangeService = profitRangeService;
            _profitRangeHistoryService = profitRangeHistoryService;
            _priceDiscountService = priceDiscountService;
            _couponService = couponService;
            _couponOrderItemService = couponOrderItemService;
            _viewRenderServices = viewRenderServices;
            _conversationService = conversationService;
            _emailSender = emailSender;
            _entityHelper = entityHelper;
            _documentHelper = documentHelper;
            _clientIP = clientIP;
            _userHub = userHub;
            _siteMapHelper = siteMapHelper;
            _paymentTokenService = paymentTokenService;
            _uow = uow;
        }

        #region Index
        public IActionResult PaymentMethod()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var cartValues = new CartViewModel();
                GetCartCookies(cartValues);
                checkUserLogged(cartValues);
                checkCartCouponCookie(cartValues);

                bool validUser = checkUser(user, cartValues.IsPhysical);
                if (validUser)
                {
                    if (cartValues.AllCartCount > 0)
                    {
                        var model = new PaymentInformationViewModel();
                        model.PaymentProductCount = cartValues.AllCartCount;
                        model.PaymentTotalPrice = cartValues.TotalPrice;
                        model.CheckUsedCouponItems = cartValues.CheckUsedCouponItems;
                        model.Currency = cartValues.CartCurrency;
                        model.UserEmail = user.Email;
                        model.Created = DateTime.UtcNow;
                        model.Expiry = DateTime.UtcNow.AddMinutes(30);
                        model.PaymentProductList = Mapper.Map<List<PaymentProductListViewModel>>(cartValues.ProductCartList);

                        model.PaymentProductList = model.PaymentProductList.Select(c => { c.CouponCode = null; return c; }).ToList();

                        model.PaymentProductList = model.PaymentProductList.Select(c => { c.TotalPrice = _entityHelper.ConvertFloatValueToTwoDigit(c.FinalPrice * c.CartCount); return c; }).ToList();

                        getAllPaymentMethod(model);
                        getWalletUsreAccount(model, user.Id, model.Currency);

                        if (model.PaymentProductList.Count() == 1)
                        {
                            var productUser = model.PaymentProductList.FirstOrDefault();
                            if (productUser != null && productUser.ProductUserType == ProductUserType.VariablePriceProduct && productUser.HasParameters)
                                generateVariablePriceProductParameters(model);
                        }

                        var cryptoCredentials = _settings.Value.CryptoCredentials;

                        model.TeronFee = cryptoCredentials.TeronFee;
                        model.EthereumFee = cryptoCredentials.EthereumFee;

                        if (model.Currency != Currency.USD)
                        {
                            var currencyExchange = _entityHelper.CurrencyExchange(Currency.USD, model.Currency);
                            if (currencyExchange != null)
                            {
                                model.TeronFee = _entityHelper.ConvertFloatValueToTwoDigit(model.TeronFee * currencyExchange.Rate);
                                model.EthereumFee = _entityHelper.ConvertFloatValueToTwoDigit(model.EthereumFee * currencyExchange.Rate);
                            }
                        }

                        return View(model);
                    }
                    else
                        return RedirectToAction("Index", "Cart");
                }
                else
                    return RedirectToAction("Index", "Cart");
            }
            else
                return RedirectToAction("Index", "Cart");
        }

        private void checkUserLogged(CartViewModel model)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                model.CheckUser = Mapper.Map<CheckUserViewModel>(user);
                model.CheckUser.IsLogin = true;
            }
            else
                model.CheckUser.IsLogin = false;
        }
        #endregion

        #region Zain Cash Payment
        [HttpPost]
        public async Task<IActionResult> ZainCashPayment(List<ProductUserInLineGridViewModel> models, float amount, Currency currency, List<ProductUserParametersViewModel> productUserParameters)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var paymentValid = checkPaymentValidation(models);

                if (paymentValid)
                {
                    string currencyCookieValue = Request.Cookies[Encrypt("currency")];
                    if (!string.IsNullOrEmpty(currencyCookieValue))
                    {
                        currencyCookieValue = Decrypt(currencyCookieValue, false);
                        var newCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                        if (newCurrency == currency)
                        {
                            float newAmount = calculateFinalPaymentPrice(models, newCurrency);
                            float additionalPrice = productUserParametersValue(models, productUserParameters, newCurrency);

                            newAmount = newAmount + additionalPrice;
                            newAmount = _entityHelper.ConvertFloatValueToTwoDigit(newAmount);

                            if (newAmount <= 0 || amount <= 0)
                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                            else
                            {
                                if (amount < newAmount)
                                {
                                    user.IsSuspended = true;
                                    signOut(user.EnglishName, user.Email);
                                    _uow.Save();
                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                }
                                else
                                {
                                    var fee = getPaymentMethodFee(PaymentType.ZainCash);

                                    if (fee < 0)
                                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });

                                    else
                                    {
                                        bool productUserParametersValidate = true;

                                        if (productUserParameters.Count() > 0)
                                            productUserParametersValidate = checkProductUserParametersValidate(productUserParameters, productUserParametersValidate);

                                        if (productUserParametersValidate)
                                        {
                                            newAmount = newAmount + ((newAmount * fee) / 100);

                                            int orderNo = await setOrderNo();

                                            string apiAddress = _settings.Value.TransactionAddress.APIAddress;
                                            var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";

                                            var apiUrl = APIHelper.GetZainCashInputAddress(baseUri, orderNo, newAmount, newCurrency);

                                            var url = await _paymentsService.ZainCashGetAsync<string>(apiUrl);

                                            if (!string.IsNullOrEmpty(url))
                                            {
                                                var serializeProductUserParameters = JsonConvert.SerializeObject(productUserParameters);
                                                var needToVerification = checkPaymentMethodNeedToVerification(PaymentType.ZainCash, newAmount, newCurrency);
                                                Order order = addOrder(user, orderNo, PaymentType.ZainCash, needToVerification);
                                                await addOrderItem(models, order.Id, additionalPrice, serializeProductUserParameters);
                                                addPayment(order.Id, newCurrency, newAmount, PaymentType.ZainCash);
                                                ExpirCookie(HttpContext, user.UserName + "_AllCoupon");
                                                _uow.Save();

                                                return Json(new { success = true, url = url });
                                            }
                                            else
                                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                        }
                                        else
                                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                    }
                                }
                            }
                        }
                        else
                        {
                            user.IsSuspended = true;
                            signOut(user.EnglishName, user.Email);
                            _uow.Save();

                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                        }
                    }
                    else
                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                }
                else
                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
            }
            else
                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
        }

        public async Task<IActionResult> ZainCashRedirect(string token)
        {
            var result = checkZaincashAfterRedirection(token);

            var zainCashPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.ZainCash,
                OrderNo = result.OrderNo,
                TransactionId = result.TransactionId,
                Status = result.Status,
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            if (result.Status == "success")
            {
                var zainCashCredentials = _settings.Value.ZainCashCredentials;

                string zainCashRedirectionUrl = zainCashCredentials.RedirectionUrl;

                Int32 iat = (Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
                Int32 exp = (Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds + 60 * 60 * 4;

                IDictionary<string, object> dataarray = new Dictionary<string, object>();
                dataarray.Add("id", result.TransactionId);
                dataarray.Add("msisdn", zainCashCredentials.Msisdn);
                dataarray.Add("iat", iat);
                dataarray.Add("exp", exp);

                string checkToken = Jose.JWT.Encode(dataarray, Encoding.ASCII.GetBytes(zainCashCredentials.Secret), Jose.JwsAlgorithm.HS256);

                var httpclient = new System.Net.WebClient();
                var data_to_post = new System.Collections.Specialized.NameValueCollection();
                data_to_post["token"] = checkToken;
                data_to_post["merchantId"] = zainCashCredentials.MerchantId;
                httpclient.Headers.Add("Content-type", "application/x-www-form-urlencoded\r\n");
                string response = Encoding.ASCII.GetString(httpclient.UploadValues("https://api.zaincash.iq/transaction/get", "POST", data_to_post));

                var jsona = JsonConvert.DeserializeObject<ZainCashVaildationViewModel>(response);

                if (jsona.status == "completed" && jsona.orderId != null && Convert.ToInt32(jsona.orderId) == result.OrderNo)
                {
                    var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == result.OrderNo).FirstOrDefault();
                    if (order != null)
                    {
                        var isConfirm = order.IsConfirm;

                        if (!order.IsConfirm)
                        {
                            order.IsConfirm = true;
                            var payment = updatePayment(order, PaymentStatus.Paid);
                            zainCashPurchase.PaymentStatus = PaymentStatus.Paid;
                            zainCashPurchase.Message = PaymentResource.PaymentSuccessful;
                            zainCashPurchase.PaymentAmount = payment.Total;
                            zainCashPurchase.PaymentCurrency = payment.Currency;
                            await paymentSuccessUpdateOrderItem(order, payment, zainCashPurchase, isConfirm);

                            var user = _userService.GetById(order.UserId);
                            ExpirCookie(HttpContext, user.UserName);
                            ExpirCookie(HttpContext, "privateProductCookie");

                            if (isConfirm == false)
                                _uow.Save();
                        }
                        else
                        {
                            zainCashPurchase.PaymentStatus = PaymentStatus.Failed;
                            zainCashPurchase.Message = PaymentResource.PaymentExpired;
                        }
                    }
                    else
                    {
                        zainCashPurchase.PaymentStatus = PaymentStatus.Failed;
                        zainCashPurchase.Message = PaymentResource.PaymentNotSuccessful;
                    }
                }
                else
                {
                    var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == result.OrderNo).FirstOrDefault();
                    if (order != null)
                    {
                        if (!order.IsConfirm)
                        {
                            order.IsConfirm = true;

                            var payment = updatePayment(order, PaymentStatus.Failed);
                            paymentFailedUpdateOrderItem(order);
                            _uow.Save();
                        }

                        zainCashPurchase.PaymentStatus = PaymentStatus.Failed;
                        zainCashPurchase.Message = result.Message;
                    }
                    else
                    {
                        zainCashPurchase.PaymentStatus = PaymentStatus.Failed;
                        zainCashPurchase.Message = PaymentResource.PaymentNotSuccessful;
                    }
                }
            }
            else
            {
                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == result.OrderNo).FirstOrDefault();
                if (order != null)
                {
                    if (!order.IsConfirm)
                    {
                        order.IsConfirm = true;

                        var payment = updatePayment(order, PaymentStatus.Failed);
                        paymentFailedUpdateOrderItem(order);
                        _uow.Save();
                    }

                    zainCashPurchase.PaymentStatus = PaymentStatus.Failed;
                    zainCashPurchase.Message = result.Message;
                }
                else
                {
                    zainCashPurchase.PaymentStatus = PaymentStatus.Failed;
                    zainCashPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }

            return View(zainCashPurchase);
        }

        private ZainCashPaymentResultViewModel checkZaincashAfterRedirection(string token)
        {
            string zainCashApiSecret = _settings.Value.ZainCashCredentials.Secret;

            try
            {
                var jsona_res = JsonConvert.DeserializeObject<dynamic>(Jose.JWT.Decode(token, System.Text.Encoding.ASCII.GetBytes(zainCashApiSecret)));
                var model = new ZainCashPaymentResultViewModel
                {
                    OrderNo = (int)jsona_res.orderid,
                    Status = (string)jsona_res.status,
                    TransactionId = (string)jsona_res.id
                };

                if (jsona_res.status == "failed")
                    model.Message = PaymentResource.PaymentNotSuccessful;

                return model;
            }
            catch (Exception)
            {

                var model = new ZainCashPaymentResultViewModel
                {
                    OrderNo = 0,
                    Status = "failed",
                    TransactionId = string.Empty
                };

                return model;
            }
        }
        #endregion

        #region WebMoney Payment
        [HttpPost]
        public async Task<IActionResult> WebMoneyPayment(List<ProductUserInLineGridViewModel> models, float amount, Currency currency, List<ProductUserParametersViewModel> productUserParameters)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var paymentValid = checkPaymentValidation(models);

                if (paymentValid)
                {
                    string currencyCookieValue = Request.Cookies[Encrypt("currency")];
                    if (!string.IsNullOrEmpty(currencyCookieValue))
                    {
                        currencyCookieValue = Decrypt(currencyCookieValue, false);
                        var newCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                        if (newCurrency == currency)
                        {
                            float newAmount = calculateFinalPaymentPrice(models, newCurrency);
                            float additionalPrice = productUserParametersValue(models, productUserParameters, newCurrency);

                            newAmount = newAmount + additionalPrice;
                            newAmount = _entityHelper.ConvertFloatValueToTwoDigit(newAmount);

                            if (newAmount <= 0 || amount <= 0)
                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                            else
                            {
                                if (amount < newAmount)
                                {
                                    user.IsSuspended = true;
                                    signOut(user.EnglishName, user.Email);
                                    _uow.Save();

                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                }
                                else
                                {
                                    var fee = getPaymentMethodFee(PaymentType.WebMoney);

                                    if (fee < 0)
                                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });

                                    else
                                    {
                                        bool productUserParametersValidate = true;

                                        if (productUserParameters.Count() > 0)
                                            productUserParametersValidate = checkProductUserParametersValidate(productUserParameters, productUserParametersValidate);

                                        if (productUserParametersValidate)
                                        {
                                            newAmount = newAmount + ((newAmount * fee) / 100);

                                            int orderNo = await setOrderNo();

                                            string apiAddress = _settings.Value.TransactionAddress.APIAddress;
                                            var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";

                                            var apiUrl = APIHelper.GetWebMoneyInputAddress(baseUri, orderNo, newAmount, newCurrency);

                                            var url = await _paymentsService.WebMoneyGetAsync<string>(apiUrl);

                                            if (!string.IsNullOrEmpty(url))
                                            {
                                                var needToVerification = checkPaymentMethodNeedToVerification(PaymentType.WebMoney, newAmount, newCurrency);
                                                var serializeProductUserParameters = JsonConvert.SerializeObject(productUserParameters);

                                                Order order = addOrder(user, orderNo, PaymentType.WebMoney, needToVerification);
                                                await addOrderItem(models, order.Id, additionalPrice, serializeProductUserParameters);
                                                addPayment(order.Id, newCurrency, newAmount, PaymentType.WebMoney);
                                                ExpirCookie(HttpContext, user.UserName + "_AllCoupon");
                                                _uow.Save();

                                                return Json(new { success = true, url = url });
                                            }
                                            else
                                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                        }
                                        else
                                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                    }
                                }
                            }
                        }
                        else
                        {
                            user.IsSuspended = true;
                            signOut(user.EnglishName, user.Email);
                            _uow.Save();

                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                        }
                    }
                    else
                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                }
                else
                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
            }
            else
                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
        }

        [HttpPost]
        public async Task<IActionResult> WebMoneySuccess(WebMoneyPaymentResultViewModel model)
        {
            var webMoneyPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.WebMoney,
                OrderNo = model.LMI_PAYMENT_NO,
                TransactionId = model.LMI_SYS_TRANS_NO,
                Status = "Success",
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var webMoneyCredentials = _settings.Value.WebMonyCredentials;
            var client = new RestClient("https://merchant.webmoney.ru/conf/xml/XMLTransGet.asp");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/plain");
            request.AddParameter("text/plain", "" +
                "<merchant.request>\r\n" +
                     $"<wmid>{webMoneyCredentials.LIM_WMID}</wmid>\r\n" +
                     $"<lmi_payee_purse>{webMoneyCredentials.LMI_PAYEE_PURSE}</lmi_payee_purse>\r\n" +
                     $"<lmi_payment_no>{webMoneyPurchase.OrderNo}</lmi_payment_no>\r\n " +
                     $"<lmi_payment_no_type>0</lmi_payment_no_type>\r\n " +
                     $"<secret_key>{webMoneyCredentials.LIM_SECRET_KEY}</secret_key>\r\n" +
                "</merchant.request>", ParameterType.RequestBody);

            IRestResponse response = client.Execute(request);

            XElement xmlroot = XElement.Parse(response.Content);

            string result = JsonConvert.SerializeObject(xmlroot);

            result = result.Replace("merchant.response", "merchantresponse");

            var jsona = JsonConvert.DeserializeObject<WebMoneyInitializeViewModel>(result);

            if (response.StatusCode == System.Net.HttpStatusCode.OK && (int)jsona.merchantresponse.retval == 0)
            {
                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == webMoneyPurchase.OrderNo).FirstOrDefault();
                if (order != null)
                {
                    var isConfirm = order.IsConfirm;

                    if (!order.IsConfirm)
                    {
                        order.IsConfirm = true;
                        var payment = updatePayment(order, PaymentStatus.Paid);
                        webMoneyPurchase.PaymentStatus = PaymentStatus.Paid;
                        webMoneyPurchase.Message = PaymentResource.PaymentSuccessful;
                        webMoneyPurchase.PaymentAmount = payment.Total;
                        webMoneyPurchase.PaymentCurrency = payment.Currency;
                        await paymentSuccessUpdateOrderItem(order, payment, webMoneyPurchase, isConfirm);

                        var user = _userService.GetById(order.UserId);
                        ExpirCookie(HttpContext, user.UserName);
                        ExpirCookie(HttpContext, "privateProductCookie");

                        if (isConfirm == false)
                            _uow.Save();
                    }
                    else
                    {
                        webMoneyPurchase.PaymentStatus = PaymentStatus.Failed;
                        webMoneyPurchase.Message = PaymentResource.PaymentExpired;
                    }
                }
                else
                {
                    webMoneyPurchase.PaymentStatus = PaymentStatus.Failed;
                    webMoneyPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }
            else
            {
                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == webMoneyPurchase.OrderNo).FirstOrDefault();
                if (order != null)
                {
                    if (!order.IsConfirm)
                    {
                        order.IsConfirm = true;

                        var payment = updatePayment(order, PaymentStatus.Failed);
                        paymentFailedUpdateOrderItem(order);
                        _uow.Save();
                    }

                    webMoneyPurchase.PaymentStatus = PaymentStatus.Failed;
                    webMoneyPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
                else
                {
                    webMoneyPurchase.PaymentStatus = PaymentStatus.Failed;
                    webMoneyPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }

            return View(webMoneyPurchase);
        }

        [HttpPost]
        public IActionResult WebMoneyFail(WebMoneyPaymentResultViewModel model)
        {
            var webMoneyPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.WebMoney,
                OrderNo = model.LMI_PAYMENT_NO,
                TransactionId = model.LMI_SYS_TRANS_NO,
                Status = "Faild",
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == webMoneyPurchase.OrderNo).FirstOrDefault();
            if (order != null)
            {
                if (!order.IsConfirm)
                {
                    order.IsConfirm = true;

                    var payment = updatePayment(order, PaymentStatus.Failed);
                    paymentFailedUpdateOrderItem(order);
                    _uow.Save();
                }

                webMoneyPurchase.PaymentStatus = PaymentStatus.Failed;
                webMoneyPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }
            else
            {
                webMoneyPurchase.PaymentStatus = PaymentStatus.Failed;
                webMoneyPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }

            return View(webMoneyPurchase);
        }
        #endregion

        #region FastPay Payment
        [HttpPost]
        public async Task<IActionResult> FastPayPayment(List<ProductUserInLineGridViewModel> models, float amount, Currency currency, List<ProductUserParametersViewModel> productUserParameters)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var paymentValid = checkPaymentValidation(models);

                if (paymentValid)
                {
                    string currencyCookieValue = Request.Cookies[Encrypt("currency")];
                    if (!string.IsNullOrEmpty(currencyCookieValue))
                    {
                        currencyCookieValue = Decrypt(currencyCookieValue, false);
                        var newCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                        if (newCurrency == currency)
                        {
                            float newAmount = calculateFinalPaymentPrice(models, newCurrency);
                            float additionalPrice = productUserParametersValue(models, productUserParameters, newCurrency);

                            newAmount = newAmount + additionalPrice;
                            newAmount = _entityHelper.ConvertFloatValueToTwoDigit(newAmount);

                            if (newAmount <= 0 || amount <= 0)
                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                            else
                            {
                                if (amount < newAmount)
                                {
                                    user.IsSuspended = true;
                                    signOut(user.EnglishName, user.Email);
                                    _uow.Save();

                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                }
                                else
                                {
                                    var fee = getPaymentMethodFee(PaymentType.FastPay);

                                    if (fee < 0)
                                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });

                                    else
                                    {
                                        bool productUserParametersValidate = true;

                                        if (productUserParameters.Count() > 0)
                                            productUserParametersValidate = checkProductUserParametersValidate(productUserParameters, productUserParametersValidate);

                                        if (productUserParametersValidate)
                                        {
                                            newAmount = newAmount + ((newAmount * fee) / 100);

                                            int orderNo = await setOrderNo();

                                            if (orderNo.ToString().Length < 8)
                                            {
                                                var newOrderNo = "1" + orderNo.ToString();

                                                orderNo = Convert.ToInt32(newOrderNo);
                                            }

                                            var fastPayCart = setFastPayCart(models, newCurrency);

                                            string apiAddress = _settings.Value.TransactionAddress.APIAddress;
                                            var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";

                                            var apiUrl = APIHelper.GetFastPayInputAddress(baseUri, orderNo, newAmount, fastPayCart, newCurrency);

                                            var url = await _paymentsService.FastPayGetAsync<string>(apiUrl);

                                            if (!string.IsNullOrEmpty(url))
                                            {
                                                try
                                                {
                                                    var needToVerification = checkPaymentMethodNeedToVerification(PaymentType.FastPay, newAmount, newCurrency);
                                                    var serializeProductUserParameters = JsonConvert.SerializeObject(productUserParameters);

                                                    Order order = addOrder(user, orderNo, PaymentType.FastPay, needToVerification);
                                                    await addOrderItem(models, order.Id, additionalPrice, serializeProductUserParameters);
                                                    addPayment(order.Id, newCurrency, newAmount, PaymentType.FastPay);
                                                    ExpirCookie(HttpContext, user.UserName + "_AllCoupon");
                                                    _uow.Save();

                                                    return Json(new { success = true, url = url });
                                                }
                                                catch
                                                {
                                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                                }
                                            }
                                            else
                                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                        }
                                        else
                                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                    }
                                }
                            }
                        }
                        else
                        {
                            user.IsSuspended = true;
                            signOut(user.EnglishName, user.Email);
                            _uow.Save();

                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                        }
                    }
                    else
                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                }
                else
                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
            }
            else
                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
        }

        public async Task<IActionResult> FastPaySuccess(string transaction_id, string order_id)
        {
            var fastPayPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.FastPay,
                OrderNo = Convert.ToInt32(order_id),
                TransactionId = transaction_id,
                Status = "Success",
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var currentOrder = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == fastPayPurchase.OrderNo).FirstOrDefault();

            if (currentOrder != null)
            {
                var fastPayCredentials = _settings.Value.FastPayCredentials;

                var client = new RestClient($"{fastPayCredentials.CredentialsServerValidate}?store_id={fastPayCredentials.StoreID}&store_password={fastPayCredentials.StorePassword}&order_id={order_id}");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/json");
                request.AddHeader("Accept", "application/json");
                request.AlwaysMultipartFormData = true;

                try
                {
                    IRestResponse response = client.Execute(request);

                    if (!string.IsNullOrEmpty(response.Content))
                    {
                        var jsona = JsonConvert.DeserializeObject<FastPayPaymentValidatingViewModel>(response.Content);

                        if (jsona.code == "200" && jsona.data.status == "Success")
                        {
                            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == fastPayPurchase.OrderNo).FirstOrDefault();
                            if (order != null)
                            {
                                var isConfirm = order.IsConfirm;

                                order.IsConfirm = true;
                                var payment = updatePayment(order, PaymentStatus.Paid);
                                fastPayPurchase.PaymentStatus = PaymentStatus.Paid;
                                fastPayPurchase.Message = PaymentResource.PaymentSuccessful;
                                fastPayPurchase.PaymentAmount = payment.Total;
                                fastPayPurchase.PaymentCurrency = payment.Currency;
                                await paymentSuccessUpdateOrderItem(order, payment, fastPayPurchase, isConfirm);

                                var user = _userService.GetById(order.UserId);
                                ExpirCookie(HttpContext, user.UserName);
                                ExpirCookie(HttpContext, "privateProductCookie");

                                if (isConfirm == false)
                                    _uow.Save();
                            }
                            else
                            {
                                fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                                fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
                            }
                        }
                        else
                        {
                            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == fastPayPurchase.OrderNo).FirstOrDefault();
                            if (order != null && !order.IsConfirm)
                            {
                                order.IsConfirm = true;

                                var payment = updatePayment(order, PaymentStatus.Failed);
                                fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                                fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
                                paymentFailedUpdateOrderItem(order);
                                _uow.Save();
                            }
                            else
                            {
                                fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                                fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
                            }
                        }
                    }
                    else
                    {
                        fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                        fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
                    }
                }
                catch
                {
                    fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                    fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }
            else
            {
                fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }

            return View(fastPayPurchase);
        }

        public IActionResult FastPayFail(string order_id)
        {
            var fastPayPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.FastPay,
                OrderNo = Convert.ToInt32(order_id),
                TransactionId = null,
                Status = "Failed",
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == fastPayPurchase.OrderNo).FirstOrDefault();
            if (order != null)
            {
                if (!order.IsConfirm)
                {
                    order.IsConfirm = true;

                    var payment = updatePayment(order, PaymentStatus.Failed);
                    paymentFailedUpdateOrderItem(order);
                    _uow.Save();
                }

                fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }
            else
            {
                fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }

            return View(fastPayPurchase);
        }

        public IActionResult FastPayCancel(string order_id)
        {
            var fastPayPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.FastPay,
                OrderNo = Convert.ToInt32(order_id),
                TransactionId = null,
                Status = "Failed",
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == fastPayPurchase.OrderNo).FirstOrDefault();
            if (order != null)
            {
                if (!order.IsConfirm)
                {
                    order.IsConfirm = true;

                    var payment = updatePayment(order, PaymentStatus.Failed);
                    paymentFailedUpdateOrderItem(order);
                    _uow.Save();
                }

                fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }
            else
            {
                fastPayPurchase.PaymentStatus = PaymentStatus.Failed;
                fastPayPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }

            return View(fastPayPurchase);
        }
        #endregion

        #region Yana Payment
        public async Task<IActionResult> YanaPayment(List<ProductUserInLineGridViewModel> models, float amount, Currency currency, List<ProductUserParametersViewModel> productUserParameters)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var paymentValid = checkPaymentValidation(models);

                if (paymentValid)
                {
                    string currencyCookieValue = Request.Cookies[Encrypt("currency")];
                    if (!string.IsNullOrEmpty(currencyCookieValue))
                    {
                        currencyCookieValue = Decrypt(currencyCookieValue, false);
                        var newCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                        if (newCurrency == currency)
                        {
                            float newAmount = calculateFinalPaymentPrice(models, newCurrency);
                            float additionalPrice = productUserParametersValue(models, productUserParameters, newCurrency);

                            newAmount = newAmount + additionalPrice;
                            newAmount = _entityHelper.ConvertFloatValueToTwoDigit(newAmount);

                            if (newAmount <= 0 || amount <= 0)
                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                            else
                            {

                                if (amount < newAmount)
                                {
                                    user.IsSuspended = true;
                                    signOut(user.EnglishName, user.Email);
                                    _uow.Save();

                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                }
                                else
                                {
                                    var fee = getPaymentMethodFee(PaymentType.Yana);

                                    if (fee < 0)
                                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });

                                    else
                                    {
                                        bool productUserParametersValidate = true;

                                        if (productUserParameters.Count() > 0)
                                            productUserParametersValidate = checkProductUserParametersValidate(productUserParameters, productUserParametersValidate);

                                        if (productUserParametersValidate)
                                        {
                                            newAmount = newAmount + ((newAmount * fee) / 100);
                                            int orderNo = await setOrderNo();
                                            string apiAddress = _settings.Value.TransactionAddress.APIAddress;
                                            var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";

                                            var apiUrl = APIHelper.GetYanaInputAddress(baseUri, orderNo, newAmount, newCurrency);

                                            var url = await _paymentsService.YanaGetAsync<string>(apiUrl);

                                            if (!string.IsNullOrEmpty(url))
                                            {
                                                var needToVerification = checkPaymentMethodNeedToVerification(PaymentType.Yana, newAmount, newCurrency);
                                                var serializeProductUserParameters = JsonConvert.SerializeObject(productUserParameters);

                                                Order order = addOrder(user, orderNo, PaymentType.Yana, needToVerification);
                                                await addOrderItem(models, order.Id, additionalPrice, serializeProductUserParameters);
                                                addPayment(order.Id, newCurrency, newAmount, PaymentType.Yana);
                                                ExpirCookie(HttpContext, user.UserName + "_AllCoupon");
                                                _uow.Save();

                                                return Json(new { success = true, url = url });
                                            }
                                            else
                                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                        }
                                        else
                                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                    }
                                }
                            }
                        }
                        else
                        {
                            user.IsSuspended = true;
                            signOut(user.EnglishName, user.Email);
                            _uow.Save();

                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                        }
                    }
                    else
                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                }
                else
                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
            }
            else
                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });

        }

        [HttpPost]
        public async Task<IActionResult> YanaRedirect(YanaPaymentResultViewModel model)
        {
            var yanaPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.Yana,
                OrderNo = Convert.ToInt32(model.TransactionID),
                TransactionId = model.RRN,
                Status = model.StatusMessage,
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            if ((model.StatusMessage == "Approved" || model.StatusMessage == "approved") && model.Status == "00")
            {
                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == yanaPurchase.OrderNo).FirstOrDefault();
                if (order != null)
                {
                    var isConfirm = order.IsConfirm;

                    if (!order.IsConfirm)
                    {
                        string apiAddress = _settings.Value.TransactionAddress.APIAddress;
                        var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";

                        var apiUrl = APIHelper.GetYanaInquiryPaymentAddress(baseUri, model.TransactionID);

                        var response = await _paymentsService.YanaGetAsync<string>(apiUrl);

                        var result = JsonConvert.DeserializeObject<YanaInquiryResponseViewModel>(response);

                        if (result.ResponseCode == "00" && result.Status == "00" && (result.StatusMessage == "Approved" || result.StatusMessage == "approved"))
                        {
                            order.IsConfirm = true;
                            var payment = updatePayment(order, PaymentStatus.Paid);
                            yanaPurchase.PaymentStatus = PaymentStatus.Paid;
                            yanaPurchase.Message = PaymentResource.PaymentSuccessful;
                            yanaPurchase.PaymentAmount = payment.Total;
                            yanaPurchase.PaymentCurrency = payment.Currency;
                            await paymentSuccessUpdateOrderItem(order, payment, yanaPurchase, isConfirm);

                            var user = _userService.GetById(order.UserId);
                            ExpirCookie(HttpContext, user.UserName);
                            ExpirCookie(HttpContext, "privateProductCookie");

                            _uow.Save();
                        }
                        else
                        {
                            order.IsConfirm = true;

                            var payment = updatePayment(order, PaymentStatus.Failed);
                            yanaPurchase.PaymentStatus = PaymentStatus.Failed;
                            yanaPurchase.Message = PaymentResource.PaymentNotSuccessful;
                            paymentFailedUpdateOrderItem(order);
                            _uow.Save();
                        }
                    }
                    else
                    {
                        yanaPurchase.PaymentStatus = PaymentStatus.Failed;
                        yanaPurchase.Message = PaymentResource.PaymentExpired;
                    }
                }
                else
                {
                    yanaPurchase.PaymentStatus = PaymentStatus.Failed;
                    yanaPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }
            else
            {
                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == yanaPurchase.OrderNo).FirstOrDefault();
                if (order != null)
                {
                    if (!order.IsConfirm)
                    {
                        order.IsConfirm = true;

                        var payment = updatePayment(order, PaymentStatus.Failed);
                        paymentFailedUpdateOrderItem(order);
                        _uow.Save();
                    }

                    yanaPurchase.PaymentStatus = PaymentStatus.Failed;
                    yanaPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
                else
                {
                    yanaPurchase.PaymentStatus = PaymentStatus.Failed;
                    yanaPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }

            return View(yanaPurchase);
        }
        #endregion

        #region Stripe Payment
        public async Task<IActionResult> StripePayment(List<ProductUserInLineGridViewModel> models, float amount, Currency currency, List<ProductUserParametersViewModel> productUserParameters)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var paymentValid = checkPaymentValidation(models);

                if (paymentValid)
                {
                    string currencyCookieValue = Request.Cookies[Encrypt("currency")];
                    if (!string.IsNullOrEmpty(currencyCookieValue))
                    {
                        currencyCookieValue = Decrypt(currencyCookieValue, false);
                        var newCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                        if (newCurrency == currency)
                        {
                            float newAmount = calculateFinalPaymentPrice(models, newCurrency);
                            float additionalPrice = productUserParametersValue(models, productUserParameters, newCurrency);

                            newAmount = newAmount + additionalPrice;
                            newAmount = _entityHelper.ConvertFloatValueToTwoDigit(newAmount);

                            if (newAmount <= 0 || amount <= 0)
                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                            else
                            {

                                if (amount < newAmount)
                                {
                                    user.IsSuspended = true;
                                    signOut(user.EnglishName, user.Email);
                                    _uow.Save();

                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                }
                                else
                                {
                                    var fee = getPaymentMethodFee(PaymentType.Stripe);

                                    if (fee < 0)
                                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });

                                    else
                                    {
                                        bool productUserParametersValidate = true;

                                        if (productUserParameters.Count() > 0)
                                            productUserParametersValidate = checkProductUserParametersValidate(productUserParameters, productUserParametersValidate);

                                        if (productUserParametersValidate)
                                        {
                                            newAmount = newAmount + ((newAmount * fee) / 100);
                                            int orderNo = await setOrderNo();
                                            string apiAddress = _settings.Value.TransactionAddress.APIAddress;
                                            var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";

                                            var apiUrl = APIHelper.GetStripeInputAddress(baseUri, orderNo, newAmount, newCurrency);

                                            var sessionId = await _paymentsService.StripeGetAsync<string>(apiUrl);

                                            if (!string.IsNullOrEmpty(sessionId))
                                            {
                                                var needToVerification = checkPaymentMethodNeedToVerification(PaymentType.Stripe, newAmount, newCurrency);
                                                var serializeProductUserParameters = JsonConvert.SerializeObject(productUserParameters);

                                                Order order = addOrder(user, orderNo, PaymentType.Stripe, needToVerification);
                                                await addOrderItem(models, order.Id, additionalPrice, serializeProductUserParameters);
                                                addPayment(order.Id, newCurrency, newAmount, PaymentType.Stripe);
                                                ExpirCookie(HttpContext, user.UserName + "_AllCoupon");
                                                _uow.Save();

                                                return Json(new { success = true, id = sessionId });
                                            }
                                            else
                                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                        }
                                        else
                                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                    }
                                }
                            }
                        }
                        else
                        {
                            user.IsSuspended = true;
                            signOut(user.EnglishName, user.Email);
                            _uow.Save();

                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                        }
                    }
                    else
                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                }
                else
                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
            }
            else
                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });

        }

        public async Task<IActionResult> StripeSuccess(string id)
        {
            var orderId = CryptographyHelper.Decrypt(id);

            var stripePurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.Stripe,
                OrderNo = Convert.ToInt32(orderId),
                TransactionId = null,
                Status = "Success",
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == stripePurchase.OrderNo).FirstOrDefault();
            if (order != null)
            {
                if (!order.IsConfirm)
                {
                    var isConfirm = order.IsConfirm;

                    order.IsConfirm = true;

                    var payment = updatePayment(order, PaymentStatus.Paid);
                    stripePurchase.PaymentStatus = PaymentStatus.Paid;
                    stripePurchase.Message = PaymentResource.PaymentSuccessful;
                    stripePurchase.PaymentAmount = payment.Total;
                    stripePurchase.PaymentCurrency = payment.Currency;
                    await paymentSuccessUpdateOrderItem(order, payment, stripePurchase, isConfirm);

                    var user = _userService.GetById(order.UserId);
                    ExpirCookie(HttpContext, user.UserName);
                    ExpirCookie(HttpContext, "privateProductCookie");

                    _uow.Save();
                }
                else
                {
                    stripePurchase.PaymentStatus = PaymentStatus.Failed;
                    stripePurchase.Message = PaymentResource.PaymentExpired;
                }
            }
            else
            {
                stripePurchase.PaymentStatus = PaymentStatus.Failed;
                stripePurchase.Message = PaymentResource.PaymentNotSuccessful;
            }

            return View(stripePurchase);
        }

        public IActionResult StripeCancel(string id)
        {
            var orderId = CryptographyHelper.Decrypt(id);

            var stripePurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.Stripe,
                OrderNo = Convert.ToInt32(orderId),
                TransactionId = null,
                Status = "Error",
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == stripePurchase.OrderNo).FirstOrDefault();
            if (order != null)
            {
                order.IsConfirm = true;

                var payment = updatePayment(order, PaymentStatus.Failed);
                stripePurchase.PaymentStatus = PaymentStatus.Failed;
                stripePurchase.Message = PaymentResource.PaymentNotSuccessful;
                paymentFailedUpdateOrderItem(order);
                _uow.Save();
            }
            else
            {
                stripePurchase.PaymentStatus = PaymentStatus.Failed;
                stripePurchase.Message = PaymentResource.PaymentNotSuccessful;
            }

            return View(stripePurchase);
        }
        #endregion

        #region Wallet Payment
        [HttpPost]
        public async Task<IActionResult> WalletPayment(List<ProductUserInLineGridViewModel> models, float amount, Currency currency, List<ProductUserParametersViewModel> productUserParameters)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var paymentValid = checkPaymentValidation(models);

                if (paymentValid)
                {
                    string currencyCookieValue = Request.Cookies[Encrypt("currency")];
                    if (!string.IsNullOrEmpty(currencyCookieValue))
                    {
                        currencyCookieValue = Decrypt(currencyCookieValue, false);
                        var newCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                        if (newCurrency == currency)
                        {
                            float newAmount = calculateFinalPaymentPrice(models, newCurrency);
                            float additionalPrice = productUserParametersValue(models, productUserParameters, newCurrency);

                            newAmount = newAmount + additionalPrice;
                            newAmount = _entityHelper.ConvertFloatValueToTwoDigit(newAmount);

                            if (newAmount <= 0 || amount <= 0)
                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                            else
                            {

                                if (amount < newAmount)
                                {
                                    user.IsSuspended = true;
                                    signOut(user.EnglishName, user.Email);
                                    _uow.Save();

                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                }
                                else
                                {
                                    bool productUserParametersValidate = true;

                                    if (productUserParameters.Count() > 0)
                                        productUserParametersValidate = checkProductUserParametersValidate(productUserParameters, productUserParametersValidate);

                                    if (productUserParametersValidate)
                                    {
                                        var walletUserAccount = await _walletUserAccountService.GetAll().Where(a => a.UserId == user.Id).FirstOrDefaultAsync();
                                        var walletCurrentAmount = walletUserAccount.CurrentAmount;

                                        if (newCurrency != Currency.USD)
                                        {
                                            var currencyExchange = _entityHelper.CurrencyExchange(Currency.USD, newCurrency);
                                            if (currencyExchange != null)
                                                walletCurrentAmount = walletCurrentAmount * currencyExchange.Rate;
                                        }

                                        if (walletUserAccount != null && walletCurrentAmount >= newAmount)
                                        {
                                            int orderNo = await setOrderNo();

                                            var needToVerification = checkPaymentMethodNeedToVerification(PaymentType.Wallet, newAmount, newCurrency);
                                            var serializeProductUserParameters = JsonConvert.SerializeObject(productUserParameters);

                                            Order order = addOrder(user, orderNo, PaymentType.Wallet, needToVerification);
                                            await addOrderItem(models, order.Id, additionalPrice, serializeProductUserParameters);
                                            addPayment(order.Id, newCurrency, newAmount, PaymentType.Wallet);
                                            ExpirCookie(HttpContext, user.UserName + "_AllCoupon");

                                            _uow.Save();

                                            var url = await updateWalletPayment(newCurrency, newAmount, orderNo, user.Id);

                                            return Json(new { success = true, url });
                                        }
                                        else
                                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                    }
                                    else
                                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                }
                            }
                        }
                        else
                        {
                            user.IsSuspended = true;
                            signOut(user.EnglishName, user.Email);
                            _uow.Save();

                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                        }
                    }
                    else
                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                }
                else
                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
            }
            else
                return Json(new
                {
                    success = false,
                    message = PaymentResource.PaymentNotSuccessful
                });
        }

        public async Task<IActionResult> WalletSuccess(string token)
        {
            var walletPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.Wallet,
                TransactionId = null,
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var paymentToken = _paymentTokenService.GetToken(token);
            if (paymentToken != null && paymentToken.IsUsed == false && paymentToken.CreatedDate.AddHours(1) >= DateTime.Now.ToLocalTime())
            {
                paymentToken.IsUsed = true;
                _uow.Save();

                var jwtSecret = _settings.Value.JWTSecret;

                var jsona_res = JsonConvert.DeserializeObject<dynamic>(Jose.JWT.Decode(token, Encoding.ASCII.GetBytes(jwtSecret.Secret)));

                walletPurchase.OrderNo = Convert.ToInt32(jsona_res.orderId);

                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == walletPurchase.OrderNo).FirstOrDefault();
                if (order != null && order.UserId == (Guid)jsona_res.userId && jsona_res.mode == "walletsuccess")
                {
                    var payment = _paymentService.GetAll().Where(a => a.OrderId == order.Id).FirstOrDefault();
                    walletPurchase.PaymentStatus = PaymentStatus.Paid;
                    walletPurchase.Message = PaymentResource.PaymentSuccessful;
                    walletPurchase.PaymentAmount = payment.Total;
                    walletPurchase.PaymentCurrency = payment.Currency;
                    await paymentSuccessUpdateOrderItem(order, payment, walletPurchase, false);

                    var user = _userService.GetById(order.UserId);
                    ExpirCookie(HttpContext, user.UserName);
                    ExpirCookie(HttpContext, "privateProductCookie");
                }
                else
                {
                    walletPurchase.Status = "Failed";
                    walletPurchase.PaymentStatus = PaymentStatus.Failed;
                    walletPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }
            else
            {
                walletPurchase.Status = "Failed";
                walletPurchase.PaymentStatus = PaymentStatus.Failed;
                walletPurchase.Message = PaymentResource.PaymentExpired;
            }

            return View(walletPurchase);
        }

        public IActionResult WalletFailed(string token)
        {
            var walletPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.Wallet,
                TransactionId = null,
                Status = "Failed",
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var paymentToken = _paymentTokenService.GetToken(token);
            if (paymentToken != null && paymentToken.IsUsed == false && paymentToken.CreatedDate.AddHours(1) >= DateTime.Now.ToLocalTime())
            {
                paymentToken.IsUsed = true;
                _uow.Save();

                var jwtSecret = _settings.Value.JWTSecret;

                var jsona_res = JsonConvert.DeserializeObject<dynamic>(Jose.JWT.Decode(token, Encoding.ASCII.GetBytes(jwtSecret.Secret)));

                walletPurchase.OrderNo = Convert.ToInt32(jsona_res.orderId);

                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == walletPurchase.OrderNo).FirstOrDefault();
                if (order != null && order.UserId == jsona_res.userId && jsona_res.mode == "walletfailed")
                {
                    if (!order.IsConfirm)
                    {
                        order.IsConfirm = true;

                        var payment = updatePayment(order, PaymentStatus.Failed);
                        paymentFailedUpdateOrderItem(order);
                        _uow.Save();
                    }

                    walletPurchase.PaymentStatus = PaymentStatus.Failed;
                    walletPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
                else
                {
                    walletPurchase.PaymentStatus = PaymentStatus.Failed;
                    walletPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }
            else
            {
                walletPurchase.PaymentStatus = PaymentStatus.Failed;
                walletPurchase.Message = PaymentResource.PaymentExpired;
            }

            return View(walletPurchase);
        }
        #endregion

        #region QI Payment
        [HttpPost]
        public async Task<IActionResult> QIPayment(List<ProductUserInLineGridViewModel> models, float amount, Currency currency, List<ProductUserParametersViewModel> productUserParameters)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var paymentValid = checkPaymentValidation(models);

                if (paymentValid)
                {
                    string currencyCookieValue = Request.Cookies[Encrypt("currency")];
                    if (!string.IsNullOrEmpty(currencyCookieValue))
                    {
                        currencyCookieValue = Decrypt(currencyCookieValue, false);
                        var newCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                        if (newCurrency == currency)
                        {
                            float newAmount = calculateFinalPaymentPrice(models, newCurrency);
                            float additionalPrice = productUserParametersValue(models, productUserParameters, newCurrency);

                            newAmount = newAmount + additionalPrice;
                            newAmount = _entityHelper.ConvertFloatValueToTwoDigit(newAmount);

                            if (newAmount <= 0 || amount <= 0)
                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                            else
                            {
                                if (amount < newAmount)
                                {
                                    user.IsSuspended = true;
                                    signOut(user.EnglishName, user.Email);
                                    _uow.Save();

                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                }
                                else
                                {
                                    var fee = getPaymentMethodFee(PaymentType.QI);

                                    if (fee < 0)
                                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });

                                    else
                                    {
                                        bool productUserParametersValidate = true;

                                        if (productUserParameters.Count() > 0)
                                            productUserParametersValidate = checkProductUserParametersValidate(productUserParameters, productUserParametersValidate);

                                        if (productUserParametersValidate)
                                        {
                                            newAmount = newAmount + ((newAmount * fee) / 100);
                                            int orderNo = await setOrderNo();

                                            string apiAddress = _settings.Value.TransactionAddress.APIAddress;
                                            var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";

                                            var apiUrl = APIHelper.GetQIInputAddress(baseUri, orderNo, newAmount, user.Id, newCurrency);

                                            var result = await _paymentsService.QIGetAsync<string>(apiUrl);

                                            if (!string.IsNullOrEmpty(result))
                                            {
                                                string[] splitResult = result.Split("?egadm_Qi_TransactionId=");

                                                var url = splitResult[0];
                                                var transactionId = splitResult[1];

                                                var needToVerification = checkPaymentMethodNeedToVerification(PaymentType.QI, newAmount, newCurrency);
                                                var serializeProductUserParameters = JsonConvert.SerializeObject(productUserParameters);

                                                Order order = addOrder(user, orderNo, PaymentType.QI, needToVerification, transactionId);
                                                await addOrderItem(models, order.Id, additionalPrice, serializeProductUserParameters);
                                                addPayment(order.Id, newCurrency, newAmount, PaymentType.QI);
                                                ExpirCookie(HttpContext, user.UserName + "_AllCoupon");
                                                _uow.Save();

                                                return Json(new { success = true, url });
                                            }
                                            else
                                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                        }
                                        else
                                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                    }
                                }
                            }
                        }
                        else
                        {
                            user.IsSuspended = true;
                            signOut(user.EnglishName, user.Email);
                            _uow.Save();

                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                        }
                    }
                    else
                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                }
                else
                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
            }
            else
                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
        }

        public async Task<IActionResult> QISuccess(string token)
        {
            var qiPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.QI,
                TransactionId = null,
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var paymentToken = _paymentTokenService.GetToken(token);

            if (paymentToken != null && paymentToken.IsUsed == false && paymentToken.CreatedDate.AddHours(1) >= DateTime.Now.ToLocalTime())
            {
                paymentToken.IsUsed = true;
                _uow.Save();

                var jwtSecret = _settings.Value.JWTSecret;

                var jsona_res = JsonConvert.DeserializeObject<dynamic>(Jose.JWT.Decode(token, Encoding.ASCII.GetBytes(jwtSecret.Secret)));

                qiPurchase.OrderNo = Convert.ToInt32(jsona_res.orderId);

                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == qiPurchase.OrderNo).FirstOrDefault();

                if (order != null && order.OrderNo == qiPurchase.OrderNo)
                {
                    qiPurchase.TransactionId = order.TransactionId;

                    var payment = _paymentService.GetAll().Where(a => a.OrderId == order.Id).FirstOrDefault();
                    payment.PaymentStatus = PaymentStatus.Paid;
                    qiPurchase.PaymentStatus = PaymentStatus.Paid;
                    qiPurchase.Message = PaymentResource.PaymentSuccessful;
                    qiPurchase.PaymentAmount = payment.Total;
                    qiPurchase.PaymentCurrency = payment.Currency;
                    await paymentSuccessUpdateOrderItem(order, payment, qiPurchase, false);

                    var user = _userService.GetById(order.UserId);
                    ExpirCookie(HttpContext, user.UserName);
                    ExpirCookie(HttpContext, "privateProductCookie");

                }
                else
                {
                    qiPurchase.Status = "Failed";
                    qiPurchase.PaymentStatus = PaymentStatus.Failed;
                    qiPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }
            else
            {
                qiPurchase.Status = "Failed";
                qiPurchase.PaymentStatus = PaymentStatus.Failed;
                qiPurchase.Message = PaymentResource.PaymentExpired;
            }

            return View(qiPurchase);
        }

        public IActionResult QIFail(string authToken, string CartID, string auth_status)
        {
            var qiPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.QI,
                TransactionId = null,
                Status = "Failed",
                OrderNo = Convert.ToInt32(CartID),
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == qiPurchase.OrderNo).FirstOrDefault();
            if (order != null)
            {
                if (!order.IsConfirm)
                {
                    order.IsConfirm = true;

                    var payment = updatePayment(order, PaymentStatus.Failed);
                    paymentFailedUpdateOrderItem(order);
                    _uow.Save();
                }

                qiPurchase.PaymentStatus = PaymentStatus.Failed;
                qiPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }
            else
            {
                qiPurchase.PaymentStatus = PaymentStatus.Failed;
                qiPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }

            return View(qiPurchase);
        }

        public IActionResult QICancel(string authToken, string CartID, string auth_status)
        {
            var qiPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.QI,
                TransactionId = null,
                Status = "Failed",
                OrderNo = Convert.ToInt32(CartID),
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == qiPurchase.OrderNo).FirstOrDefault();
            if (order != null)
            {
                if (!order.IsConfirm)
                {
                    order.IsConfirm = true;

                    var payment = updatePayment(order, PaymentStatus.Failed);
                    paymentFailedUpdateOrderItem(order);
                    _uow.Save();
                }

                qiPurchase.PaymentStatus = PaymentStatus.Failed;
                qiPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }
            else
            {
                qiPurchase.PaymentStatus = PaymentStatus.Failed;
                qiPurchase.Message = PaymentResource.PaymentNotSuccessful;
            }

            return View(qiPurchase);
        }
        #endregion

        #region Crypto
        [HttpPost]
        public async Task<IActionResult> CryptoPayment(List<ProductUserInLineGridViewModel> models, float amount, Currency currency, string currency2, List<ProductUserParametersViewModel> productUserParameters)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                if (currency2 == "USDC" || currency2 == "USDT.ERC20" || currency2 == "USDC.TRC20" || currency2 == "USDT.TRC20")
                {
                    var paymentValid = checkPaymentValidation(models);

                    if (paymentValid)
                    {
                        string currencyCookieValue = Request.Cookies[Encrypt("currency")];
                        if (!string.IsNullOrEmpty(currencyCookieValue))
                        {
                            currencyCookieValue = Decrypt(currencyCookieValue, false);
                            var newCurrency = _entityHelper.GetCurrencyByString(currencyCookieValue);
                            if (newCurrency == currency)
                            {
                                float newAmount = calculateFinalPaymentPrice(models, newCurrency);
                                float additionalPrice = productUserParametersValue(models, productUserParameters, newCurrency);

                                newAmount = newAmount + additionalPrice;
                                newAmount = _entityHelper.ConvertFloatValueToTwoDigit(newAmount);

                                if (newAmount <= 0 || amount <= 0)
                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                else
                                {
                                    if (amount < newAmount)
                                    {
                                        user.IsSuspended = true;
                                        signOut(user.EnglishName, user.Email);
                                        _uow.Save();

                                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                    }
                                    else
                                    {
                                        var fee = getPaymentMethodFee(PaymentType.Crypto);

                                        if (fee < 0)
                                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });

                                        else
                                        {
                                            bool productUserParametersValidate = true;

                                            if (productUserParameters.Count() > 0)
                                                productUserParametersValidate = checkProductUserParametersValidate(productUserParameters, productUserParametersValidate);

                                            if (productUserParametersValidate)
                                            {
                                                newAmount = newAmount + ((newAmount * fee) / 100);
                                                int orderNo = await setOrderNo();

                                                string apiAddress = _settings.Value.TransactionAddress.APIAddress;
                                                var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";

                                                var apiUrl = APIHelper.GetCryptoInputAddress(baseUri, orderNo, newAmount, user.Id, user.Email, newCurrency, currency2);

                                                var result = await _paymentsService.CryptoGetAsync<string>(apiUrl);

                                                if (!string.IsNullOrEmpty(result))
                                                {
                                                    string[] splitResult = result.Split("?egadm_Crypto_TransactionId=");

                                                    var url = splitResult[0];
                                                    var transactionId = splitResult[1];

                                                    var needToVerification = checkPaymentMethodNeedToVerification(PaymentType.Crypto, newAmount, newCurrency);
                                                    var serializeProductUserParameters = JsonConvert.SerializeObject(productUserParameters);

                                                    Order order = addOrder(user, orderNo, PaymentType.Crypto, needToVerification, transactionId);
                                                    await addOrderItem(models, order.Id, additionalPrice, serializeProductUserParameters);
                                                    addPayment(order.Id, newCurrency, newAmount, PaymentType.Crypto);
                                                    ExpirCookie(HttpContext, user.UserName + "_AllCoupon");
                                                    _uow.Save();

                                                    return Json(new { success = true, url = url });
                                                }
                                                else
                                                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                            }
                                            else
                                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                                        }
                                    }
                                }
                            }
                            else
                            {
                                user.IsSuspended = true;
                                signOut(user.EnglishName, user.Email);
                                _uow.Save();

                                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                            }
                        }
                        else
                            return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                    }
                    else
                        return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
                }
                else
                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
            }
            else
                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
        }

        public async Task<IActionResult> CryptoSuccess(string token)
        {
            var cryptoPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.Crypto,
                TransactionId = null,
                PurchaseDate = DateTime.Now.ToShortDateString()
            };

            var paymentToken = _paymentTokenService.GetToken(token);

            if (paymentToken != null && paymentToken.IsUsed == false && paymentToken.CreatedDate.AddHours(1) >= DateTime.Now.ToLocalTime())
            {
                paymentToken.IsUsed = true;
                _uow.Save();

                var jwtSecret = _settings.Value.JWTSecret;

                var jsona_res = JsonConvert.DeserializeObject<dynamic>(Jose.JWT.Decode(token, Encoding.ASCII.GetBytes(jwtSecret.Secret)));

                cryptoPurchase.OrderNo = Convert.ToInt32(jsona_res.orderId);

                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == cryptoPurchase.OrderNo).FirstOrDefault();

                if (order != null && order.OrderNo == cryptoPurchase.OrderNo && !order.IsConfirm)
                {
                    var isConfirm = order.IsConfirm;

                    cryptoPurchase.TransactionId = order.TransactionId;

                    var payment = _paymentService.GetAll().Where(a => a.OrderId == order.Id).FirstOrDefault();
                    payment.PaymentStatus = PaymentStatus.Paid;
                    cryptoPurchase.PaymentStatus = PaymentStatus.Paid;
                    cryptoPurchase.Message = PaymentResource.PaymentSuccessful;
                    cryptoPurchase.PaymentAmount = payment.Total;
                    cryptoPurchase.PaymentCurrency = payment.Currency;
                    await paymentSuccessUpdateOrderItem(order, payment, cryptoPurchase, isConfirm);

                    var user = _userService.GetById(order.UserId);
                    ExpirCookie(HttpContext, user.UserName);
                    ExpirCookie(HttpContext, "privateProductCookie");
                }
                else
                {
                    cryptoPurchase.Status = "Failed";
                    cryptoPurchase.PaymentStatus = PaymentStatus.Failed;
                    cryptoPurchase.Message = PaymentResource.PaymentNotSuccessful;
                }
            }
            else
            {
                cryptoPurchase.Status = "Failed";
                cryptoPurchase.PaymentStatus = PaymentStatus.Failed;
                cryptoPurchase.Message = PaymentResource.PaymentExpired;
            }

            return View(cryptoPurchase);
        }

        public IActionResult CryptoCancel(string token)
        {
            var cryptoPurchase = new PaymentPurchaseSummaryViewModel
            {
                PaymentType = PaymentType.Crypto,
                TransactionId = null,
                Status = "Failed",
                PurchaseDate = DateTime.Now.ToShortDateString(),
                PaymentStatus = PaymentStatus.Failed,
                Message = PaymentResource.PaymentNotSuccessful
            };

            var paymentToken = _paymentTokenService.GetToken(token);

            if (paymentToken != null && paymentToken.IsUsed == false && paymentToken.CreatedDate.AddHours(1) >= DateTime.Now.ToLocalTime())
            {
                paymentToken.IsUsed = true;
                _uow.Save();

                var jwtSecret = _settings.Value.JWTSecret;

                var jsona_res = JsonConvert.DeserializeObject<dynamic>(Jose.JWT.Decode(token, Encoding.ASCII.GetBytes(jwtSecret.Secret)));

                cryptoPurchase.OrderNo = Convert.ToInt32(jsona_res.orderId);

                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == cryptoPurchase.OrderNo).FirstOrDefault();
                if (order != null)
                {
                    if (!order.IsConfirm)
                    {
                        order.IsConfirm = true;

                        var payment = updatePayment(order, PaymentStatus.Failed);
                        paymentFailedUpdateOrderItem(order);
                        _uow.Save();
                    }
                }
            }

            return View(cryptoPurchase);
        }
        #endregion

        #region Update Payment
        private async Task paymentSuccessUpdateOrderItem(Order order, Payment payment, PaymentPurchaseSummaryViewModel purchaseSummary, bool isConfirm)
        {
            var generalOrderList = getGeneralOrders(order, payment, OrderStatus.Paid);

            var orderItemTemp = generalOrderList.GroupBy(a => a.ProductUserId).Select(a => new
            {
                OrderItemId = a.FirstOrDefault().OrderItemId,
                ProductUserId = a.Key,
                PriceDiscountId = a.FirstOrDefault().PriceDiscountId,
                ProductKeyId = a.FirstOrDefault().ProductKeyId,
                OrderItemNo = a.FirstOrDefault().OrderItemNo,
                Quantity = a.FirstOrDefault().Quantity > 1 ? a.FirstOrDefault().Quantity : a.Count(),
                Title = a.FirstOrDefault().Title,
                ProductType = a.FirstOrDefault().ProductType,
                Code = a.FirstOrDefault().Code,
                ProductId = a.FirstOrDefault().ProductId,
                SellerUserName = a.FirstOrDefault().SellerUserName,
                SellerEmail = a.FirstOrDefault().SellerEmail,
                SellerName = a.FirstOrDefault().SellerName,
                DeliveryTime = a.FirstOrDefault().DeliveryTime,
                Stock = a.FirstOrDefault().Stock,
                Price = _entityHelper.ConvertFloatValueToTwoDigit(a.FirstOrDefault().Price),
                OrginalPrice = _entityHelper.ConvertFloatValueToTwoDigit(a.FirstOrDefault().Price),
                FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(a.FirstOrDefault().FinalPrice),
                Currency = a.FirstOrDefault().Currency,
            }).AsEnumerable();

            purchaseSummary.OrderItemList = Mapper.Map<List<GeneralOrderViewModel>>(orderItemTemp);

            loadOrderItemListDocuments(purchaseSummary.OrderItemList);

            purchaseSummary.PaymentAmount = _entityHelper.ConvertFloatValueToTwoDigit(purchaseSummary.PaymentAmount);

            var user = _userService.GetById(order.UserId);
            purchaseSummary.Email = user.Email;

            if ((user.IsVerified && user.VerificationStatus == VerificationStatus.Accepted) || order.NeedToVerification == false)
                await addOrderConversationService(order.OrderItems, order.UserId);

            if (isConfirm == false)
                _entityHelper.SendFinalPayEmail(order, payment, generalOrderList, HttpContext);
        }

        private List<GeneralOrderViewModel> getGeneralOrders(Order order, Payment payment, OrderStatus orderStatus)
        {
            var productUserPriceHistoryList = _ProductUserPriceHistoryService.GetAll().Include(a => a.ProductUser).Include(a => a.ProductUser.User).Include(a => a.ProductUser.Product);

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

        private void paymentFailedUpdateOrderItem(Order order)
        {
            paymentUpdateProductKey(order);
            paymentUpdateCouponOrderItem(order);
            paymentUpdateProductUser(order);

            foreach (var orderItem in order.OrderItems)
                if (orderItem.ProductKeyId != null && orderItem.ProductKeyId != Guid.Empty)
                    orderItem.ProductKeyId = null;

            order.OrderItems = order.OrderItems.Select(c => { c.OrderStatus = OrderStatus.Failed; return c; }).ToList();
        }

        private void paymentUpdateProductKey(Order order)
        {
            var productKeyList = _productKeyService.GetAll().Where(a => a.IsExpired == true).AsEnumerable();
            productKeyList = productKeyList.Join(order.OrderItems, a => a.Id, b => b.ProductKeyId, (first, second) => first).AsEnumerable();
            foreach (var productKeyItem in productKeyList)
                productKeyItem.IsExpired = false;
        }

        private void paymentUpdateCouponOrderItem(Order order)
        {
            var couponOrderItemList = _couponOrderItemService.GetAll().AsEnumerable();
            couponOrderItemList = couponOrderItemList.Join(order.OrderItems, a => a.OrderItemId, b => b.Id, (first, second) => first).AsEnumerable();
            if (couponOrderItemList.Any())
                foreach (var couponOrderItem in couponOrderItemList)
                    _couponOrderItemService.Delete(couponOrderItem);
        }

        private void paymentUpdateProductUser(Order order)
        {
            var productUserList = _productUserService.GetAll();
            foreach (var orderItem in order.OrderItems)
            {
                var productUser = productUserList.Where(a => a.Id == orderItem.ProductUserId).FirstOrDefault();
                if (productUser.IsUnlimited == false || productUser.IsUnlimited == null)
                {
                    productUser.Stock = productUser.Stock + orderItem.Quantity;
                }
            }
        }

        private Payment updatePayment(Order order, PaymentStatus paymentStatus)
        {
            var payment = _paymentService.GetAll().Where(a => a.OrderId == order.Id).FirstOrDefault();
            if (payment != null)
                payment.PaymentStatus = paymentStatus;

            if (paymentStatus == PaymentStatus.InPerson || paymentStatus == PaymentStatus.Paid)
                payment.ConfirmDate = DateTime.UtcNow;

            return payment;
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

        #region Other Function
        [HttpPost]
        public IActionResult GetCartProductUserList(string modelParameters)
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = JsonConvert.DeserializeObject<List<PaymentProductListViewModel>>(modelParameters);
                if (model.Count() > 0)
                {
                    var result = Mapper.Map<List<ProductUserInLineGridViewModel>>(model);

                    result = result.Select(c => { c.TotalPrice = _entityHelper.ConvertFloatValueToTwoDigit(c.FinalPrice * c.CartCount); return c; }).ToList();

                    return Json(new { success = true, result });
                }
                else
                    return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
            }
            else
                return Json(new { success = false, message = PaymentResource.PaymentNotSuccessful });
        }

        [HttpPost]
        public IActionResult GetProcessingFee(PaymentType paymentType)
        {
            if (paymentType != PaymentType.Wallet)
            {
                var paymentMethod = _paymentMethodService.GetAll().Where(a => a.PaymentType == paymentType && a.IsDeleted == false).FirstOrDefault();
                if (paymentMethod != null)
                {
                    return Json(new { success = true, processingFee = paymentMethod.Commission });
                }
                else
                    return Json(new { success = false, message = PaymentPageResource.InvalidPaymentMethod });
            }
            else
                return Json(new { success = true, processingFee = 0 });
        }

        public IActionResult ToUpCredit()
        {
            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null)
            {
                var model = new TopUpUserWalletViewModel();
                string reCaptchClientKey = _settings.Value.GoogleReCaptchaKey.ClientKey;
                model.GoogleRecaptchaResponse = reCaptchClientKey;
                model.UserId = user.Id;

                return View(model);
            }
            else
                return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        public IActionResult ToUpCredit(TopUpUserWalletViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _userService.GetById(CurrentUser.UserId);
                if (user != null)
                {
                    var walletCodes = _walletCodesService.GetAll().Include(a => a.Wallet).Where(a => a.WalletCode == Encrypt(model.WalletCode)).FirstOrDefault();
                    if (walletCodes != null)
                    {
                        if (!walletCodes.IsRedeemed)
                        {
                            if (walletCodes.IsDisabled == true || walletCodes.WalletCodeStatus != WalletCodeStatus.Approved || walletCodes.Wallet.IsApproved == false || walletCodes.Wallet.IsDeleted == true)
                            {
                                if (walletCodes.WalletCodeStatus == WalletCodeStatus.WaitingAdminDisable)
                                    return Json(new { success = false, message = Resource.Resource.EndUser.BaseResource.InvalidCode });
                                else
                                    return Json(new { success = false, message = Resource.Resource.EndUser.BaseResource.InvalidCode });
                            }
                            else
                            {
                                var walletCountryList = _walletCountryService.GetAll().Where(a => a.WalletId == walletCodes.Wallet.Id);
                                if (walletCountryList.Any())
                                {
                                    var userAddress = _userAddressService.GetAll().Where(a => a.UserId == user.Id && a.AddressType == AddressType.DefaultAddress && a.IsDefault == true).FirstOrDefault();
                                    if (userAddress != null)
                                    {
                                        var existsCountry = walletCountryList.Where(a => a.CountryId == userAddress.CountryId).FirstOrDefault();
                                        if (existsCountry == null)
                                            return Json(new { success = false, message = Resource.Resource.EndUser.BaseResource.InvalidCode });
                                    }
                                    else
                                        return Json(new { success = false, message = Resource.Resource.EndUser.BaseResource.InvalidCode });
                                }

                                walletCodes.IsRedeemed = true;
                                user.NumberOfAttempt = 0;

                                var ip = _clientIP.GetClientIPAddress(HttpContext);

                                var walletAssign = new WalletAssign
                                {
                                    Id = Guid.NewGuid(),
                                    CreatedDate = DateTime.UtcNow,
                                    UserId = user.Id,
                                    WalletCodesId = walletCodes.Id,
                                    Ip = ip,
                                };

                                _walletAssignService.Add(walletAssign);

                                float currentAmount = 0;

                                var CurrentWalletUserAccount = _walletUserAccountService.GetAll().Where(a => a.UserId == user.Id).FirstOrDefault();
                                if (CurrentWalletUserAccount != null)
                                {
                                    CurrentWalletUserAccount.CurrentAmount = CurrentWalletUserAccount.CurrentAmount + walletCodes.Wallet.Price;
                                    currentAmount = CurrentWalletUserAccount.CurrentAmount;
                                }
                                else
                                {
                                    var walletUserAccount = new WalletUserAccount
                                    {
                                        Id = Guid.NewGuid(),
                                        CreatedDate = DateTime.Now,
                                        CurrentAmount = walletCodes.Wallet.Price,
                                        UserId = user.Id
                                    };

                                    _walletUserAccountService.Add(walletUserAccount);

                                    currentAmount = walletCodes.Wallet.Price;
                                }

                                _uow.Save();
                                return Json(new { success = true, currentAmount, message = String.Format(Resource.Resource.EndUser.BaseResource.YourWalletBalaneCharged, walletCodes.Wallet.Price) });
                            }
                        }
                        else
                            return Json(new { success = false, message = Resource.Resource.EndUser.BaseResource.YourKeyRedeemedBefore });
                    }
                    else
                    {
                        user.NumberOfAttempt = user.NumberOfAttempt + 1;
                        if (user.NumberOfAttempt >= 5)
                        {
                            user.IsSuspended = true;
                            user.NumberOfAttempt = 0;

                            var userBlockHistory = new UserBlockHistory
                            {
                                Id = Guid.NewGuid(),
                                UserId = user.Id,
                                BockReason = "Number of attempts for wallet code exceeded",
                                CreatedDate = DateTime.Now,
                            };

                            _userBlockHistoryService.Add(userBlockHistory);

                            _userHub.SignOutUser(user.Id.ToString());
                        }

                        _uow.Save();
                        return Json(new { success = false, message = "Invalid code" });
                    }
                }
                else
                    return RedirectToAction("AccessDenied", "Home", new { Area = "", returnUri = HttpContext.Request.Path.ToString() });
            }

            return Json(new { success = false, message = ModelState.GetErrors() });
        }

        public float getPaymentMethodFee(PaymentType paymentType)
        {
            var paymentMethod = _paymentMethodService.GetAll().Where(a => a.PaymentType == paymentType && a.IsDeleted == false).FirstOrDefault();
            if (paymentMethod != null)
            {
                return paymentMethod.Commission;
            }
            else
                return -1;
        }

        private void signOut(string name, string email)
        {
            var user = _userService.GetById(CurrentUser.UserId);

            if (user != null)
            {
                var userBlockHistory = new UserBlockHistory
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    BockReason = "The amount paid in the purchase has changed",
                    CreatedDate = DateTime.Now,
                };

                _userBlockHistoryService.Add(userBlockHistory);
            }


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

            sendAccountEmail(model, "AccountSuspendedEmail", "Your account has been suspended");
        }

        private void sendAccountEmail(AccountEmailViewModel model, string viewName, string emailTitle)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync(viewName, model);
            _emailSender.SendEmailAsync(model.Email, emailTitle, viewHtml.Result, null);
        }

        public float calculateFinalPaymentPrice(List<ProductUserInLineGridViewModel> models, Currency currency)
        {
            float totalPrice = 0;

            foreach (var item in models)
            {
                float price = 0;
                float finalPrice = 0;

                var productUser = _productUserService.GetById(item.Id);
                price = productUser.Price;

                if (productUser.Currency != currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(productUser.Currency, currency);
                    if (currencyExchange != null)
                        price = price * currencyExchange.Rate;
                }

                if (item.PriceDiscountId != null && item.PriceDiscountId != Guid.Empty)
                {
                    var priceDiscount = _priceDiscountService.GetById((Guid)item.PriceDiscountId);
                    price = price - (price * priceDiscount.Rate) / 100;
                }

                finalPrice = price * item.CartCount;

                if (item.CouponOrderItems.Count() > 0)
                {
                    foreach (var couponOrder in item.CouponOrderItems)
                    {
                        var couponId = _couponItemService.GetById(couponOrder.CouponItemId).CouponId;
                        var coupon = _couponService.GetById(couponId);

                        if (coupon.IsPercentage)
                            finalPrice = finalPrice - (price * (coupon.Rate * couponOrder.Quantity)) / 100;
                        else
                        {
                            if (currency != coupon.Currency)
                            {
                                var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                                if (currencyExchange != null)
                                {
                                    float newRate = coupon.Rate * currencyExchange.Rate;
                                    finalPrice = finalPrice - (newRate * couponOrder.Quantity);
                                }
                                else
                                    finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);

                            }
                            else
                                finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);
                        }
                    }
                }

                totalPrice += finalPrice;
            }

            totalPrice = _entityHelper.ConvertFloatValueToTwoDigit(totalPrice);
            return totalPrice;
        }

        private void addPayment(Guid orderId, Currency currency, float amount, PaymentType paymentType)
        {
            var ip = _clientIP.GetClientIPAddress(HttpContext);

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                OrderId = orderId,
                PaymentType = paymentType,
                PaymentStatus = PaymentStatus.Waiting,
                Total = amount,
                Date = DateTime.Now,
                Currency = currency,
                CreatedDate = DateTime.UtcNow,
                Ip = ip
            };

            _paymentService.Add(payment);
        }

        private async Task addOrderItem(List<ProductUserInLineGridViewModel> models, Guid orderId, float additionalPrice, string productUserParameters)
        {
            int orderItemNo = await setOrderItemNo();
            var user = _userService.GetById(CurrentUser.UserId);

            if (models.Any())
            {
                foreach (var productUserItem in models)
                {
                    var productUserPriceHistory = _ProductUserPriceHistoryService.GetAll().Where(a => a.ProductUserId == productUserItem.Id).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                    var productUser = _productUserService.GetAll().Where(a => a.Id == productUserItem.Id).Include(p => p.Product).FirstOrDefault();

                    var profitRange = _profitRangeService.GetById((Guid)productUser.ProfitRangeId);
                    var profitRangHistory = _profitRangeHistoryService.GetAll().Where(a => a.ProfitRangeId == profitRange.Id).OrderByDescending(a => a.CreatedDate).FirstOrDefault();

                    if (productUser.Product.ProductType == ProductType.Digital && productUser.ProductUserType != ProductUserType.VariablePriceProduct && productUser.ProductUserType != ProductUserType.PreOrderProduct)
                    {
                        List<ProductKey> previousProductKey = new List<ProductKey>();
                        List<int> couponItemQuantity = new List<int>();

                        productUser.Stock = productUser.Stock - productUserItem.CartCount;

                        foreach (var couponOrderItem in productUserItem.CouponOrderItems)
                            couponItemQuantity.Add(couponOrderItem.Quantity);

                        for (int i = 0; i < productUserItem.CartCount; i++)
                        {
                            Guid? productKeyId = null;
                            bool isNotSatisfy = false;

                            var productKey = _productKeyService.GetAll().Where(a => a.ProductUserId == productUserItem.Id && a.IsExpired == false).ToList();

                            if (previousProductKey.Count() > 0)
                                productKey = productKey.Except(previousProductKey).ToList();

                            if (productKey.Any())
                            {
                                var currentProductKey = productKey.FirstOrDefault();

                                productKeyId = currentProductKey.Id;
                                currentProductKey.IsExpired = true;
                                previousProductKey.Add(currentProductKey);
                                isNotSatisfy = false;
                            }
                            else if (productKey.Count() == 0 && productUser.Product.IsPreorder)
                                isNotSatisfy = true;

                            orderItemNo += 1;

                            var orderItem = new OrderItem
                            {
                                Id = Guid.NewGuid(),
                                OrderItemNo = orderItemNo,
                                OrderId = orderId,
                                ProductUserId = productUserItem.Id,
                                Quantity = 1,
                                CreatedDate = DateTime.UtcNow,
                                ProductKeyId = productKeyId,
                                PriceDiscountId = productUserItem.PriceDiscountId,
                                Description = productUser.EnglishDescription,
                                ProductUserPriceHistoryId = productUserPriceHistory.Id,
                                ProfitRangeHistoryId = profitRangHistory.Id,
                                OrderStatus = OrderStatus.Waiting,
                                AmountPaid = productUserItem.FinalPrice,
                                IsNotSatisfy = isNotSatisfy,
                                AdditionalPrice = 0,
                                ProductUserParameters = null
                            };

                            _orderItemService.Add(orderItem);

                            //add order logs here

                            updateSearchPanel(orderItemNo, orderItem.Id, productUser.UserId);
                            addCouponOrderItemInDigitalProduct(productUserItem, orderItem);
                        }
                    }
                    else if (productUser.Product.ProductType == ProductType.Digital && productUser.ProductUserType == ProductUserType.VariablePriceProduct)
                    {
                        if (productUser.IsUnlimited == false || productUser.IsUnlimited == null)
                            productUser.Stock = productUser.Stock - productUserItem.CartCount;

                        orderItemNo += 1;

                        string variablePriceProductContent = productUserItem.CartCount.ToString() + " x " + productUser.VariableItemUnit + " " + productUser.VariableUnitName;

                        var orderItem = new OrderItem
                        {
                            Id = Guid.NewGuid(),
                            OrderItemNo = orderItemNo,
                            OrderId = orderId,
                            ProductUserId = productUserItem.Id,
                            Quantity = productUserItem.CartCount,
                            CreatedDate = DateTime.UtcNow,
                            PriceDiscountId = productUserItem.PriceDiscountId,
                            ProductUserPriceHistoryId = productUserPriceHistory.Id,
                            ProfitRangeHistoryId = profitRangHistory.Id,
                            Description = productUser.EnglishDescription,
                            OrderStatus = OrderStatus.Waiting,
                            AmountPaid = productUserItem.FinalPrice,
                            IsNotSatisfy = true,
                            AdditionalPrice = additionalPrice,
                            ProductUserParameters = productUserParameters,
                            VariablePriceProductContent = variablePriceProductContent,
                        };

                        _orderItemService.Add(orderItem);

                        //add order logs here

                        updateSearchPanel(orderItemNo, orderItem.Id, productUser.UserId);
                        addCouponOrderItem(productUserItem, orderItem);
                    }
                    else if (productUser.Product.ProductType == ProductType.Digital && productUser.ProductUserType == ProductUserType.PreOrderProduct)
                    {
                        productUser.Stock = productUser.Stock - productUserItem.CartCount;

                        orderItemNo += 1;

                        var orderItem = new OrderItem
                        {
                            Id = Guid.NewGuid(),
                            OrderItemNo = orderItemNo,
                            OrderId = orderId,
                            ProductUserId = productUserItem.Id,
                            Quantity = productUserItem.CartCount,
                            CreatedDate = DateTime.UtcNow,
                            PriceDiscountId = productUserItem.PriceDiscountId,
                            ProductUserPriceHistoryId = productUserPriceHistory.Id,
                            ProfitRangeHistoryId = profitRangHistory.Id,
                            Description = productUser.EnglishDescription,
                            OrderStatus = OrderStatus.Waiting,
                            AmountPaid = productUserItem.FinalPrice,
                            IsNotSatisfy = true,
                            AdditionalPrice = 0,
                            ProductUserParameters = null,
                            VariablePriceProductContent = null,
                        };

                        _orderItemService.Add(orderItem);

                        //add order logs here

                        updateSearchPanel(orderItemNo, orderItem.Id, productUser.UserId);
                        addCouponOrderItem(productUserItem, orderItem);
                    }
                    else if (productUser.Product.ProductType == ProductType.Physical)
                    {
                        productUser.Stock = productUser.Stock - productUserItem.CartCount;
                        orderItemNo += 1;

                        var orderItem = new OrderItem
                        {
                            Id = Guid.NewGuid(),
                            OrderItemNo = orderItemNo,
                            OrderId = orderId,
                            ProductUserId = productUserItem.Id,
                            Quantity = productUserItem.CartCount,
                            CreatedDate = DateTime.UtcNow,
                            PriceDiscountId = productUserItem.PriceDiscountId,
                            ProductUserPriceHistoryId = productUserPriceHistory.Id,
                            ProfitRangeHistoryId = profitRangHistory.Id,
                            Description = productUser.EnglishDescription,
                            OrderStatus = OrderStatus.Waiting,
                            AmountPaid = productUserItem.FinalPrice,
                            IsNotSatisfy = false,
                            AdditionalPrice = 0,
                            ProductUserParameters = null
                        };

                        _orderItemService.Add(orderItem);

                        //add order logs here

                        updateSearchPanel(orderItemNo, orderItem.Id, productUser.UserId);
                        addCouponOrderItem(productUserItem, orderItem);
                    }
                    else if (productUser.Product.ProductType == ProductType.Downloadable)
                    {
                        orderItemNo += 1;
                        var orderItem = new OrderItem
                        {
                            Id = Guid.NewGuid(),
                            OrderItemNo = orderItemNo,
                            OrderId = orderId,
                            ProductUserId = productUserItem.Id,
                            Quantity = productUserItem.CartCount,
                            CreatedDate = DateTime.UtcNow,
                            PriceDiscountId = productUserItem.PriceDiscountId,
                            ProductUserPriceHistoryId = productUserPriceHistory.Id,
                            ProfitRangeHistoryId = profitRangHistory.Id,
                            Description = productUser.EnglishDescription,
                            OrderStatus = OrderStatus.Waiting,
                            AmountPaid = productUserItem.FinalPrice,
                            IsNotSatisfy = false,
                            AdditionalPrice = 0,
                            ProductUserParameters = null
                        };

                        _orderItemService.Add(orderItem);
                        updateSearchPanel(orderItemNo, orderItem.Id, productUser.UserId);
                        addCouponOrderItem(productUserItem, orderItem);
                    }

                    ExpirCookie(HttpContext, "GuestUser_Coupon_" + productUser.Code);
                    ExpirCookie(HttpContext, user.UserName + "_Coupon_" + productUser.Code);
                }
            }
        }

        private void updateSearchPanel(int orderItemNo, Guid orderItemId, Guid userId)
        {
            var siteMapPath = _settings.Value.Document.SiteMapFileRootPath;
            var siteMapFolder = Path.Combine(_environment.WebRootPath, $"{siteMapPath}");
            var filePath = $"{siteMapFolder}\\searchPanel.xml";

            if (!System.IO.File.Exists(filePath))
            {
                var nodes = _siteMapHelper.GetPanelSearch();
                _siteMapHelper.SetPanelSearchDocument(nodes);
            }
            else
            {
                var content = _siteMapHelper.GetSearchPanelDocument();
                if (content != null)
                {
                    XElement urlElement = new XElement(
                    "url",
                    new XElement(
                        "loc",
                        Uri.EscapeUriString("/Admin/Order/TransactionInformation/" + orderItemId)),
                    new XElement(
                        "title",
                        orderItemNo + " - order"),
                    new XElement(
                        "modalTitle",
                        "Transaction Information"),
                    new XElement(
                        "modalSize",
                        "xl"),
                    new XElement(
                        "modalId",
                        "transactionInformationModal"),
                    new XElement(
                        "id",
                        orderItemId.ToString()),
                    new XElement(
                        "userId",
                        userId.ToString()));

                    content.Root.Add(urlElement);

                    if (!Directory.Exists(siteMapFolder))
                        Directory.CreateDirectory(siteMapFolder);

                    byte[] output = Encoding.UTF8.GetBytes(content.Root.ToString());

                    FileStream fileStream = System.IO.File.Create($"{siteMapFolder}\\searchPanel.xml");
                    fileStream.Write(output, 0, output.Length);
                    fileStream.Close();
                }
            }
        }

        private void addCouponOrderItemInDigitalProduct(ProductUserInLineGridViewModel productUserItem, OrderItem orderItem)
        {
            foreach (var couponOrderItem in productUserItem.CouponOrderItems)
            {
                if (couponOrderItem.Quantity > 0)
                {
                    var couponOrder = new CouponOrderItem
                    {
                        Id = Guid.NewGuid(),
                        CreatedDate = DateTime.Now,
                        OrderItemId = orderItem.Id,
                        CouponItemsId = couponOrderItem.CouponItemId,
                        Quantity = 1,
                        UserId = CurrentUser.UserId
                    };
                    _couponOrderItemService.Add(couponOrder);
                    updateCoupon(couponOrderItem);
                    couponOrderItem.Quantity -= 1;
                }
            }
        }

        private void addCouponOrderItem(ProductUserInLineGridViewModel productUserItem, OrderItem orderItem)
        {
            foreach (var couponOrderItem in productUserItem.CouponOrderItems)
            {
                var couponOrder = new CouponOrderItem
                {
                    Id = Guid.NewGuid(),
                    CreatedDate = DateTime.Now,
                    OrderItemId = orderItem.Id,
                    CouponItemsId = couponOrderItem.CouponItemId,
                    Quantity = couponOrderItem.Quantity,
                    UserId = CurrentUser.UserId
                };
                _couponOrderItemService.Add(couponOrder);
                updateCoupon(couponOrderItem);
            }
        }

        private void updateCoupon(CouponOrderItemViewModel couponOrderItem)
        {
            var couponItem = _couponItemService.GetAll().Include(c => c.Coupon).Where(a => a.Id == couponOrderItem.CouponItemId).FirstOrDefault();
            if (couponItem.UserId != null && couponItem.UserId != Guid.Empty)
            {
                couponItem.Coupon.AmountOfUses -= couponOrderItem.Quantity;
            }
        }

        private Order addOrder(User user, int orderNo, PaymentType paymentType, bool needToVerification, string transactionId = null)
        {
            float commissionAmount = 0;

            var paymentMethod = _paymentMethodService.GetAll().Where(a => a.PaymentType == paymentType).FirstOrDefault();
            if (paymentMethod != null)
                commissionAmount = paymentMethod.Commission;
            else
                commissionAmount = 0;

            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                OrderNo = orderNo,
                Date = DateTime.UtcNow,
                TransactionId = transactionId,
                NeedToVerification = needToVerification,
                CommissionAmount = commissionAmount,
                CreatedDate = DateTime.UtcNow
            };

            _orderService.Add(order);
            return order;
        }

        private async Task<int> setOrderNo()
        {
            int orderNo = 0;
            var existOrderNo = _orderService.GetAll().AsEnumerable();
            if (existOrderNo.Any())
            {
                orderNo = _orderService.GetAll().AsEnumerable().Select(b => b.OrderNo).Max() + 1;
                var code = await _orderService.GetAll().Where(a => a.OrderNo == orderNo).FirstOrDefaultAsync();

                while (code != null)
                {
                    orderNo += 1;
                    code = await _orderService.GetAll().Where(a => a.OrderNo == orderNo).FirstOrDefaultAsync();
                }
            }
            else
                orderNo = 1000001;

            if (orderNo == 11009486)
                orderNo = 11009906;

            return orderNo;
        }

        private async Task<int> setOrderItemNo()
        {
            int orderItemNo = 0;
            var existOrderItemNo = _orderItemService.GetAll().AsEnumerable();
            if (existOrderItemNo.Any())
            {
                orderItemNo = _orderItemService.GetAll().AsEnumerable().Select(b => b.OrderItemNo).Max() + 1;
                var code = await _orderItemService.GetAll().Where(a => a.OrderItemNo == orderItemNo).FirstOrDefaultAsync();

                while (code != null)
                {
                    orderItemNo += 1;
                    code = await _orderItemService.GetAll().Where(a => a.OrderItemNo == orderItemNo).FirstOrDefaultAsync();
                }

            }
            else
                orderItemNo = 10000001;

            return orderItemNo;
        }

        private bool checkPaymentValidation(List<ProductUserInLineGridViewModel> models)
        {
            bool paymentIsValid;
            bool couponsIsValid = true, productsIsValid = true;
            foreach (var item in models)
            {
                couponsIsValid = checkCouponsPaymentValidation(item, ref couponsIsValid);
                productsIsValid = checkProductsPaymentValidation(item, ref productsIsValid);
                if (couponsIsValid == false || productsIsValid == false)
                    break;
            }

            if (couponsIsValid && productsIsValid)
                paymentIsValid = true;
            else
                paymentIsValid = false;

            return paymentIsValid;
        }

        private bool checkProductsPaymentValidation(ProductUserInLineGridViewModel model, ref bool productsIsValid)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == model.Id && a.Product.Status == Status.Accepted && a.CurrentStatus == Status.Accepted && a.Stock >= model.CartCount).FirstOrDefault();
            if (productUser != null)
            {
                var currentKeyCount = _entityHelper.GetCurrntProductUserStock(productUser.Id);
                if (currentKeyCount == -1 || currentKeyCount >= model.CartCount)
                    productsIsValid = true;
                else
                    productsIsValid = false;
            }
            else
                productsIsValid = false;

            return productsIsValid;
        }

        private bool checkCouponsPaymentValidation(ProductUserInLineGridViewModel model, ref bool couponsIsValid)
        {
            if (model.CouponOrderItems != null)
            {
                foreach (var item in model.CouponOrderItems)
                {
                    if (item.CouponItemId != null && item.CouponItemId != Guid.Empty)
                    {
                        var coupon = _couponItemService.GetAll().Include(a => a.Coupon).Where(a => a.Id == item.CouponItemId).Select(a => a.Coupon).FirstOrDefault();
                        if (coupon != null)
                        {
                            if (coupon.AmountOfUses < item.Quantity && coupon.ToDate < DateTime.Now)
                            {
                                couponsIsValid = false;
                                break;
                            }
                        }
                        else
                        {
                            couponsIsValid = false;
                            break;
                        }
                    }
                }

            }

            return couponsIsValid;
        }

        private void getAllPaymentMethod(PaymentInformationViewModel model)
        {
            string privateCookieValue = Request.Cookies[Encrypt("privateProductCookie")];
            if (string.IsNullOrEmpty(privateCookieValue) || model.PaymentProductList.Count() > 1)
            {
                var paymentMethodList = _paymentMethodService.GetAll().Where(a => a.IsDeleted == false);
                if (paymentMethodList.Any())
                {
                    model.PaymentMethods = Mapper.Map<List<PaymentMethodViewModel>>(paymentMethodList);
                }
            }
            else if (!string.IsNullOrEmpty(privateCookieValue) && model.PaymentProductList.Count() == 1)
            {
                var productUser = _productUserService.GetById(model.PaymentProductList.FirstOrDefault().Id);
                if (productUser != null)
                {
                    var productPaymentMethodList = _productPaymentMethodService.GetAll().Include(a => a.PaymentMethod).Where(a => a.ProductId == productUser.ProductId);
                    if (productPaymentMethodList.Any())
                    {
                        model.PaymentMethods = Mapper.Map<List<PaymentMethodViewModel>>(productPaymentMethodList.Select(a => a.PaymentMethod));
                    }
                    else
                    {
                        var paymentMethodList = _paymentMethodService.GetAll().Where(a => a.IsDeleted == false);
                        if (paymentMethodList.Any())
                        {
                            model.PaymentMethods = Mapper.Map<List<PaymentMethodViewModel>>(paymentMethodList);
                        }
                    }
                }
            }
        }

        private void getWalletUsreAccount(PaymentInformationViewModel model, Guid userId, Currency currency)
        {
            var walletUserAccount = _walletUserAccountService.GetAll().Where(a => a.UserId == userId).FirstOrDefault();
            if (walletUserAccount != null)
            {
                if (currency != Currency.USD)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(Currency.USD, currency);
                    if (currencyExchange != null)
                        model.WalletBalance = walletUserAccount.CurrentAmount * currencyExchange.Rate;
                    else
                        model.WalletBalance = walletUserAccount.CurrentAmount;
                }
                else
                    model.WalletBalance = walletUserAccount.CurrentAmount;
            }
            else
                model.WalletBalance = 0;

            model.WalletBalance = _entityHelper.ConvertFloatValueToTwoDigit(model.WalletBalance);
        }

        private string getEmailFileUploadPath()
        {
            var emailPhysicalRootPath = _settings.Value.Document.EmailPhysicalRootPath;
            var emailUploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{emailPhysicalRootPath}");
            if (Directory.Exists(emailUploadsRootFolder))
                return emailUploadsRootFolder;
            else
                return null;
        }

        private bool checkUser(User user, bool isPhysical)
        {
            bool isValid = true;

            if (string.IsNullOrEmpty(user.Mobile))
                isValid = false;

            if (isPhysical)
            {
                var defaultAddress = _userAddressService.GetAll().Where(a => a.IsDefault == true && a.UserId == user.Id && a.AddressType == AddressType.DefaultAddress).FirstOrDefault();
                if (defaultAddress == null)
                    isValid = false;
                else if (string.IsNullOrEmpty(defaultAddress.ZipCode) || string.IsNullOrEmpty(defaultAddress.City) || string.IsNullOrEmpty(defaultAddress.State) || string.IsNullOrEmpty(defaultAddress.Street) || string.IsNullOrEmpty(defaultAddress.HouseNumber))
                    isValid = false;
            }

            return isValid;
        }

        private void loadOrderItemListDocuments(List<GeneralOrderViewModel> orderItemList)
        {
            foreach (var item in orderItemList)
                getProductCoverImage(item);
        }

        private void getProductCoverImage(GeneralOrderViewModel currentProduct)
        {
            var defaultDocument = _entityHelper.GetProductDocument(currentProduct.ProductId, DocumentType.ProductCoverImage);
            if (defaultDocument != null)
                currentProduct.DefaultDocument = Mapper.Map<DocumentViewModel>(defaultDocument);
        }

        private async Task<string> updateWalletPayment(Currency currency, float newAmount, int orderNo, Guid userId)
        {
            var url = string.Empty;
            var token = string.Empty;

            string apiAddress = _settings.Value.TransactionAddress.APIAddress;
            var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";
            var apiUrl = APIHelper.GetWalletInputAddress(baseUri, orderNo, newAmount, currency);

            var result = await _paymentsService.WalletGetAsync<string>(apiUrl);

            if (result == "success")
            {
                token = generateJWTToken(newAmount, orderNo, userId, "walletsuccess");

                var paymentToken = _paymentTokenService.GetToken(token);

                while (paymentToken != null)
                {
                    token = generateJWTToken(newAmount, orderNo, userId, "walletsuccess");
                    paymentToken = _paymentTokenService.GetToken(token);
                }

                var newPaymentToken = new PaymentToken
                {
                    Id = Guid.NewGuid(),
                    Token = token,
                    CreatedDate = DateTime.Now.ToLocalTime(),
                    IsUsed = false,
                };

                _paymentTokenService.Add(newPaymentToken);

                url = "/Payment/WalletSuccess?token=" + token;
            }
            else
            {
                token = generateJWTToken(newAmount, orderNo, userId, "walletfailed");

                var paymentToken = _paymentTokenService.GetToken(token);

                while (paymentToken != null)
                {
                    token = generateJWTToken(newAmount, orderNo, userId, "walletfailed");
                    paymentToken = _paymentTokenService.GetToken(token);
                }

                var newPaymentToken = new PaymentToken
                {
                    Id = Guid.NewGuid(),
                    Token = token,
                    CreatedDate = DateTime.Now.ToLocalTime(),
                    IsUsed = false,
                };

                _paymentTokenService.Add(newPaymentToken);

                url = "/Payment/WalletFailed?token=" + token;
            }

            _uow.Save();

            return url;
        }

        private string generateJWTToken(float newAmount, int orderNo, Guid userId, string mode)
        {
            var currentDate = DateTime.Now.ToLocalTime();
            var expDate = currentDate.AddHours(1);

            IDictionary<string, object> dataarray = new Dictionary<string, object>();
            dataarray.Add("amount", newAmount);
            dataarray.Add("userId", userId);
            dataarray.Add("orderId", orderNo);
            dataarray.Add("date", currentDate);
            dataarray.Add("exp", expDate);
            dataarray.Add("mode", mode);

            var jwtSecret = _settings.Value.JWTSecret;

            string token = Jose.JWT.Encode(dataarray, Encoding.ASCII.GetBytes(jwtSecret.Secret), Jose.JwsAlgorithm.HS256);

            return token;
        }

        private bool checkPaymentMethodNeedToVerification(PaymentType paymentType, float amount, Currency currency)
        {
            var needToVerification = false;
            float totalAmount = 0;

            var user = _userService.GetById(CurrentUser.UserId);
            if (user != null && !user.IsVerified)
            {
                var paymentMethod = _paymentMethodService.GetAll().Where(a => a.PaymentType == paymentType).FirstOrDefault();
                if (paymentMethod != null)
                    if (paymentMethod.NeedVerificationAmount)
                    {
                        var orderList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.Order.UserId == user.Id && (a.OrderStatus == OrderStatus.InPerson || a.OrderStatus == OrderStatus.Paid)).AsEnumerable();
                        if (orderList.Any())
                        {
                            var paymentList = _paymentService.GetAll().Where(a => (a.PaymentStatus == PaymentStatus.InPerson || a.PaymentStatus == PaymentStatus.Paid) && a.PaymentType == paymentType).AsEnumerable();
                            if (paymentList.Any())
                            {
                                paymentList = paymentList.Join(orderList, a => a.OrderId, b => b.OrderId, (first, second) => first).AsEnumerable();
                                var newOrderItemListPayment = paymentList.GroupBy(a => a.OrderId).Select(a => a.First()).ToList();

                                foreach (var item in newOrderItemListPayment)
                                {
                                    float price = item.Total;

                                    if (item.Currency != Currency.USD)
                                    {
                                        var currencyExchange = _entityHelper.CurrencyExchange(item.Currency, Currency.USD);
                                        if (currencyExchange != null)
                                            price = price * currencyExchange.Rate;
                                    }

                                    totalAmount += price;
                                }
                            }
                        }

                        if (currency != Currency.USD)
                        {
                            var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.USD);
                            if (currencyExchange != null)
                                amount = amount * currencyExchange.Rate;
                        }

                        if (paymentMethod.VerificationAmount <= amount + totalAmount)
                            needToVerification = true;
                    }
            }

            return needToVerification;
        }

        private void generateVariablePriceProductParameters(PaymentInformationViewModel model)
        {
            var productUser = model.PaymentProductList.FirstOrDefault();
            if (productUser != null)
            {
                var profitRange = _profitRangeService.GetById(productUser.ProfitRangeId);
                var profitRangHistory = _profitRangeHistoryService.GetAll().Where(a => a.ProfitRangeId == profitRange.Id).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                var orginalPrice = reduceProductUserPriceByProfitRange(profitRange, profitRangHistory.Rate, productUser.FinalPrice, model.Currency);
                orginalPrice = _entityHelper.ConvertFloatValueToTwoDigit(orginalPrice);
                orginalPrice = _entityHelper.ConvertFloatValueToTwoDigit(orginalPrice * productUser.CartCount);
                var productUserCurrency = _productUserService.GetById(productUser.Id).Currency;
                var currentProductUser = _productUserService.GetById(productUser.Id);

                model.ProductUserParameters = JsonConvert.DeserializeObject<List<ProductUserParametersViewModel>>(currentProductUser.ParametersValue);

                model.ProductUserParameters = model.ProductUserParameters.OrderBy(a => a.Index).ToList();

                calculatePriceProductParametersValue(model, profitRange, profitRangHistory.Rate, orginalPrice, productUserCurrency);
            }
        }

        private float reduceProductUserPriceByProfitRange(ProfitRange profitRange, float rate, float price, Currency currency)
        {
            float truePrice = 0;

            if (profitRange.ProfitRangeType == ProfitRangeType.AdditionalAmount)
            {
                if (profitRange.IsSum)
                {
                    if (profitRange.Currency != currency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(profitRange.Currency, currency);
                        if (currencyExchange != null)
                            truePrice = price - (rate * currencyExchange.Rate);
                    }
                    else
                        truePrice = price - rate;
                }
                else
                {

                    float orginalPrice = (price * 100) / (100 + rate);
                    truePrice = orginalPrice;
                }
            }

            return truePrice;
        }

        private void calculatePriceProductParametersValue(PaymentInformationViewModel model, ProfitRange profitRange, float rate, float price, Currency productCurrency)
        {
            foreach (var parametersItem in model.ProductUserParameters.Where(a => a.Items.Count() > 0))
            {
                if (parametersItem.Type == "DropdownList")
                {
                    var defaultItem = new ProductUserParametersItemsViewModel
                    {
                        Id = Guid.NewGuid(),
                        FinalValue = 0,
                        IsDefault = true,
                        IsSelectedByUser = false,
                        MinusPlus = "+",
                        Name = "Default",
                        PriceModifier = "",
                        SumPercentage = "$",
                        Text = PaymentPageResource.SelectItem,
                    };

                    parametersItem.Items.Insert(0, defaultItem);
                }

                else if (parametersItem.IsRequired == false && parametersItem.Type == "RadioButtons")
                {
                    var defaultItem = new ProductUserParametersItemsViewModel
                    {
                        Id = Guid.NewGuid(),
                        FinalValue = 0,
                        IsDefault = true,
                        IsSelectedByUser = false,
                        MinusPlus = "+",
                        Name = "Default",
                        PriceModifier = "",
                        SumPercentage = "$",
                        Text = PaymentPageResource.Default + " ( 0 " + model.Currency + " )",
                    };

                    parametersItem.Items.Insert(0, defaultItem);
                }

                foreach (var item in parametersItem.Items)
                {
                    if (!string.IsNullOrEmpty(item.PriceModifier))
                    {
                        var value = calculateParametersItemPriceModifierValue(item, profitRange, rate, price, model.Currency, productCurrency);
                        item.FinalValue = _entityHelper.ConvertFloatValueToTwoDigit(value);

                        item.Text = item.Name + " " + "( " + item.MinusPlus + item.FinalValue + " " + model.Currency + " )";
                    }
                }
            }
        }

        private float productUserParametersValue(List<ProductUserInLineGridViewModel> models, List<ProductUserParametersViewModel> productUserParameters, Currency newCurrency)
        {
            float additionalPrice = 0;

            if (models.Count() == 1)
            {
                var productUser = models.FirstOrDefault();
                if (productUser != null && productUser.ProductUserType == ProductUserType.VariablePriceProduct && productUserParameters.Count() > 0)
                {
                    var profitRange = _profitRangeService.GetById(productUser.ProfitRangeId);
                    var profitRangHistory = _profitRangeHistoryService.GetAll().Where(a => a.ProfitRangeId == profitRange.Id).OrderByDescending(a => a.CreatedDate).FirstOrDefault();
                    var orginalPrice = reduceProductUserPriceByProfitRange(profitRange, profitRangHistory.Rate, productUser.FinalPrice, newCurrency);
                    orginalPrice = _entityHelper.ConvertFloatValueToTwoDigit(orginalPrice);
                    orginalPrice = _entityHelper.ConvertFloatValueToTwoDigit(orginalPrice * productUser.CartCount);
                    var productUserCurrency = _productUserService.GetById(productUser.Id).Currency;
                    reCalculatePriceProductParametersValue(productUserParameters, profitRange, profitRangHistory.Rate, orginalPrice, newCurrency, productUserCurrency);

                    foreach (var parametersItem in productUserParameters.Where(a => a.Items.Count() > 0))
                    {
                        foreach (var item in parametersItem.Items)
                        {
                            if (item.IsSelectedByUser)
                            {
                                if (item.MinusPlus == "+")
                                    additionalPrice += item.FinalValue;
                                else
                                    additionalPrice -= item.FinalValue;
                            }
                        }
                    }
                }
            }

            return _entityHelper.ConvertFloatValueToTwoDigit(additionalPrice);
        }

        private void reCalculatePriceProductParametersValue(List<ProductUserParametersViewModel> productUserParameters, ProfitRange profitRange, float rate, float price, Currency currentCurrency, Currency productCurrency)
        {
            foreach (var parametersItem in productUserParameters.Where(a => a.Items.Count() > 0))
            {
                foreach (var item in parametersItem.Items)
                {
                    if (!string.IsNullOrEmpty(item.PriceModifier))
                    {
                        var value = calculateParametersItemPriceModifierValue(item, profitRange, rate, price, currentCurrency, productCurrency);
                        item.FinalValue = _entityHelper.ConvertFloatValueToTwoDigit(value);
                    }
                }
            }
        }

        private float calculateParametersItemPriceModifierValue(ProductUserParametersItemsViewModel item, ProfitRange profitRange, float rate, float price, Currency currentCurrency, Currency productCurrency)
        {
            float priceModifier;

            if (item.SumPercentage == "$")
            {
                if (productCurrency != currentCurrency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(productCurrency, currentCurrency);
                    if (currencyExchange != null)
                        priceModifier = float.Parse(item.PriceModifier) * currencyExchange.Rate;
                    else
                        priceModifier = float.Parse(item.PriceModifier);
                }
                else
                    priceModifier = float.Parse(item.PriceModifier);

                priceModifier = addParametersItemPriceModifierProfitRange(profitRange, rate, currentCurrency, priceModifier);
            }
            else
            {
                priceModifier = (float.Parse(item.PriceModifier) * price) / 100;

                priceModifier = addParametersItemPriceModifierProfitRange(profitRange, rate, currentCurrency, priceModifier);
            }

            return priceModifier;
        }

        private float addParametersItemPriceModifierProfitRange(ProfitRange profitRange, float rate, Currency currentCurrency, float priceModifier)
        {
            if (profitRange.ProfitRangeType == ProfitRangeType.AdditionalAmount)
            {
                if (profitRange.IsSum)
                {
                    if (profitRange.Currency != currentCurrency)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(profitRange.Currency, currentCurrency);
                        if (currencyExchange != null)
                            priceModifier = priceModifier + (rate * currencyExchange.Rate);
                    }
                    else
                        priceModifier = priceModifier + rate;
                }
                else
                    priceModifier = priceModifier + (priceModifier * rate) / 100;
            }

            return priceModifier;
        }

        private string setFastPayCart(List<ProductUserInLineGridViewModel> models, Currency currency)
        {
            var result = string.Empty;

            var cartModels = new List<FastPayCartViewModel>();

            foreach (var item in models)
            {
                float new_amount;

                if (currency != Currency.IQD)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.IQD);
                    if (currencyExchange != null)
                        new_amount = (float)(item.FinalPrice * currencyExchange.Rate);
                    else
                        new_amount = (float)item.FinalPrice;
                }
                else
                    new_amount = (float)item.FinalPrice;

                new_amount = _entityHelper.ConvertFloatValueToTwoDigit(new_amount);

                var productTitle = item.ProductEnglishTitle;

                productTitle = productTitle.Length > 10 ? productTitle.Substring(0, 10) + " ... " : productTitle + " ... ";

                var model = new FastPayCartViewModel
                {
                    name = productTitle,
                    qty = item.CartCount,
                    sub_total = Convert.ToInt32(new_amount),
                    unit_price = Convert.ToInt32(new_amount)
                };

                cartModels.Add(model);
            }

            result = JsonConvert.SerializeObject(cartModels, Formatting.None);

            return result;
        }

        private static bool checkProductUserParametersValidate(List<ProductUserParametersViewModel> productUserParameters, bool productUserParametersValidate)
        {
            foreach (var parametersItem in productUserParameters)
            {
                if (parametersItem.IsRequired && string.IsNullOrEmpty(parametersItem.EnteredValue))
                    productUserParametersValidate = false;
            }

            return productUserParametersValidate;
        }
        #endregion

        #region Coupon
        [HttpPost]
        public IActionResult CheckCouponCode(ProductUserInLineGridViewModel model, List<CheckUsedCouponItemViewModel> checkUsedCouponItems, Currency currency)
        {
            var productUser = _productUserService.GetAll().Include(a => a.Product).Where(a => a.Id == model.Id).FirstOrDefault();
            if (productUser.IsCanCouponGenerate == false)
                return Json(new { success = false, message = BaseResource.CouponInvalid });

            if (model.CouponCode != null)
            {
                var coupon = _couponService.GetAll().Include(a => a.CouponItems).Where(a => a.CouponCode.ToLower() == model.CouponCode.ToLower() && (a.ToDate > DateTime.Now || a.ToDate == null) && a.AmountOfUses > 0).FirstOrDefault();
                if (coupon != null)
                {
                    float finalAmount = 0;
                    bool isValid = false;
                    foreach (var couponItem in coupon.CouponItems)
                        checkCouponItems(model, coupon, ref finalAmount, ref isValid, couponItem, checkUsedCouponItems, currency);

                    if (isValid)
                    {
                        finalAmount = _entityHelper.ConvertFloatValueToTwoDigit(finalAmount);
                        return Json(new { success = true, finalAmount, model, checkUsedCouponItems, message = BaseResource.CouponSuccessfullyAplly });
                    }
                    else
                        return Json(new { success = false, message = BaseResource.CouponInvalid });
                }
                else
                    return Json(new { success = false, message = BaseResource.CouponInvalid });
            }
            else
                return Json(new { success = false, message = BaseResource.CouponInvalid });
        }

        private void checkCouponItems(ProductUserInLineGridViewModel model, Coupon coupon, ref float finalAmount, ref bool isValid, CouponItems couponItem, List<CheckUsedCouponItemViewModel> checkUsedCouponItems, Currency currency)
        {
            if (coupon.CouponType == CouponType.Discount)
            {
                int amountOfUses = coupon.AmountOfUses;
                int quantity = 0;
                if (amountOfUses > model.CartCount)
                    quantity = model.CartCount;
                else
                    quantity = amountOfUses;
                if (model.DiscountPrice == 0)
                    model.DiscountPrice = model.TotalPrice;

                bool otherCouponType = model.CouponOrderItems.Where(a => a.CouponType == CouponType.InPersonPayment).Any();
                if (otherCouponType)
                {
                    isValid = false;
                    return;
                }

                foreach (var couponOrderItems in model.CouponOrderItems)
                {
                    if (couponOrderItems.CouponItemId == couponItem.Id)
                    {
                        isValid = false;
                        return;
                    }
                }

                foreach (var usedCouponItem in checkUsedCouponItems)
                {
                    if (usedCouponItem.CouponItemId == couponItem.Id && usedCouponItem.AmountOfUses <= 0)
                    {
                        isValid = false;
                        return;
                    }
                    else if (usedCouponItem.CouponItemId == couponItem.Id && usedCouponItem.AmountOfUses > 0 && quantity > usedCouponItem.AmountOfUses)
                        quantity = (int)usedCouponItem.AmountOfUses;
                }

                if (couponItem.UserId == null || couponItem.UserId == Guid.Empty)
                {
                    var couponOrderItem = _couponOrderItemService.GetAll().Include(a => a.CouponItems.Coupon).Where(a => a.UserId == CurrentUser.UserId && a.CouponItemsId == couponItem.Id && a.CouponItems.Coupon.CouponType == CouponType.Discount);
                    if (couponOrderItem.Any())
                    {
                        int usesCount = 0;
                        foreach (var couponOrderItemCount in couponOrderItem)
                            usesCount += couponOrderItemCount.Quantity;

                        if (usesCount >= coupon.AmountOfUses)
                        {
                            isValid = false;
                            return;
                        }
                        else
                        {
                            var remainingQuantity = coupon.AmountOfUses - usesCount;

                            if (remainingQuantity <= quantity)
                                quantity = remainingQuantity;
                            else
                                quantity = model.CartCount;

                            reduceAmount(model, coupon, ref finalAmount, ref isValid, couponItem, quantity, checkUsedCouponItems, currency);
                        }
                    }
                    else
                    {
                        if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                        {
                            var creator = _userService.GetById(coupon.UserId);
                            if (creator.UserType == UserType.Admin)
                                reduceAmount(model, coupon, ref finalAmount, ref isValid, couponItem, quantity, checkUsedCouponItems, currency);
                            else
                            {
                                var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                if (productUserIds.Contains(model.Id))
                                    reduceAmount(model, coupon, ref finalAmount, ref isValid, couponItem, quantity, checkUsedCouponItems, currency);
                            }
                        }
                        else
                        {
                            if (couponItem.ProductUserId == model.Id)
                                reduceAmount(model, coupon, ref finalAmount, ref isValid, couponItem, quantity, checkUsedCouponItems, currency);
                        }
                    }
                }
                else
                {
                    var currentUser = _userService.GetById(CurrentUser.UserId);
                    if (couponItem.UserId == currentUser.Id)
                    {
                        if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                        {
                            var creator = _userService.GetById(coupon.UserId);
                            if (creator.UserType == UserType.Admin)
                                reduceAmount(model, coupon, ref finalAmount, ref isValid, couponItem, quantity, checkUsedCouponItems, currency);
                            else
                            {
                                var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                if (productUserIds.Contains(model.Id))
                                    reduceAmount(model, coupon, ref finalAmount, ref isValid, couponItem, quantity, checkUsedCouponItems, currency);
                            }
                        }
                        else
                        {
                            if (couponItem.ProductUserId == model.Id)
                                reduceAmount(model, coupon, ref finalAmount, ref isValid, couponItem, quantity, checkUsedCouponItems, currency);
                        }
                    }
                }
            }
            else if (coupon.CouponType == CouponType.InPersonPayment)
            {
                int quantity = model.CartCount;
                if (model.DiscountPrice == 0)
                    model.DiscountPrice = model.TotalPrice;

                bool otherCouponType = model.CouponOrderItems.Where(a => a.CouponType == CouponType.Discount).Any();
                if (otherCouponType)
                {
                    isValid = false;
                    return;
                }

                foreach (var couponOrderItems in model.CouponOrderItems)
                {
                    if (couponOrderItems.CouponItemId == couponItem.Id)
                    {
                        isValid = false;
                        return;
                    }
                }

                foreach (var usedCouponItem in checkUsedCouponItems)
                {
                    if (usedCouponItem.CouponItemId == couponItem.Id && usedCouponItem.AmountOfUses <= 0)
                    {
                        isValid = false;
                        return;
                    }
                }

                if (couponItem.ProductUserId == model.Id)
                    reduceAmount(model, coupon, ref finalAmount, ref isValid, couponItem, quantity, checkUsedCouponItems, currency);
            }
        }

        private void reduceAmount(ProductUserInLineGridViewModel model, Coupon coupon, ref float finalAmount, ref bool isValid, CouponItems couponItem, int quantity, List<CheckUsedCouponItemViewModel> checkUsedCouponItems, Currency currency)
        {
            if (coupon.IsSum)
            {
                float newRate = coupon.Rate;
                if (currency != coupon.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                    if (currencyExchange != null)
                        newRate = coupon.Rate * currencyExchange.Rate;
                }

                float totalPrice = 0;
                for (int i = 0; i < quantity; i++)
                {
                    float newFinalPrice = model.FinalPrice - newRate;
                    totalPrice += newFinalPrice;
                }

                addModelCouponOrderItem(model, couponItem, quantity, checkUsedCouponItems, coupon.AmountOfUses, coupon.CouponType);
                model.DiscountPrice = (model.DiscountPrice - (quantity * model.FinalPrice)) + totalPrice;
                finalAmount = model.DiscountPrice;
                isValid = true;
            }
            else if (coupon.IsPercentage)
            {
                float totalPrice = 0;
                for (int i = 0; i < quantity; i++)
                {
                    float newFinalPrice = model.FinalPrice - (model.FinalPrice * coupon.Rate) / 100;
                    totalPrice += newFinalPrice;
                }
                addModelCouponOrderItem(model, couponItem, quantity, checkUsedCouponItems, coupon.AmountOfUses, coupon.CouponType);
                model.DiscountPrice = (model.DiscountPrice - (quantity * model.FinalPrice)) + totalPrice;
                finalAmount = model.DiscountPrice;
                isValid = true;
            }

            model.FinalPrice = _entityHelper.ConvertFloatValueToTwoDigit(model.FinalPrice);
            model.DiscountPrice = _entityHelper.ConvertFloatValueToTwoDigit(model.DiscountPrice);
            finalAmount = _entityHelper.ConvertFloatValueToTwoDigit(finalAmount);
        }

        private static void addModelCouponOrderItem(ProductUserInLineGridViewModel model, CouponItems couponItem, int quantity, List<CheckUsedCouponItemViewModel> checkUsedCouponItems, int amountOfUses, CouponType couponType)
        {
            var couponOrderItem = new CouponOrderItemViewModel
            {
                CouponItemId = couponItem.Id,
                Quantity = quantity,
                CouponType = couponType
            };

            model.CouponOrderItems.Add(couponOrderItem);

            var usedCouponItem = new CheckUsedCouponItemViewModel()
            {
                CouponItemId = couponItem.Id,
                AmountOfUses = amountOfUses - quantity
            };

            checkUsedCouponItems.Add(usedCouponItem);
        }

        private void checkCartCouponCookie(CartViewModel model)
        {
            var allCouponCookieValue = getAllCouponCookieValue(model.CheckUser.IsLogin, model.CheckUser.UserName);

            if (!string.IsNullOrEmpty(allCouponCookieValue))
            {
                getAllUsedCoupon(allCouponCookieValue, model.CheckUsedCouponItems);

                if (model.CheckUsedCouponItems.Count() > 0)
                    model.HasCoupon = true;

                var couponItemList = _couponItemService.GetAll().Include(a => a.Coupon).AsEnumerable();

                foreach (var item in model.ProductCartList)
                {
                    var couponCookieValue = getCouponCookieValue(item.Code, model.CheckUser.IsLogin, model.CheckUser.UserName);
                    getCurrentProductUsedCoupon(couponCookieValue, item.CouponOrderItems);

                    if (item.CouponOrderItems.Count() > 0)
                    {
                        var currentCouponItem = couponItemList.Join(item.CouponOrderItems, a => a.Id, b => b.CouponItemId, (first, second) => first).AsEnumerable();

                        if (currentCouponItem.Any())
                        {
                            foreach (var couponItem in currentCouponItem)
                            {
                                item.CouponOrderItems.Remove(item.CouponOrderItems.Where(a => a.CouponItemId == couponItem.Id).FirstOrDefault());

                                if (couponItem.Coupon.CouponType == CouponType.Discount)
                                {
                                    int amountOfUses = couponItem.Coupon.AmountOfUses;
                                    int quantity = 0;
                                    if (amountOfUses > item.CartCount)
                                        quantity = item.CartCount;
                                    else
                                        quantity = amountOfUses;

                                    if (couponItem.UserId == null || couponItem.UserId == Guid.Empty)
                                    {
                                        if (model.CheckUser.IsLogin)
                                        {
                                            var couponOrderItem = _couponOrderItemService.GetAll().Include(a => a.CouponItems.Coupon).Where(a => a.UserId == CurrentUser.UserId && a.CouponItemsId == couponItem.Id && a.CouponItems.Coupon.CouponType == CouponType.Discount);
                                            if (couponOrderItem.Any())
                                            {
                                                int usesCount = 0;
                                                foreach (var couponOrderItemCount in couponOrderItem)
                                                    usesCount += couponOrderItemCount.Quantity;

                                                if (usesCount < amountOfUses)
                                                {
                                                    var remainingQuantity = amountOfUses - usesCount;

                                                    if (remainingQuantity <= quantity)
                                                        quantity = remainingQuantity;
                                                    else
                                                        quantity = item.CartCount;

                                                    item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                }
                                            }
                                            else
                                            {
                                                if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                                                {
                                                    var creator = _userService.GetById(couponItem.Coupon.UserId);
                                                    if (creator.UserType == UserType.Admin)
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                    else
                                                    {
                                                        var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                                        if (productUserIds.Contains(item.Id))
                                                            item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                    }
                                                }
                                                else
                                                {
                                                    if (couponItem.ProductUserId == item.Id)
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                                            {
                                                var creator = _userService.GetById(couponItem.Coupon.UserId);
                                                if (creator.UserType == UserType.Admin)
                                                    item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                else
                                                {
                                                    var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                                    if (productUserIds.Contains(item.Id))
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                }
                                            }
                                            else
                                            {
                                                if (couponItem.ProductUserId == item.Id)
                                                    item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (model.CheckUser.IsLogin)
                                        {
                                            if (couponItem.UserId == CurrentUser.UserId)
                                            {
                                                if (couponItem.ProductUserId == null || couponItem.ProductUserId == Guid.Empty)
                                                {
                                                    var creator = _userService.GetById(couponItem.Coupon.UserId);
                                                    if (creator.UserType == UserType.Admin)
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                    else
                                                    {
                                                        var productUserIds = _productUserService.GetAll().Where(a => a.UserId == creator.Id).Select(a => a.Id);
                                                        if (productUserIds.Contains(item.Id))
                                                            item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                    }
                                                }
                                                else
                                                {
                                                    if (couponItem.ProductUserId == item.Id)
                                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    int quantity = item.CartCount;

                                    if (couponItem.ProductUserId == item.Id)
                                        item.FinalPrice = reduceCartAmount(couponItem.Coupon, couponItem, item, quantity, item.Price, item.FinalPrice, model.CartCurrency);
                                }
                            }
                        }
                    }
                }
            }

            model.TotalPrice = calculateFinalPaymentPrice(model.ProductCartList, model.CartCurrency);

            model.SavePrice = _entityHelper.ConvertFloatValueToTwoDigit(model.SumPrice - model.TotalPrice);
        }

        private string getCouponCookieValue(int productUserCode, bool isLogined, string userName)
        {
            var couponCookieValue = string.Empty;

            if (isLogined)
            {
                var cookieName = userName + "_Coupon_" + productUserCode;

                couponCookieValue = GetCookiesValue(HttpContext, Encrypt(cookieName));
            }
            else
            {
                var cookieName = "GuestUser_Coupon_" + productUserCode;
                couponCookieValue = GetCookiesValue(HttpContext, Encrypt(cookieName));
            }

            return couponCookieValue;
        }

        private void getCurrentProductUsedCoupon(string couponCookieValue, List<CouponOrderItemViewModel> checkUsedCoupons)
        {
            if (!string.IsNullOrEmpty(couponCookieValue))
            {
                couponCookieValue = Decrypt(couponCookieValue, false);

                string[] couponValueSplited = couponCookieValue.Split('|');
                foreach (var item in couponValueSplited)
                {
                    string[] couponLevelOne = item.Split(',');
                    string[] couponLevelTwo = couponLevelOne[0].Split('_');

                    var usedCouponItemId = Guid.Parse(couponLevelTwo[1]);
                    var couponType = couponLevelOne[2];
                    var quantity = Convert.ToInt32(couponLevelOne[1]);

                    var checkUsedCoupon = new CouponOrderItemViewModel
                    {
                        CouponItemId = usedCouponItemId,
                        CouponType = couponType == "type0" ? CouponType.Discount : CouponType.InPersonPayment,
                        Quantity = quantity
                    };

                    checkUsedCoupons.Add(checkUsedCoupon);
                }
            }
        }

        private float reduceCartAmount(Coupon coupon, CouponItems couponItems, ProductDetailCartViewModel model, int quantity, float price, float finalPrice, Currency currency)
        {
            if (coupon.IsSum)
            {
                float newRate = coupon.Rate;
                if (currency != coupon.Currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                    if (currencyExchange != null)
                        newRate = coupon.Rate * currencyExchange.Rate;
                }

                float totalPrice = 0;

                for (int i = 0; i < quantity; i++)
                {
                    float newFinalPrice = price - newRate;
                    totalPrice += newFinalPrice;
                }

                finalPrice = (finalPrice - (quantity * price)) + totalPrice;
            }
            else if (coupon.IsPercentage)
            {
                float totalPrice = 0;

                for (int i = 0; i < quantity; i++)
                {
                    float newFinalPrice = price - (price * coupon.Rate) / 100;
                    totalPrice += newFinalPrice;
                }

                finalPrice = (finalPrice - (quantity * price)) + totalPrice;
            }

            model.CouponOrderItems.Remove(model.CouponOrderItems.Where(a => a.CouponItemId == couponItems.Id).FirstOrDefault());

            var usedCouponItem = new CouponOrderItemViewModel
            {
                CouponItemId = couponItems.Id,
                CouponType = coupon.CouponType,
                Quantity = quantity,
            };

            model.CouponOrderItems.Add(usedCouponItem);

            return finalPrice;
        }

        public float calculateFinalPaymentPrice(List<ProductDetailCartViewModel> models, Currency currency)
        {
            float totalPrice = 0;

            foreach (var item in models)
            {
                float price = 0;
                float finalPrice = 0;

                var productUser = _productUserService.GetById(item.Id);
                price = productUser.Price;

                if (productUser.Currency != currency)
                {
                    var currencyExchange = _entityHelper.CurrencyExchange(productUser.Currency, currency);
                    if (currencyExchange != null)
                        price = price * currencyExchange.Rate;
                }

                if (item.PriceDiscountId != null && item.PriceDiscountId != Guid.Empty)
                {
                    var priceDiscount = _priceDiscountService.GetById((Guid)item.PriceDiscountId);
                    price = price - (price * priceDiscount.Rate) / 100;
                }

                finalPrice = price * item.CartCount;

                if (item.CouponOrderItems.Count() > 0)
                {
                    foreach (var couponOrder in item.CouponOrderItems)
                    {
                        var couponId = _couponItemService.GetById(couponOrder.CouponItemId).CouponId;
                        var coupon = _couponService.GetById(couponId);

                        if (coupon.IsPercentage)
                            finalPrice = finalPrice - (price * (coupon.Rate * couponOrder.Quantity)) / 100;
                        else
                        {
                            if (currency != coupon.Currency)
                            {
                                var currencyExchange = _entityHelper.CurrencyExchange(coupon.Currency, currency);
                                if (currencyExchange != null)
                                {
                                    float newRate = coupon.Rate * currencyExchange.Rate;
                                    finalPrice = finalPrice - (newRate * couponOrder.Quantity);
                                }
                                else
                                    finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);

                            }
                            else
                                finalPrice = finalPrice - (coupon.Rate * couponOrder.Quantity);
                        }
                    }
                }

                totalPrice += finalPrice;
            }

            totalPrice = _entityHelper.ConvertFloatValueToTwoDigit(totalPrice);
            return totalPrice;
        }

        private void getAllUsedCoupon(string couponCookieValue, List<CheckUsedCouponItemViewModel> checkAllUsedCoupons)
        {
            if (!string.IsNullOrEmpty(couponCookieValue))
            {
                couponCookieValue = Decrypt(couponCookieValue, false);

                string[] couponValueSplited = couponCookieValue.Split('|');
                foreach (var item in couponValueSplited)
                {
                    string[] couponLevelOne = item.Split(',');

                    string[] couponLevelTwo = couponLevelOne[0].Split('_');
                    var amountOfUses = Convert.ToInt32(couponLevelOne[1]);

                    var usedCouponItemId = Guid.Parse(couponLevelTwo[1]);

                    var checkUsedCoupon = new CheckUsedCouponItemViewModel
                    {
                        AmountOfUses = amountOfUses,
                        CouponItemId = usedCouponItemId
                    };

                    checkAllUsedCoupons.Add(checkUsedCoupon);
                }
            }
        }

        private string getAllCouponCookieValue(bool isLogined, string userName)
        {
            var couponCookieValue = string.Empty;

            if (isLogined)
            {
                var cookieName = userName + "_AllCoupon";

                couponCookieValue = GetCookiesValue(HttpContext, Encrypt(cookieName));
            }
            else
            {
                var cookieName = "GuestUser_AllCoupon";
                couponCookieValue = GetCookiesValue(HttpContext, Encrypt(cookieName));
            }

            return couponCookieValue;
        }
        #endregion
    }
}