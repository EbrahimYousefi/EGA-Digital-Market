using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DGS.Core.Services.Blogs;
using DGS.Core.Services.Commudity;
using DGS.Core.Services.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using DGS.UI.Helper.DocumentHelper;
using DGS.UI.ViewModels;
using DGS.UI.ViewModels.Setting;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DGS.UI.Controllers.Setting
{
    public class DocumentsController : BaseController
    {
        private IDocumentService _documentService;
        private IProductService _productService;
        private IProductUserService _productUserService;
        private ITagService _tagService;
        private IUserService _userService;
        private IBlogService _blogService;
        private ISliderService _sliderService;
        private readonly IDocumentHelper _documentHelper;
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;

        public DocumentsController(
            IDocumentHelper documentHelper,
            IDocumentService documentService,
            IProductService productService,
            IProductUserService productUserService,
            IUserService userService,
            ITagService tagService,
            IBlogService blogService,
            ISliderService sliderService,
            IOptions<AppSettings> settings,
            IWebHostEnvironment environment)
        {
            _documentHelper = documentHelper;
            _productService = productService;
            _documentService = documentService;
            _productUserService = productUserService;
            _userService = userService;
            _tagService = tagService;
            _blogService = blogService;
            _sliderService = sliderService;
            _settings = settings;
            _environment = environment;
        }

        public IActionResult ShowProductImage(string fileName, string entityName, int productCode, string typeFolder)
        {
            byte[] Content = _documentHelper.GetFile(productCode, fileName, entityName, typeFolder);
            if (Content != null)
                return File(Content, "application/octet-stream");
            else return null;
        }

        [HttpPost]
        public ActionResult DownloadFile(int folderCode, string entityName, string fileName)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var filePath = $"{downloadRootFolder}\\{fileName}";
            var base64Content = _documentHelper.ReadBase64Content(folderCode, entityName, fileName, "Orginal");
            var content = Convert.FromBase64String(base64Content.Split(',')[1]);
            if (!Directory.Exists(downloadRootFolder))
                Directory.CreateDirectory(downloadRootFolder);
            System.IO.File.WriteAllBytes(filePath, content);
            return Json(new { fileName = fileName });
        }

        [HttpPost]
        public ActionResult DownloadKeyFile(string fileName)
        {
            var keyRootPath = _settings.Value.Document.KeyPhysicalRootPath;
            var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{keyRootPath}");
            var filePath = $"{downloadRootFolder}\\{fileName}";
            var base64Content = _documentHelper.ReadKeyBase64Content(fileName);
            var content = Convert.FromBase64String(base64Content.Split(',')[1]);
            if (!Directory.Exists(downloadRootFolder))
                Directory.CreateDirectory(downloadRootFolder);
            System.IO.File.WriteAllBytes(filePath, content);
            return Json(new { fileName = fileName });
        }

        public ActionResult ShowFile(string fileName)
        {
            var keyRootPath = _settings.Value.Document.PhysicalRootPath;
            var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{keyRootPath}");
            var filePath = $"{downloadRootFolder}\\{fileName}";
            if (System.IO.File.Exists(filePath))
            {
                byte[] content = System.IO.File.ReadAllBytes(filePath);
                System.IO.File.Delete(filePath);
                return File(content, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            else
                return null;
        }

        public ActionResult ShowKeyFile(string fileName)
        {
            var keyRootPath = _settings.Value.Document.KeyPhysicalRootPath;
            var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{keyRootPath}");
            var filePath = $"{downloadRootFolder}\\{fileName}";
            if (System.IO.File.Exists(filePath))
            {
                byte[] content = System.IO.File.ReadAllBytes(filePath);
                System.IO.File.Delete(filePath);
                return File(content, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            else
                return null;
        }

        [HttpPost]
        public ActionResult DownloadFileInUploader(FileViewModel file)
        {
            var document = _documentService.GetById(file.Id);
            if (document != null)
            {
                int folderCode = getFolderCode(document);
                var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
                var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
                var filePath = $"{downloadRootFolder}\\{document.FileName}";
                var base64Content = _documentHelper.ReadBase64Content(folderCode, document.EntityName, document.FileName, "Orginal");
                var content = Convert.FromBase64String(base64Content.Split(',')[1]);
                if (!Directory.Exists(downloadRootFolder))
                    Directory.CreateDirectory(downloadRootFolder);
                System.IO.File.WriteAllBytes(filePath, content);
                return Json(new { fileName = document.FileName });
            }
            else
            {
                var base64 = file.Base64Content.Split(',')[1];
                base64 = RemoveInvalidChars(base64);

                var content = Convert.FromBase64String(base64);
                var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
                var downloadRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
                var filePath = $"{downloadRootFolder}\\{file.FileName}";
                if (!Directory.Exists(downloadRootFolder))
                    Directory.CreateDirectory(downloadRootFolder);
                System.IO.File.WriteAllBytes(filePath, content);
                return Json(new { fileName = file.FileName });
            }       
        }

        private int getFolderCode(Core.DomainModels.Setting.Document document)
        {
            int folderCode = 0;
            if (document.EntityName == "Product")
            {
                folderCode = _productService.GetById(document.RelatedId).Code;
            }
            else if (document.EntityName == "ProductUser")
            {
                folderCode = _productUserService.GetById(document.RelatedId).Code;
            }
            else if (document.EntityName == "Tag")
            {
                folderCode = _tagService.GetById(document.RelatedId).Code;
            }
            else if (document.EntityName == "User")
            {
                folderCode = _userService.GetById(document.RelatedId).Code;
            }
            else if (document.EntityName == "Blog")
            {
                folderCode = _blogService.GetById(document.RelatedId).Code;
            }
            else if (document.EntityName == "Slider")
            {
                folderCode = _sliderService.GetById(document.RelatedId).Code;
            }
            return folderCode;
        }

        public string RemoveInvalidChars(string strSource)
        {
            return Regex.Replace(strSource, @"[^0-9a-zA-Z=+\/]", "");
        }
    }
}
