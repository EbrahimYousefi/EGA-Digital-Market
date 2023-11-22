using DGS.UI.ViewModels.Sale;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Services.Payment
{
    public interface IPaymentsService
    {
        Task<T> GetAsync<T>(string uri);
        Task<string> ZainCashGetAsync<T>(string uri);
        Task<string> FastPayGetAsync<T>(string uri);
        Task<string> WebMoneyGetAsync<T>(string uri);
        Task<string> YanaGetAsync<T>(string uri);
        Task<string> StripeGetAsync<T>(string uri);
        Task<string> WalletGetAsync<T>(string uri);
        Task<string> QIGetAsync<T>(string uri);
        Task<string> CryptoGetAsync<T>(string uri);
    }
}
