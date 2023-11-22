using DGS.UI.ViewModels.Sale;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace DGS.UI.Services.Payment
{
    public class PaymentsService : IPaymentsService
    {
        private readonly HttpClient _httpClient;
        private readonly IService _service;

        public PaymentsService(HttpClient httpClient, IService service)
        {
            _httpClient = httpClient;
            _service = service;
        }

        public async Task<T> GetAsync<T>(string uri)
        {
            var data = await _service.GetAsync<T>(_httpClient, uri);
            return data;
        }

        public async Task<string> ZainCashGetAsync<T>(string uri)
        {
            var data = await _service.ZainCashGetAsync<T>(_httpClient, uri);
            return data;
        }

        public async Task<string> FastPayGetAsync<T>(string uri)
        {
            var data = await _service.FastPayGetAsync<T>(_httpClient, uri);
            return data;
        }

        public async Task<string> WebMoneyGetAsync<T>(string uri)
        {
            var data = await _service.WebMoneyGetAsync<T>(_httpClient, uri);
            return data;
        }

        public async Task<string> YanaGetAsync<T>(string uri)
        {
            var data = await _service.YanaGetAsync<T>(_httpClient, uri);
            return data;
        }

        public async Task<string> StripeGetAsync<T>(string uri)
        {
            var data = await _service.StripeGetAsync<T>(_httpClient, uri);
            return data;
        }

        public async Task<string> WalletGetAsync<T>(string uri)
        {
            var data = await _service.WalletGetAsync<T>(_httpClient, uri);
            return data;
        }

        public async Task<string> QIGetAsync<T>(string uri)
        {
            var data = await _service.QIGetAsync<T>(_httpClient, uri);
            return data;
        }

        public async Task<string> CryptoGetAsync<T>(string uri)
        {
            var data = await _service.CryptoGetAsync<T>(_httpClient, uri);
            return data;
        }
    }
}
