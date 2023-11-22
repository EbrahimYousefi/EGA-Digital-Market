using DGS.Core.DomainModels.Sale;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.APIHelper
{
    public static class APIHelper
    {
        public static string GetZainCashInputAddress(string baseUri, int orderid, float amount, Currency currency, string version = "v1")
                 => $"{baseUri.Replace("version", version)}/WxkZXIiLCJpYXQiOjE2MTQyMzgxMzIsImV4cCI6MTY0NTc3NDE/generateZaincashUrl?orderid={orderid}&amount={amount}&currency={currency}";

        public static string GetFastPayInputAddress(string baseUri, int orderid, float amount, string cart, Currency currency, string version = "v1")
                => $"{baseUri.Replace("version", version)}/mxpbmUgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MTY4Njk3NDEsImV/generateFastPayUrl?orderid={orderid}&amount={amount}&cart={cart}&currency={currency}";

        public static string GetWebMoneyInputAddress(string baseUri, int orderid, float amount, Currency currency, string version = "v1")
               => $"{baseUri.Replace("version", version)}/3MiOiJPbmxpbmUgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MTgyNTk0MzY/generateWebMoneyUrl?orderid={orderid}&amount={amount}&currency={currency}";

        public static string GetYanaInputAddress(string baseUri, int orderid, float amount, Currency currency, string version = "v1")
              => $"{baseUri.Replace("version", version)}/eGFtcGxlLmNvbSIsIkdpdmVuTmFtZSI6IkpvaG5ueSIsIlh2NrZXQiLCJF/generateYanaUrl?orderid={orderid}&amount={amount}&currency={currency}";

        public static string GetYanaInquiryPaymentAddress(string baseUri, string orderid, string version = "v1")
             => $"{baseUri.Replace("version", version)}/mtiOiJPbmxpbmUgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MjEwNjA2MDUsImV4c/yanaInquiryPayment?orderid={orderid}";

        public static string GetStripeInputAddress(string baseUri, int orderid, float amount, Currency currency, string version = "v1")
              => $"{baseUri.Replace("version", version)}/mUgSldUIEJ1aWxkZXIiLCJpYXQiOjE2MjExNzEzMDEsImV4cCI6MTY1MjcwNzMwMS/generateStripeSessionId?orderid={orderid}&amount={amount}&currency={currency}";

        public static string GetWalletInputAddress(string baseUri, int orderid, float amount, Currency currency, string version = "v1")
               => $"{baseUri.Replace("version", version)}/4We6IW91k9yQgytnSMERZB4EgTd04ltom38Zsi98VR4NQwdp/walletSuccessPayment?orderid={orderid}&amount={amount}&currency={currency}";

        public static string GetQIInputAddress(string baseUri, int orderid, float amount, Guid userId, Currency currency, string version = "v1")
        => $"{baseUri.Replace("version", version)}/VzZSIsImV4cCI6MTYzMzc2NzQ1MCwiaWF0IjoxNjMzNzY3NDUwfQ/generateQIUrl?orderid={orderid}&amount={amount}&userId={userId}&currency={currency}";

        public static string GetQIValidateInputAddress(string baseUri, string orderid, string transactionId, string version = "v1")
        => $"{baseUri.Replace("version", version)}/nYxroWmAOi0wHVsxQGKelyenaLovTkmMLjT830D9MRTwPeqIk/QIValidate?orderid={orderid}&transactionId={transactionId}";

        public static string GetCryptoInputAddress(string baseUri, int orderid, float amount, Guid userId, string email, Currency currency, string currency2, string version = "v1")
                => $"{baseUri.Replace("version", version)}/zZSIsImV4cCI6MTY0MTg0Njg2MCwiaWF0IjoxNjQxODQ2ODYwfQ/generateCryptoUrl?orderid={orderid}&amount={amount}&userId={userId}&email={email}&currency={currency}&currency2={currency2}";
    }
}