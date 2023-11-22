using DGS.UI.ViewModels;
using HiQPdf;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DGS.UI.Helper.ViewHelper
{
    public class ViewRenderServices : IViewRenderServices
    {
        private readonly IRazorViewEngine _razorViewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly IServiceProvider _serviceProvider;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;

        public ViewRenderServices(
            IRazorViewEngine razorViewEngine,
            ITempDataProvider tempDataProvider,
            IServiceProvider serviceProvider,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment)
        {
            _razorViewEngine = razorViewEngine;
            _tempDataProvider = tempDataProvider;
            _serviceProvider = serviceProvider;
            _settings = settings;
            _environment = environment;
        }

        public async Task<string> RenderToStringAsync(string viewName, object model)
        {
            var httpContext = new DefaultHttpContext { RequestServices = _serviceProvider };
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());

            using (var sw = new StringWriter())
            {
                var viewResult = _razorViewEngine.FindView(actionContext, viewName, false);

                if (viewResult.View == null)
                {
                    throw new ArgumentNullException($"{viewName} does not match any available view");
                }

                var viewDictionary = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary())
                {
                    Model = model
                };

                var viewContext = new ViewContext(
                    actionContext,
                    viewResult.View,
                    viewDictionary,
                    new TempDataDictionary(actionContext.HttpContext, _tempDataProvider),
                    sw,
                    new HtmlHelperOptions()
                );

                await viewResult.View.RenderAsync(viewContext);
                return sw.ToString();
            }
        }

        public string ConvertToPDF(string htmlCode)
        {
            string emailUploadsRootFolder = setEmailFileUploadPath();

            HtmlToPdf htmlToPdfConverter = new HtmlToPdf();

            htmlToPdfConverter.SerialNumber = "YCgJMTAE-BiwJAhIB-EhlWTlBA-UEBRQFBA-U1FOUVJO-WVlZWQ==";
            htmlToPdfConverter.Document.Margins = new PdfMargins(5);
            htmlToPdfConverter.Document.PageSize = PdfPageSize.A4;
            htmlToPdfConverter.Document.FitPageHeight = true;
            htmlToPdfConverter.Document.FitPageWidth = true;
            htmlToPdfConverter.Document.PageOrientation = PdfPageOrientation.Portrait;

            var pdfBuffer = htmlToPdfConverter.ConvertHtmlToMemory(htmlCode, "");
            var fileName = Guid.NewGuid().ToString() + ".pdf";
            FileStream fileStream = File.Create($"{emailUploadsRootFolder}\\{fileName}");
            fileStream.Write(pdfBuffer, 0, pdfBuffer.Length);
            fileStream.Close();
            return fileName;
        }

        private string setEmailFileUploadPath()
        {
            var emailPhysicalRootPath = _settings.Value.Document.EmailPhysicalRootPath;
            var emailUploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{emailPhysicalRootPath}");
            if (!Directory.Exists(emailUploadsRootFolder))
                Directory.CreateDirectory(emailUploadsRootFolder);
            return emailUploadsRootFolder;
        }
    }
}