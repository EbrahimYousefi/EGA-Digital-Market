using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.ViewModels
{
    public class AppSettings
    {
        public DocumentSetting Document { get; set; }
        public EmailInformation EmailInformation { get; set; }
        public NewsletterEmailInformation NewsletterEmailInformation { get; set; }
        public TransactionAddress TransactionAddress { get; set; }
        public ZainCashCredentials ZainCashCredentials { get; set; }
        public WebMonyCredentials WebMonyCredentials { get; set; }
        public FastPayCredentials FastPayCredentials { get; set; }
        public YanaCredentials YanaCredentials { get; set; }
        public MugglePayCredentials MugglePayCredentials { get; set; }
        public QICredentials QICredentials { get; set; }
        public CryptoCredentials CryptoCredentials { get; set; }
        public GoogleReCaptchaKey GoogleReCaptchaKey { get; set; }
        public WaitingPaymentAPIKey WaitingPaymentAPIKey { get; set; }
        public GoogleApplicationCredentials GoogleApplicationCredentials { get; set; }
        public ClientLocationCredentials ClientLocationCredentials { get; set; }
        public JWTSecret JWTSecret { get; set; }
        public AppVersion AppVersion { get; set; }
    }
    public class DocumentSetting
    {
        public string PhysicalRootPath { get; set; }
        public string EmailPhysicalRootPath { get; set; }
        public string KeyPhysicalRootPath { get; set; }
        public string SiteMapFileRootPath { get; set; }
        public int MaxDocumentLength { get; set; }
        public int MinDocumentLength { get; set; }
    }

    public class EmailInformation
    {
        public string EmailAddress { get; set; }
        public string EmailPassword { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
    }

    public class NewsletterEmailInformation
    {
        public string EmailAddress { get; set; }
        public string EmailPassword { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
    }

    public class TransactionAddress
    {
        public string APIAddress { get; set; }
    }

    public class AppVersion
    {
        public string Version { get; set; }
    }

    public class ZainCashCredentials
    {
        public string MerchantId { get; set; }
        public string Secret { get; set; }
        public string Msisdn { get; set; }
        public string Lang { get; set; }
        public string ServiceType { get; set; }
        public string RedirectionUrl { get; set; }
        public string CredentialsServerInit { get; set; }
        public string CredentialsServerPay { get; set; }
    }

    public class WebMonyCredentials
    {
        public string LMI_PAYEE_PURSE { get; set; }
        public string LMI_PAYMENT_DESC { get; set; }
        public string LMI_RESULT_URL { get; set; }
        public string LMI_SUCCESS_URL { get; set; }
        public string LMI_FAIL_URL { get; set; }
        public int LMI_SIM_MODE { get; set; }
        public int LMI_SUCCESS_METHOD { get; set; }
        public int LMI_FAIL_METHOD { get; set; }
        public string LIM_SECRET_KEY { get; set; }
        public string LIM_SECRET_KEY_X20 { get; set; }
        public string LIM_WMID { get; set; }
    }

    public class FastPayCredentials
    {
        public string MerchantMobileNo { get; set; }
        public string StoreID { get; set; }
        public string StorePassword { get; set; }
        public string CredentialsServerInit { get; set; }
        public string CredentialsServerValidate { get; set; }
        public string SuccessUrl { get; set; }
        public string FailUrl { get; set; }
        public string CancelUrl { get; set; }
    }

    public class YanaCredentials
    {
        public string MerchantId { get; set; }
        public string TerminalId { get; set; }
        public string RedirectUrl { get; set; }
        public string AuthenticationToken { get; set; }
        public string Serial { get; set; }
        public string Cur { get; set; }
        public string CredentialsServerPay { get; set; }
        public string InquiryPaymentServer { get; set; }
    }

    public class MugglePayCredentials
    {
        public string Token { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CallbackUrl { get; set; }
        public string CancelUrl { get; set; }
        public string SuccessUrl { get; set; }
        public string CredentialsServerInit { get; set; }
    }

    public class QICredentials
    {
        public string Token { get; set; }
        public string CredentialsServerInit { get; set; }
        public string CredentialsServerValidate { get; set; }
        public string SuccessUrl { get; set; }
        public string FailUrl { get; set; }
        public string CancelUrl { get; set; }
    }

    public class CryptoCredentials
    {
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
        public string CredentialsServerInit { get; set; }
        public string SuccessUrl { get; set; }
        public string CancelUrl { get; set; }
        public string IPNUrl { get; set; }
        public string MerchantID { get; set; }
        public string Secret { get; set; }
        public float EthereumFee { get; set; }
        public float TeronFee { get; set; }
    }

    public class GoogleReCaptchaKey
    {
        public string ClientKey { get; set; }
        public string SecretKey { get; set; }
    }

    public class WaitingPaymentAPIKey
    {
        public string SecretKey { get; set; }
    }

    public class JWTSecret
    {
        public string Secret { get; set; }
        public string UserSecret { get; set; }
    }
    public class GoogleApplicationCredentials
    {
        public string ApiKey { get; set; }
    }

    public class ClientLocationCredentials
    {
        public string ApiKey { get; set; }
    }
}
