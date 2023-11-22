using DGS.UI.ViewModels.Sale;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace DGS.UI.Services
{
    public interface IService
    {
        Task<string> GetAsync(HttpClient httpClient, string uri);
        Task<T> GetAsync<T>(HttpClient httpClient, string uri);
        Task<string> ZainCashGetAsync<T>(HttpClient httpClient, string uri);
        Task<string> FastPayGetAsync<T>(HttpClient httpClient, string uri);
        Task<string> WebMoneyGetAsync<T>(HttpClient httpClient, string uri);
        Task<string> YanaGetAsync<T>(HttpClient httpClient, string uri);
        Task<string> StripeGetAsync<T>(HttpClient httpClient, string uri);
        Task<string> WalletGetAsync<T>(HttpClient httpClient, string uri);
        Task<string> QIGetAsync<T>(HttpClient httpClient, string uri);
        Task<string> CryptoGetAsync<T>(HttpClient httpClient, string uri);
    }
}
