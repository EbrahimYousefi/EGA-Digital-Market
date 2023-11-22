using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Agrin2.Data;
using AutoMapper;
using DGS.Core.DomainModels.Chat;
using DGS.Core.DomainModels.Commudity;
using DGS.Core.DomainModels.Sale;
using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Balance;
using DGS.Core.Services.Chat;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Sale;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Email;
using DGS.UI.Areas.Admin.ViewModels.Sale;
using DGS.UI.Helper.APIHelper;
using DGS.UI.Helper.EmailHelper;
using DGS.UI.Helper.EntityHelper;
using DGS.UI.Helper.SecurityHelper;
using DGS.UI.Helper.ViewHelper;
using DGS.UI.Services.Payment;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Sale;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using Stripe.Checkout;

namespace DGS.UI.Controllers.Sale
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class TransactionController : BaseController
    {
        private IUserService _userService;
        private IOrderService _orderService;
        private IOrderItemService _orderItemService;
        private IOrderItemLogsService _orderItemLogsService;
        private IPaymentService _paymentService;
        private IProductService _productService;
        private IProductUserService _productUserService;
        private IProductUserPriceHistoryService _productUserPriceHistoryService;
        private IProductKeyService _productKeyService;
        private ICouponService _couponService;
        private ICouponItemService _couponItemService;
        private ICouponOrderItemService _couponOrderItemService;
        private IPriceDiscountService _priceDiscountService;
        private IWalletUserAccountService _walletUserAccountService;
        private IConversationService _conversationService;
        private IPaymentTokenService _paymentTokenService;
        private IPaymentsService _paymentsService;
        private IEmailSender _emailSender;
        private IViewRenderServices _viewRenderServices;
        private readonly IOptions<AppSettings> _settings;
        private IEntityHelper _entityHelper;
        private IProfitRangeHistoryService _profitRangeHistoryService;
        private IProfitRangeService _profitRangeService;
        private IUnitOfWork _uow;

        private static readonly Encoding encoding = Encoding.UTF8;

        public TransactionController(
            IUserService userService,
            IOrderService orderService,
            IOrderItemService orderItemService,
            IOrderItemLogsService orderItemLogsService,
            IPaymentService paymentService,
            IProductService productService,
            IProductUserService productUserService,
            IProductUserPriceHistoryService productUserPriceHistoryService,
            IProductKeyService productKeyService,
            ICouponService couponService,
            ICouponItemService couponItemService,
            ICouponOrderItemService couponOrderItemService,
            IPriceDiscountService priceDiscountService,
            IWalletUserAccountService walletUserAccountService,
            IConversationService conversationService,
            IPaymentTokenService paymentTokenService,
            IPaymentsService paymentsService,
            IEntityHelper entityHelper,
            IEmailSender emailSender,
            IViewRenderServices viewRenderServices,
            IOptions<AppSettings> settings,
            IProfitRangeHistoryService profitRangeHistoryService,
            IProfitRangeService profitRangeService,
            IUnitOfWork uow)
        {
            _userService = userService;
            _orderService = orderService;
            _orderItemService = orderItemService;
            _orderItemLogsService = orderItemLogsService;
            _paymentService = paymentService;
            _productService = productService;
            _productUserService = productUserService;
            _productUserPriceHistoryService = productUserPriceHistoryService;
            _productKeyService = productKeyService;
            _couponService = couponService;
            _couponItemService = couponItemService;
            _couponOrderItemService = couponOrderItemService;
            _priceDiscountService = priceDiscountService;
            _conversationService = conversationService;
            _paymentTokenService = paymentTokenService;
            _paymentsService = paymentsService;
            _walletUserAccountService = walletUserAccountService;
            _emailSender = emailSender;
            _viewRenderServices = viewRenderServices;
            _entityHelper = entityHelper;
            _settings = settings;
            _profitRangeHistoryService = profitRangeHistoryService;
            _profitRangeService = profitRangeService;
            _uow = uow;
        }

        #region FastPay
        [HttpGet]
        [EnableCors("CorsPolicy")]
        [Route("mxpbmUgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MTY4Njk3NDEsImV/generateFastPayUrl")]
        public string GenerateFastPayUrl(int orderid, float amount, string cart, Currency currency)
        {
            int new_amount;

            if (currency != Currency.IQD)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.IQD);
                if (currencyExchange != null)
                    new_amount = (int)(amount * currencyExchange.Rate);
                else
                    new_amount = (int)amount;
            }
            else
                new_amount = (int)amount;

            var fastPayCredentials = _settings.Value.FastPayCredentials;

            var client = new RestClient($"{fastPayCredentials.CredentialsServerInit}?store_id={fastPayCredentials.StoreID}&store_password={fastPayCredentials.StorePassword}&order_id={orderid}&bill_amount={new_amount}&currency=IQD&cart={cart}");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AlwaysMultipartFormData = true;

            try
            {
                IRestResponse response = client.Execute(request);

                //_emailSender.SendEmailAsync("ebrahimyousefimsc97@gmail.com", "Response FastPay", response.Content + "Order Id:" + orderid.ToString(), null);

                if (!string.IsNullOrEmpty(response.Content))
                {
                    var jsona = JsonConvert.DeserializeObject<FastPayPaymentResultViewModel>(response.Content);

                    if (jsona.code == "200" && !string.IsNullOrEmpty(jsona.data.redirect_uri))
                        return jsona.data.redirect_uri;
                    else
                        return null;
                }
                else
                    return null;
            }
            catch
            {
                return null;
            }
        }

        [HttpPost]
        [EnableCors("CorsPolicy")]
        [Route("kqdAVrAiPbp/ipn")]
        public async Task<IActionResult> IPN([FromBody] FastPayPaymentIPNViewModel model)
        {
            var contentType = Request.Headers["content-type"].ToString();

            var currentOrder = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == Convert.ToInt32(model.merchant_order_id)).FirstOrDefault();

            if (currentOrder != null && !currentOrder.IsConfirm)
            {
                var fastPayCredentials = _settings.Value.FastPayCredentials;

                var client = new RestClient($"{fastPayCredentials.CredentialsServerValidate}?store_id={fastPayCredentials.StoreID}&store_password={fastPayCredentials.StorePassword}&order_id={model.merchant_order_id}");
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
                            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == Convert.ToInt32(model.merchant_order_id)).FirstOrDefault();
                            if (order != null && !order.IsConfirm)
                            {
                                order.IsConfirm = true;

                                var payment = updatePayment(order, PaymentStatus.Paid);
                                getGeneralOrders(order, payment, "with_email");

                                var user = _userService.GetById(order.UserId);

                                if ((user.IsVerified && user.VerificationStatus == VerificationStatus.Accepted) || order.NeedToVerification == false)
                                    await addOrderConversationService(order.OrderItems, order.UserId);

                                _uow.Save();
                            }
                        }
                        else
                        {
                            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == Convert.ToInt32(model.merchant_order_id)).FirstOrDefault();
                            if (order != null && !order.IsConfirm)
                            {
                                order.IsConfirm = true;
                                var payment = updatePayment(order, PaymentStatus.Failed);
                                paymentFailedUpdateOrderItem(order);
                                _uow.Save();
                            }
                        }
                    }
                }
                catch
                {
                    return Ok();
                }
            }

            return Ok();
        }
        #endregion

        #region ZainCash
        [HttpGet]
        [EnableCors("CorsPolicy")]
        [Route("WxkZXIiLCJpYXQiOjE2MTQyMzgxMzIsImV4cCI6MTY0NTc3NDE/generateZaincashUrl")]
        public string GenerateZaincashUrl(int orderid, float amount, Currency currency)
        {
            float new_amount;
            if (currency != Currency.IQD)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.IQD);
                if (currencyExchange != null)
                    new_amount = (float)(amount * currencyExchange.Rate);
                else
                    new_amount = (float)amount;
            }
            else
                new_amount = (float)amount;

            new_amount = _entityHelper.ConvertFloatValueToTwoDigit(new_amount);

            Int32 iat = (Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
            Int32 exp = (Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds + 60 * 60 * 4;

            var zainCashCredentials = _settings.Value.ZainCashCredentials;

            string zainCashRedirectionUrl = zainCashCredentials.RedirectionUrl;
            var redirectUrl = $"{this.Request.Scheme}://{this.Request.Host}/{zainCashRedirectionUrl}";

            IDictionary<string, object> dataarray = new Dictionary<string, object>();
            dataarray.Add("amount", new_amount);
            dataarray.Add("serviceType", zainCashCredentials.ServiceType);
            dataarray.Add("msisdn", zainCashCredentials.Msisdn);
            dataarray.Add("orderId", orderid);
            dataarray.Add("redirectUrl", redirectUrl);
            dataarray.Add("iat", iat);
            dataarray.Add("exp", exp);

            string token = Jose.JWT.Encode(dataarray, System.Text.Encoding.ASCII.GetBytes(zainCashCredentials.Secret), Jose.JwsAlgorithm.HS256);

            var httpclient = new System.Net.WebClient();
            var data_to_post = new System.Collections.Specialized.NameValueCollection();
            data_to_post["token"] = token;
            data_to_post["merchantId"] = zainCashCredentials.MerchantId;
            data_to_post["lang"] = zainCashCredentials.Lang;
            httpclient.Headers.Add("Content-type", "application/x-www-form-urlencoded\r\n");

            string response = System.Text.Encoding.ASCII.GetString(httpclient.UploadValues("https://api.zaincash.iq/transaction/init", "POST", data_to_post));

            var jsona = JsonConvert.DeserializeObject<dynamic>(response);

            if (jsona.id != null)
                return "https://api.zaincash.iq/transaction/pay?id=" + (string)jsona.id;
            else
                return null;
        }
        #endregion

        #region WebMoney
        [HttpPost]
        [EnableCors("CorsPolicy")]
        [Route("kqdAVrsDRtUDkg/webmoneyresult")]
        public IActionResult WebMoneyResult([FromForm] WebMoneyMerchantFinalViewModel model)
        {
            var client = new RestClient("https://merchant.webmoney.ru/conf/xml/XMLTransGet.asp");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/plain");
            request.AddHeader("Cookie", "ASPSESSIONIDAGAADTDB=ONONHDBCLANOBBNCHIAFOPAA; ROUTEPATH=.1");
            request.AddParameter("text/plain", "<merchant.request>\r\n    <wmid>539569262840</wmid>\r\n    <lmi_payee_purse>Z782443993027</lmi_payee_purse>\r\n    <lmi_payment_no>1000024</lmi_payment_no>\r\n    <lmi_payment_no_type>2</lmi_payment_no_type>\r\n    <secret_key>FA09604F2CF04F5BB1B0E2DFF25C4678</secret_key>\r\n</merchant.request>", ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            return Ok();
        }

        [HttpGet]
        [EnableCors("CorsPolicy")]
        [Route("3MiOiJPbmxpbmUgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MTgyNTk0MzY/generateWebMoneyUrl")]
        public string GenerateWebMoneyUrl(int orderid, float amount, Currency currency)
        {
            float new_amount;
            if (currency != Currency.USD)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.USD);
                if (currencyExchange != null)
                    new_amount = (float)(amount * currencyExchange.Rate);
                else
                    new_amount = (float)amount;
            }
            else
                new_amount = (float)amount;

            new_amount = _entityHelper.ConvertFloatValueToTwoDigit(new_amount);

            var webMoneyCredentials = _settings.Value.WebMonyCredentials;
            var client = new RestClient("https://merchant.webmoney.ru/conf/xml/XMLTransSave.asp");
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "text/plain");
            request.AddParameter("text/plain", "" +
                "<merchant.request>\r\n" +
                "    <signtags>\r\n       " +
                $"       <wmid>{webMoneyCredentials.LIM_WMID}</wmid>\r\n       " +
                "       <validityperiodinhours>1</validityperiodinhours>\r\n" +
                $"       <secret_key>{webMoneyCredentials.LIM_SECRET_KEY}</secret_key>\r\n" +
                "    </signtags>\r\n" +
                "    <paymenttags>\r\n  " +
                $"       <lmi_payee_purse>{webMoneyCredentials.LMI_PAYEE_PURSE}</lmi_payee_purse>\r\n" +
                $"       <lmi_payment_no>{orderid}</lmi_payment_no>\r\n " +
                $"       <lmi_payment_amount>{new_amount}</lmi_payment_amount>\r\n " +
                $"       <lmi_success_url>{webMoneyCredentials.LMI_SUCCESS_URL}</lmi_success_url>\r\n " +
                $"       <lmi_fail_url>{webMoneyCredentials.LMI_FAIL_URL}</lmi_fail_url>\r\n  " +
                $"       <lmi_result_url>{webMoneyCredentials.LMI_RESULT_URL}</lmi_result_url>\r\n " +
                $"       <lmi_payment_desc>{webMoneyCredentials.LMI_PAYMENT_DESC}</lmi_payment_desc>\r\n " +
                $"       <lmi_sim_mode>{webMoneyCredentials.LMI_SIM_MODE}</lmi_sim_mode>\r\n " +
                $"       <lmi_fail_method>{webMoneyCredentials.LMI_FAIL_METHOD}</lmi_fail_method>\r\n " +
                $"       <lmi_success_method>{webMoneyCredentials.LMI_SUCCESS_METHOD}</lmi_success_method>\r\n" +
                "    </paymenttags>\r\n" +
                "</merchant.request>", ParameterType.RequestBody);

            try
            {
                IRestResponse response = client.Execute(request);

                XElement xmlroot = XElement.Parse(response.Content);

                string result = JsonConvert.SerializeObject(xmlroot);

                result = result.Replace("merchant.response", "merchantresponse");

                var jsona = JsonConvert.DeserializeObject<WebMoneyInitializeViewModel>(result);

                if (response.StatusCode == System.Net.HttpStatusCode.OK && (int)jsona.merchantresponse.retval == 0)
                    return "https://merchant.wmtransfer.com/lmi/payment.asp?gid=" + (string)jsona.merchantresponse.transtoken;
                else
                    return null;
            }
            catch
            {
                return null;
            }
        }
        #endregion

        #region Yana
        [HttpGet]
        [EnableCors("CorsPolicy")]
        [Route("eGFtcGxlLmNvbSIsIkdpdmVuTmFtZSI6IkpvaG5ueSIsIlh2NrZXQiLCJF/generateYanaUrl")]
        public string GenerateYanaUrl(int orderid, float amount, Currency currency)
        {
            float new_amount;
            string cur;
            if (currency == Currency.USD)
            {
                cur = "840";
                new_amount = amount;
            }
            else if (currency == Currency.IQD)
            {
                cur = "368";
                new_amount = amount;
            }
            else
            {
                cur = "840";
                var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.USD);
                if (currencyExchange != null)
                    new_amount = (float)(amount * currencyExchange.Rate);
                else
                    new_amount = (float)amount;
            }

            var yanaCredentials = _settings.Value.YanaCredentials;

            var textToHash = $"{yanaCredentials.AuthenticationToken}{new_amount}{cur}{yanaCredentials.MerchantId}{yanaCredentials.RedirectUrl}{yanaCredentials.Serial}{yanaCredentials.TerminalId}{orderid}";

            CryptographyHelper cryptography = new CryptographyHelper();
            var secureHash = cryptography.ComputeSha256Hash(textToHash);

            var url = $"{yanaCredentials.CredentialsServerPay}?mid={yanaCredentials.MerchantId}&tid={yanaCredentials.TerminalId}&TransactionID={orderid}&amt={new_amount}&cur={cur}&serial={yanaCredentials.Serial}&redirectUrl={yanaCredentials.RedirectUrl}&secureHash={secureHash}";

            return url;
        }

        [HttpGet]
        [EnableCors("CorsPolicy")]
        [Route("mtiOiJPbmxpbmUgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MjEwNjA2MDUsImV4c/yanaInquiryPayment")]
        public string YanaInquiryPayment(string orderid)
        {
            var yanaCredentials = _settings.Value.YanaCredentials;

            var textToHash = $"{yanaCredentials.AuthenticationToken}{4}{yanaCredentials.MerchantId}{orderid}{yanaCredentials.Serial}{yanaCredentials.TerminalId}";

            CryptographyHelper cryptography = new CryptographyHelper();
            var secureHash = cryptography.ComputeSha256Hash(textToHash);

            var model = new YanaInquiryRequestViewModel
            {
                TID = yanaCredentials.TerminalId,
                MID = yanaCredentials.MerchantId,
                AcquirerID = "4",
                Serial = yanaCredentials.Serial,
                OriginalTransactionID = orderid,
                SecureHash = secureHash
            };

            var requestModel = JsonConvert.SerializeObject(model);

            var client = new RestClient(yanaCredentials.InquiryPaymentServer);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", "ASP.NET_SessionId=jpqoa5l5pebtdijmlncknw4m; cookiesession1=39E8CCB4GMDCXOIOGKL3UDIOD90M4A44");
            request.AddParameter("application/json", requestModel, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            return response.Content;
        }
        #endregion

        #region Stripe
        [HttpGet]
        [Route("mUgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MjExNzEzMDEsImV4cCI6MTY1MjcwNzMwMS/generateStripeSessionId")]
        public string GenerateStripeSessionId(int orderid, float amount, Currency currency)
        {
            float new_amount;

            if (currency != Currency.USD)
            {
                var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.USD);
                if (currencyExchange != null)
                    new_amount = (float)(amount * currencyExchange.Rate);
                else
                    new_amount = (float)amount;
            }
            else
                new_amount = amount;

            var id = CryptographyHelper.Encrypt(orderid.ToString());

            var successUrl = $"{this.Request.Scheme}://{this.Request.Host}/{"Payment"}/{"StripeSuccess"}?{"id="}{id}";

            var cancelUrl = $"{this.Request.Scheme}://{this.Request.Host}/{"Payment"}/{"StripeCancel"}?{"id="}{id}";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string>
                {
                    "card",
                },
                LineItems = new List<SessionLineItemOptions>
                {
                  new SessionLineItemOptions
                  {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                      UnitAmountDecimal = (decimal)new_amount * 100,
                      Currency = "USD",
                      ProductData = new SessionLineItemPriceDataProductDataOptions
                      {
                        Name = "EGA Digital Market",
                      },
                    },
                    Quantity = 1,
                    Description = "EGA Digital Market",
                  },
                },
                Metadata = new Dictionary<string, string>
                {
                    { "OrderId", orderid.ToString() },
                },
                Mode = "payment",
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl,

            };

            var service = new SessionService();
            Session session = service.Create(options);
            return session.Id;
        }
        #endregion

        #region Wallet
        [HttpGet]
        [EnableCors("CorsPolicy")]
        [Route("4We6IW91k9yQgytnSMERZB4EgTd04ltom38Zsi98VR4NQwdp/walletSuccessPayment")]
        public async Task<string> WalletSuccessPayment(int orderid, float amount, Currency currency)
        {
            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == orderid).FirstOrDefault();
            if (order != null)
            {
                if (!order.IsConfirm)
                {
                    var totalPayed = amount;

                    var walletUserAccount = _walletUserAccountService.GetAll().Where(a => a.UserId == order.UserId).FirstOrDefault();

                    if (currency != Currency.USD)
                    {
                        var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.USD);
                        if (currencyExchange != null)
                            totalPayed = totalPayed * currencyExchange.Rate;
                    }

                    if (walletUserAccount != null && walletUserAccount.CurrentAmount >= totalPayed)
                    {
                        walletUserAccount.CurrentAmount = walletUserAccount.CurrentAmount - totalPayed;

                        order.IsConfirm = true;
                        var payment = updatePayment(order, PaymentStatus.Paid);
                        getGeneralOrders(order, payment);

                        var user = _userService.GetById(order.UserId);

                        if ((user.IsVerified && user.VerificationStatus == VerificationStatus.Accepted) || order.NeedToVerification == false)
                            await addOrderConversationService(order.OrderItems, order.UserId);

                        _uow.Save();

                        return "success";
                    }
                    else
                    {
                        order.IsConfirm = true;

                        var payment = updatePayment(order, PaymentStatus.Failed);
                        paymentFailedUpdateOrderItem(order);
                        _uow.Save();

                        return "failed";
                    }
                }
                else
                    return "confirmed";
            }
            else
                return "not valid";
        }
        #endregion

        #region QI
        [HttpGet]
        [EnableCors("CorsPolicy")]
        [Route("VzZSIsImV4cCI6MTYzMzc2NzQ1MCwiaWF0IjoxNjMzNzY3NDUwfQ/generateQIUrl")]
        public string GenerateQIUrl(int orderid, float amount, Guid userId, Currency currency)
        {
            float new_amount;
            var cur = string.Empty;

            if (currency == Currency.IQD)
            {
                cur = "IQD";
                new_amount = amount;
            }
            else
            {
                cur = "IQD";

                var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.IQD);
                if (currencyExchange != null)
                    new_amount = (float)(amount * currencyExchange.Rate);
                else
                    new_amount = (float)amount;
            }

            new_amount = _entityHelper.ConvertFloatValueToTwoDigit(new_amount);

            var qiCredentials = _settings.Value.QICredentials;

            string qiSuccessUrl = qiCredentials.SuccessUrl;
            var successUrl = $"{this.Request.Scheme}://{this.Request.Host}/{qiSuccessUrl}";

            var token = generateJWTToken(new_amount, orderid, userId, "qisuccess");

            var paymentToken = _paymentTokenService.GetToken(token);

            while (paymentToken != null)
            {
                token = generateJWTToken(new_amount, orderid, userId, "qisuccess");
                paymentToken = _paymentTokenService.GetToken(token);
            }

            addPaymentToken(token);

            successUrl = successUrl + "?token=" + token;

            string qiFailUrl = qiCredentials.FailUrl;
            var failUrl = $"{this.Request.Scheme}://{this.Request.Host}/{qiFailUrl}";

            string qiCancelUrl = qiCredentials.CancelUrl;
            var cancelUrl = $"{this.Request.Scheme}://{this.Request.Host}/{qiCancelUrl}";

            var client = new RestClient(qiCredentials.CredentialsServerInit);
            client.Timeout = -1;
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization", qiCredentials.Token);
            request.AddHeader("Content-Type", "application/json");
            var body = @"{" + "\n" +
            @"    ""order"":{" + "\n" +
            @$"        ""amount"": {new_amount}, " + "\n" +
            @$"        ""currency"":""{cur}""," + "\n" +
            @$"        ""orderId"": ""{orderid}""" + "\n" +
            @"    }," + "\n" +
            @$"    ""timestamp"":""{DateTime.Now.ToLocalTime().ToString("yyyy-MM-ddTHH:mm:ss")}"", " + "\n" +
            @$"    ""successUrl"": ""{successUrl}""," + "\n" +
            @$"    ""failureUrl"": ""{failUrl}""," + "\n" +
            @$"    ""cancelUrl"": ""{cancelUrl}""" + "\n" +
            @"}";

            request.AddParameter("application/json", body, ParameterType.RequestBody);

            try
            {
                IRestResponse response = client.Execute(request);

                var model = JsonConvert.DeserializeObject<QIPaymentResultViewModel>(response.Content);
                if (model.success == true && model.message == "Done successfully")
                {
                    var result = model.data.link + "?egadm_Qi_TransactionId=" + model.data.transactionId;
                    _uow.Save();

                    return result;
                }
                else
                    return null;
            }
            catch
            {
                return null;
            }
        }

        [HttpGet]
        [EnableCors("CorsPolicy")]
        [Route("nYxroWmAOi0wHVsxQGKelyenaLovTkmMLjT830D9MRTwPeqIk/QIValidate")]
        public string validateQI(string orderid, string transactionId)
        {
            var qiCredentials = _settings.Value.QICredentials;

            var client = new RestClient(qiCredentials.CredentialsServerValidate + $"/{transactionId}/{orderid}");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            request.AddHeader("Authorization", qiCredentials.Token);
            IRestResponse response = client.Execute(request);

            var model = JsonConvert.DeserializeObject<QIPaymentResultViewModel>(response.Content);
            if (model.success == true && model.message.Contains("Done successfully.") && model.data != null)
            {
                if (model.data.QIGatewayResponse == "SUCCESS" && model.data.responseExplanation == "Approved")
                    return "success";
                else
                    return "failed";
            }
            else
                return "failed";

        }

        [EnableCors("CorsPolicy")]
        [Route("c3N1ZXIiLCJVc2VybmFtZSI6IkphdmFJblVzZSIsImV4cCI6MTY0NDU2ODI4/QICallBack")]
        public async Task<IActionResult> QICallBack(string token, string CartID, string auth_status)
        {
            string[] splitToken = token.Split("?authToken=");

            token = splitToken[0];
            string authToken = splitToken[1];

            var paymentToken = _paymentTokenService.GetToken(token);

            if (paymentToken != null && paymentToken.IsUsed == false && paymentToken.CreatedDate.AddHours(1) >= DateTime.Now.ToLocalTime())
            {
                paymentToken.IsUsed = true;
                _uow.Save();

                var jwtSecret = _settings.Value.JWTSecret;

                var jsona_res = JsonConvert.DeserializeObject<dynamic>(Jose.JWT.Decode(token, Encoding.ASCII.GetBytes(jwtSecret.Secret)));

                int orderNo = Convert.ToInt32(jsona_res.orderId);

                var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == orderNo).FirstOrDefault();

                if (order != null && order.OrderNo == orderNo && !order.IsConfirm)
                {
                    string apiAddress = _settings.Value.TransactionAddress.APIAddress;
                    var baseUri = $"{this.Request.Scheme}://{this.Request.Host}/{apiAddress}";

                    var apiUrl = APIHelper.GetQIValidateInputAddress(baseUri, order.OrderNo.ToString(), order.TransactionId);

                    var result = _paymentsService.QIGetAsync<string>(apiUrl);

                    if (result.Result == "success")
                    {
                        order.IsConfirm = true;

                        var payment = updatePayment(order, PaymentStatus.Paid);
                        getGeneralOrders(order, payment);

                        var user = _userService.GetById(order.UserId);

                        if ((user.IsVerified && user.VerificationStatus == VerificationStatus.Accepted) || order.NeedToVerification == false)
                            await addOrderConversationService(order.OrderItems, order.UserId);

                        ExpirCookie(HttpContext, user.UserName);
                        ExpirCookie(HttpContext, "privateProductCookie");

                        var newToken = generateJWTToken(0, order.OrderNo, order.UserId, "qisuccess");

                        var newPaymentToken = _paymentTokenService.GetToken(newToken);

                        while (newPaymentToken != null)
                        {
                            newToken = generateJWTToken(0, order.OrderNo, order.UserId, "qisuccess");
                            newPaymentToken = _paymentTokenService.GetToken(newToken);
                        }

                        addPaymentToken(newToken);

                        _uow.Save();

                        return Redirect($"/Payment/QISuccess?token={newToken}");
                    }
                    else
                        return Redirect($"/Payment/QIFail?authToken={authToken}&CartID={order.OrderNo}&auth_status=2");
                }
                else
                    return Redirect($"/Payment/QIFail?authToken={null}&CartID={null}&auth_status={null}");
            }
            else
                return Redirect($"/Payment/QIFail?authToken={null}&CartID={null}&auth_status={null}");
        }
        #endregion

        #region Crypto
        [HttpGet]
        [EnableCors("CorsPolicy")]
        [Route("zZSIsImV4cCI6MTY0MTg0Njg2MCwiaWF0IjoxNjQxODQ2ODYwfQ/generateCryptoUrl")]
        public string GenerateCryptoUrl(int orderid, float amount, Guid userId, string email, Currency currency, string currency2)
        {
            float new_amount;
            string post_data = "";

            if (currency == Currency.USD)
                new_amount = amount;
            else
            {
                var currencyExchange = _entityHelper.CurrencyExchange(currency, Currency.USD);
                if (currencyExchange != null)
                    new_amount = (float)(amount * currencyExchange.Rate);
                else
                    new_amount = (float)amount;
            }

            var cryptoCredentials = _settings.Value.CryptoCredentials;

            if (currency2 == "USDC" || currency2 == "USDT.ERC20")
                new_amount = new_amount + cryptoCredentials.EthereumFee;
            else if (currency2 == "USDC.TRC20" || currency2 == "USDT.TRC20")
                new_amount = new_amount + cryptoCredentials.TeronFee;

            new_amount = _entityHelper.ConvertFloatValueToTwoDigit(new_amount);

            var parms = new SortedList<string, string>();

            if (parms == null)
                parms = new SortedList<string, string>();

            parms["version"] = "1";
            parms["amount"] = new_amount.ToString();
            parms["key"] = cryptoCredentials.PublicKey;
            parms["cmd"] = "create_transaction";
            parms["currency1"] = "USDT.TRC20";
            parms["currency2"] = currency2;
            parms["buyer_email"] = email;
            parms["invoice"] = orderid.ToString();

            foreach (KeyValuePair<string, string> parm in parms)
            {
                if (post_data.Length > 0)
                    post_data += "&";

                post_data += parm.Key + "=" + Uri.EscapeDataString(parm.Value);
            }

            byte[] keyBytes = encoding.GetBytes(cryptoCredentials.PrivateKey);
            byte[] postBytes = encoding.GetBytes(post_data);
            var hmacsha512 = new System.Security.Cryptography.HMACSHA512(keyBytes);
            string hmac = BitConverter.ToString(hmacsha512.ComputeHash(postBytes)).Replace("-", string.Empty);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            WebClient cl = new WebClient();
            cl.Headers.Add("Content-Type", "application/x-www-form-urlencoded");
            cl.Headers.Add("HMAC", hmac);
            cl.Encoding = encoding;

            try
            {
                string resp = cl.UploadString("https://www.coinpayments.net/api.php", post_data);

                var model = JsonConvert.DeserializeObject<CryptoPaymentResultViewModel>(resp);
                if (model.error == "ok")
                {
                    var result = model.result.checkout_url + "?egadm_Crypto_TransactionId=" + model.result.txn_id;
                    _uow.Save();

                    return result;
                }
                else
                    return null;
            }
            catch (WebException)
            {
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        [HttpPost]
        [EnableCors("CorsPolicy")]
        [Route("c3N1ZXIiOiJJc3N1ZXIiLCJVc2VybmFtZSI6Ikphdm/cryptoResult")]
        public async Task<IActionResult> CryptoResult([FromForm] CryptoPaymentIPNResultViewModel model)
        {
            if (model.status_text == "Complete" || model.status == "100")
            {
                var cryptoCredentials = _settings.Value.CryptoCredentials;

                if (model.merchant == cryptoCredentials.MerchantID)
                {
                    string hmacHeader = Request.Headers["hmac"].ToString().Trim();

                    if (!string.IsNullOrEmpty(hmacHeader))
                    {
                        string post_data = "";

                        var parms = new SortedList<string, string>();

                        parms["amount1"] = model.amount1;
                        parms["amount2"] = model.amount2;
                        parms["buyer_name"] = model.buyer_name;
                        parms["currency1"] = model.currency1;
                        parms["currency2"] = model.currency2;
                        parms["email"] = model.email;
                        parms["fee"] = model.fee;
                        parms["invoice"] = model.invoice;
                        parms["ipn_id"] = model.ipn_id;
                        parms["ipn_mode"] = model.ipn_mode;
                        parms["ipn_type"] = model.ipn_type;
                        parms["ipn_version"] = model.ipn_version;
                        parms["merchant"] = model.merchant;
                        parms["net"] = model.net;
                        parms["received_amount"] = model.received_amount;
                        parms["received_confirms"] = model.received_confirms;
                        parms["status"] = model.status;
                        parms["status_text"] = model.status_text;
                        parms["txn_id"] = model.txn_id;

                        foreach (KeyValuePair<string, string> parm in parms)
                        {
                            if (post_data.Length > 0)
                                post_data += "&";

                            post_data += parm.Key + "=" + Uri.EscapeDataString(parm.Value);
                        }

                        post_data = post_data.Replace("%20", "+");
                        byte[] keyBytes = encoding.GetBytes(cryptoCredentials.Secret);
                        byte[] postBytes = encoding.GetBytes(post_data);
                        var hmacsha512 = new System.Security.Cryptography.HMACSHA512(keyBytes);
                        string hmac = BitConverter.ToString(hmacsha512.ComputeHash(postBytes)).Replace("-", string.Empty);

                        if (hmac.Trim().ToLower() == hmacHeader.Trim().ToLower())
                        {
                            int orderNo = Convert.ToInt32(model.invoice);

                            var order = _orderService.GetAll().Include(a => a.OrderItems).Include(a => a.User).Where(a => a.OrderNo == orderNo).FirstOrDefault();

                            if (order != null && order.OrderNo == orderNo && !order.IsConfirm)
                            {
                                order.IsConfirm = true;
                                var payment = updatePayment(order, PaymentStatus.Paid);
                                getGeneralOrders(order, payment, "with_email");

                                var user = _userService.GetById(order.UserId);

                                if ((user.IsVerified && user.VerificationStatus == VerificationStatus.Accepted) || order.NeedToVerification == false)
                                    await addOrderConversationService(order.OrderItems, order.UserId);

                                _uow.Save();

                                return Ok();
                            }
                        }
                    }
                }
            }

            return NoContent();
        }
        #endregion

        #region Update Payment
        [HttpPost]
        [Route("e5YTc1MzY2NWFhMCIsImlhdCI6MTYxODc0ODQzM/updatewaitingpayment")]
        public IActionResult UpdateWaitingPayment(string secretKey)
        {
            var model = new UpdateWaitingPaymentViewModel();
            var waitingPaymentSecretKey = _settings.Value.WaitingPaymentAPIKey.SecretKey;
            if (waitingPaymentSecretKey == secretKey)
            {
                model.StatusCode = HttpStatusCode.OK;
                model.Status = "Success";
                updateWaitingOrderItem();
                checkPreOrderProduct();
                //await checkConversationOrder();
                var result = JsonConvert.SerializeObject(model);
                _uow.Save();
                updateProductUserStock();
                return Ok(result);
            }
            else
            {
                model.StatusCode = HttpStatusCode.BadRequest;
                model.Status = "Failed";
                var result = JsonConvert.SerializeObject(model);
                return Ok(result);
            }
        }

        private async Task checkConversationOrder()
        {
            var orderItemList = _orderItemService.GetAll().Include(a => a.Order).Where(a => a.OrderStatus == OrderStatus.Paid || a.OrderStatus == OrderStatus.InPerson).AsQueryable();
            if (orderItemList.Any())
            {
                foreach (var orderItem in orderItemList)
                {
                    var existConversation = _conversationService.GetAll().Where(a => a.OrderItemId == orderItem.Id).FirstOrDefault();

                    if (existConversation == null)
                    {
                        var user = _userService.GetById(orderItem.Order.UserId);

                        if ((user.IsVerified && user.VerificationStatus == VerificationStatus.Accepted) || orderItem.Order.NeedToVerification == false)
                        {
                            var code = await setConversationCode();

                            var newConversation = new Conversation
                            {
                                Id = Guid.NewGuid(),
                                CreatorId = user.Id,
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
        }

        private void updateWaitingOrderItem()
        {
            var orderItemList = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.Waiting && a.CreatedDate.AddHours(1) <= DateTime.UtcNow).ToList();

            if (orderItemList.Count() > 0)
            {
                var paymentList = _paymentService.GetAll().Where(a => a.PaymentStatus == PaymentStatus.Waiting).ToList();
                paymentList = paymentList.Join(orderItemList, a => a.OrderId, b => b.OrderId, (first, second) => first).ToList();
                paymentList = paymentList.Select(c => { c.PaymentStatus = PaymentStatus.Failed; return c; }).ToList();

                var productKeyList = _productKeyService.GetAll().Where(a => a.IsExpired == true).ToList();
                productKeyList = productKeyList.Join(orderItemList, a => a.Id, b => b.ProductKeyId, (first, second) => first).ToList();
                productKeyList = productKeyList.Select(c => { c.IsExpired = false; return c; }).ToList();

                orderItemList = orderItemList.Select(c => { c.OrderStatus = OrderStatus.Failed; return c; }).ToList();
                orderItemList = orderItemList.Where(a => a.ProductKeyId != null && a.ProductKeyId != Guid.Empty).Select(c => { c.ProductKeyId = null; return c; }).ToList();

                var couponOrderItemList = _couponOrderItemService.GetAll().AsEnumerable();
                couponOrderItemList = couponOrderItemList.Join(orderItemList, a => a.OrderItemId, b => b.Id, (first, second) => first).AsEnumerable();
                if (couponOrderItemList.Any())
                    foreach (var couponOrderItem in couponOrderItemList)
                        _couponOrderItemService.Delete(couponOrderItem);

                var productUserList = _productUserService.GetAll();

                foreach (var orderItem in orderItemList)
                {
                    var productUser = productUserList.Where(a => a.Id == orderItem.ProductUserId).FirstOrDefault();
                    productUser.Stock = productUser.Stock + orderItem.Quantity;
                }
            }
        }

        private void updateProductUserStock()
        {
            var productUserList = _productUserService.GetAll();

            foreach (var item in productUserList)
            {
                var currentProductKeyList = _productKeyService.GetAll().Where(a => a.ProductUserId == item.Id);
                if (currentProductKeyList.Any())
                {
                    var keyCount = currentProductKeyList.Where(a => a.IsExpired == false).Count();
                    item.Stock = keyCount;
                }
            }

            _uow.Save();
        }

        private void checkPreOrderProduct()
        {
            if (DateTime.Now.Hour == 12)
            {
                var preOrderProductList = _productService.GetAll().Where(a => a.IsPreorder == true && a.ReleaseDate < DateTime.Now && a.IsDeleted == false).AsEnumerable();
                if (preOrderProductList.Any())
                {
                    var productUserList = _productUserService.GetAll().Where(a => a.CurrentStatus == Status.Accepted).AsEnumerable();

                    productUserList = productUserList.Join(preOrderProductList, a => a.ProductId, b => b.Id, (first, second) => first).AsEnumerable();
                    if (productUserList.Any())
                    {
                        var orderItemList = _orderItemService.GetAll().Where(a => a.OrderStatus == OrderStatus.Paid && (a.ProductKeyId == null || a.ProductKeyId == Guid.Empty)).AsEnumerable();
                        if (orderItemList.Any())
                        {
                            var mustBeAddeKeyProuct = orderItemList.Join(productUserList, a => a.ProductUserId, b => b.Id, (first, second) => second).AsEnumerable();
                            if (mustBeAddeKeyProuct.Any())
                            {
                                var mustBeAddeKeyProductListDistinct = mustBeAddeKeyProuct.GroupBy(g => g.Id).Select(g => g.First()).ToList();
                                if (mustBeAddeKeyProductListDistinct.Count() > 0)
                                {
                                    foreach (var productItem in mustBeAddeKeyProductListDistinct)
                                    {
                                        var sellerUser = _userService.GetById(productItem.UserId);

                                        if (sellerUser != null && sellerUser.IsSuspended == false)
                                            setReleasePreOrderProductEmail(productItem, sellerUser);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void setReleasePreOrderProductEmail(ProductUser productItem, Core.DomainModels.Setting.User sellerUser)
        {
            var callBackUrl = Url.Action("SellerIndex", "ProductUser", values: new { Area = "Admin" }, protocol: Request.Scheme);

            var model = new OutOfStockEmailViewModel
            {
                SellerEmail = sellerUser.Email,
                SellerName = sellerUser.EnglishName,
                PageLink = callBackUrl,
            };

            var product = _productService.GetById(productItem.ProductId);

            var productModel = new GeneralOrderViewModel
            {
                Title = product.EnglishTitle,
                Price = productItem.Price,
                Currency = productItem.Currency
            };

            model.ProductList.Add(productModel);

            sendReleasePreOrderProductEmail(model);
        }

        private void sendReleasePreOrderProductEmail(OutOfStockEmailViewModel model)
        {
            var viewHtml = _viewRenderServices.RenderToStringAsync("ReleasePreOrderProductEmail", model);
            _emailSender.SendEmailAsync(model.SellerEmail, "Reminder", viewHtml.Result, null);
        }
        #endregion

        #region Other Function
        private Payment updatePayment(Order order, PaymentStatus paymentStatus)
        {
            var payment = _paymentService.GetAll().Where(a => a.OrderId == order.Id).FirstOrDefault();
            if (payment != null)
                payment.PaymentStatus = paymentStatus;

            if (paymentStatus == PaymentStatus.InPerson || paymentStatus == PaymentStatus.Paid)
                payment.ConfirmDate = DateTime.UtcNow;

            return payment;
        }

        private void getGeneralOrders(Order order, Payment payment, string mode = "without_email")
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

            orderItemList = orderItemList.Select(c => { c.OrderStatus = OrderStatus.Paid; return c; }).ToList();

            var generalModel = Mapper.Map<List<GeneralOrderViewModel>>(orderItemTemp1);

            calculationGeneralOrdersPrice(generalModel, order, payment);

            if (mode.Equals("with_email"))
            {
                generalModel = generalModel.Select(c => { c.Currency = payment.Currency; return c; }).ToList();

                _entityHelper.SendFinalPayEmail(order, payment, generalModel, HttpContext);
            }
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

                finalPrice = price;

                if (orderItem.PriceDiscountId != null && orderItem.PriceDiscountId != Guid.Empty)
                {
                    var priceDiscountRate = _priceDiscountService.GetById(orderItem.PriceDiscountId).Rate;
                    finalPrice = finalPrice - (finalPrice * priceDiscountRate) / 100;
                }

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
                                    finalPrice = finalPrice - (finalPrice * (coupon.Coupon.Rate * coupon.Quantity)) / 100;
                                else
                                {
                                    float cashDeliveryAmount = price * (coupon.Coupon.Rate) / 100;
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

                orderItem.Price = price;
                orderItem.FinalPrice = finalPrice;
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

        private void generateMugglePayUrlToken(int orderid, Guid userId, float new_amount, out string cancelToken, out string successToken)
        {
            cancelToken = string.Empty;
            cancelToken = generateJWTToken(new_amount, orderid, userId, "mugglepaycancel");
            var canclePaymentToken = _paymentTokenService.GetToken(cancelToken);
            while (canclePaymentToken != null)
                cancelToken = generateJWTToken(new_amount, orderid, userId, "mugglepaycancel");
            addPaymentToken(cancelToken);

            successToken = string.Empty;
            successToken = generateJWTToken(new_amount, orderid, userId, "mugglepaysuccess");
            var successPaymentToken = _paymentTokenService.GetToken(successToken);
            while (successPaymentToken != null)
                successToken = generateJWTToken(new_amount, orderid, userId, "mugglepaycancel");
            addPaymentToken(successToken);

            _uow.Save();
        }

        private string generateJWTToken(float newAmount, int orderNo, Guid userId, string mode)
        {
            var currentDate = DateTime.Now.ToLocalTime();

            IDictionary<string, object> dataarray = new Dictionary<string, object>();
            dataarray.Add("orderId", orderNo);
            dataarray.Add("date", currentDate);

            var jwtSecret = _settings.Value.JWTSecret;

            string token = Jose.JWT.Encode(dataarray, Encoding.ASCII.GetBytes(jwtSecret.Secret), Jose.JwsAlgorithm.HS256);

            return token;
        }

        private void addPaymentToken(string token)
        {
            var paymentToken = new PaymentToken
            {
                Id = Guid.NewGuid(),
                CreatedDate = DateTime.Now.ToLocalTime(),
                IsUsed = false,
                Token = token
            };

            _paymentTokenService.Add(paymentToken);
        }
        #endregion

        #region Order Logs 
        [HttpPost]
        [Route("jgQhrSS2KNgoFWSURVfG6htSwGFIOqk4JZYb7yfxh6we68FX0/addOrderLogs")]
        public IActionResult AddOrderLogs()
        {
            try
            {
                var orderItemList = _orderItemService.GetAll().Include(a => a.CouponOrderItems).Include(a => a.PriceDiscount).Include(a => a.ProductUser).Include(a => a.ProductUser.Product).Include(a => a.ProductUserPriceHistory).Include(a => a.Order).Include(a => a.Order.Payments).Include(a => a.Order.User).OrderByDescending(a => a.OrderItemNo).Take(5).AsQueryable();
                var result = new List<OrderLogsViewModelList>();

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

                    var model = Mapper.Map<OrderLogsViewModelList>(orderItem);
                    model.OrderItemId = orderItem.Id;
                    model.Email = orderItem.Order.User.Email;
                    model.PaymentType = orderItem.Order.Payments.FirstOrDefault().PaymentType;

                    model.PaymentMethodCommission = orderItem.Order.CommissionAmount;

                    model.Currency = orderItem.Order.Payments.FirstOrDefault().Currency;
                    model.EnglishTitle = orderItem.ProductUser.Product.EnglishTitle;
                    model.WithdrawalTime = orderItem.ProductUser.Product.WithdrawalTime;


                    var seller = _userService.GetById(orderItem.ProductUser.UserId);
                    model.SellerEmail = seller.Email;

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

                    var obj = Mapper.Map<OrderItemLogs>(model);
   
                    obj.CreatedDate = obj.OrderDate;
                    _orderItemLogsService.Add(obj);

                    result.Add(model);
                }

                _uow.Save();
                var finalResult = JsonConvert.SerializeObject(result);

                return Ok(finalResult);
            }
            catch (Exception e)
            {
                return Ok(e.Message);
            }
            
        }
        #endregion
    }
}