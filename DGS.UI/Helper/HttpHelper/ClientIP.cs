using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace DGS.UI.Helper.HttpHelper
{
    public class ClientIP : IClientIP
    {
        private readonly IOptions<AppSettings> _settings;

        public ClientIP(IOptions<AppSettings> settings)
        {
            _settings = settings;
        }

        public string GetClientIPAddress(HttpContext context)
        {
            string ip = string.Empty;

            if (!string.IsNullOrEmpty(context.Request.Headers["X-Forwarded-For"]))
                ip = context.Request.Headers["X-Forwarded-For"];
            else
                ip = context.Request.HttpContext.Features.Get<IHttpConnectionFeature>().RemoteIpAddress.ToString();

            return ip;
        }

        public LocationViewModel GetClientLocation(string ip)
        {
            string APIKey = _settings.Value.ClientLocationCredentials.ApiKey;

            string url = string.Format("http://api.ipinfodb.com/v3/ip-city/?key={0}&ip={1}&format=json", APIKey, ip);

            using (WebClient client = new WebClient())
            {
                string json = client.DownloadString(url);
                var model = JsonConvert.DeserializeObject<LocationViewModel>(json);

                return model;
            }
        }

        public IPGeolocationViewModel IPGeolocation(string ip)
        {
            var client = new RestClient($"https://api.ipgeolocation.io/ipgeo?ip={ip}&apiKey=641f4e635aa3433997f8fb584014cd26");
            client.Timeout = -1;
            var request = new RestRequest(Method.GET);
            IRestResponse response = client.Execute(request);

            var model = JsonConvert.DeserializeObject<IPGeolocationViewModel>(response.Content);

            return model;
        }
    }
}
