using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.ViewHelper
{
    public interface IViewRenderServices
    {
        Task<string> RenderToStringAsync(string viewName, object model);
        string ConvertToPDF(string htmlCode);
    }
}
