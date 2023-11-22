using DGS.UI.ViewModels.Sale;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace DGS.UI.Services
{
    public class Service : IService
    {
        public async Task<string> GetAsync(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);

            var responseString = await response.Content.ReadAsStringAsync();

            return responseString;
        }

        public async Task<T> GetAsync<T>(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);
            var responseString = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<T>(responseString);
            return data;
        }

        public async Task<string> ZainCashGetAsync<T>(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);
            var responseString = await response.Content.ReadAsStringAsync();
            return responseString;
        }

        public async Task<string> FastPayGetAsync<T>(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);
            var responseString = await response.Content.ReadAsStringAsync();
            return responseString;
        }

        public async Task<string> WebMoneyGetAsync<T>(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);
            var responseString = await response.Content.ReadAsStringAsync();
            return responseString;
        }

        public async Task<string> YanaGetAsync<T>(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);
            var responseString = await response.Content.ReadAsStringAsync();
            return responseString;
        }

        public async Task<string> StripeGetAsync<T>(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);
            var responseString = await response.Content.ReadAsStringAsync();
            return responseString;
        }

        public async Task<string> WalletGetAsync<T>(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);
            var responseString = await response.Content.ReadAsStringAsync();
            return responseString;
        }

        public async Task<string> QIGetAsync<T>(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);
            var responseString = await response.Content.ReadAsStringAsync();
            return responseString;
        }

        public async Task<string> CryptoGetAsync<T>(HttpClient httpClient, string uri)
        {
            var response = await httpClient.GetAsync(uri);
            var responseString = await response.Content.ReadAsStringAsync();
            return responseString;
        }
    }
}
