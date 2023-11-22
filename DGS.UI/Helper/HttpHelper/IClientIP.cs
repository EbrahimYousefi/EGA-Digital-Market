using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.HttpHelper
{
    public interface IClientIP
    {
        public string GetClientIPAddress(HttpContext context);
        public LocationViewModel GetClientLocation(string ip);
        public IPGeolocationViewModel IPGeolocation(string ip);
    }
}
