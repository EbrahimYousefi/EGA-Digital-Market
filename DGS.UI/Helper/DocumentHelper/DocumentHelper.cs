using DGS.Core.DomainModels.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.IO;
using System.Drawing;
using Microsoft.Extensions.Options;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Hosting;

namespace DGS.UI.Helper.DocumentHelper
{
    public class DocumentHelper : IDocumentHelper
    {
        private readonly IOptions<AppSettings> _settings;
        private readonly IWebHostEnvironment _environment;
        public DocumentHelper(IOptions<AppSettings> settings, IWebHostEnvironment environment)
        {
            _settings = settings;
            _environment = environment;
        }

        public DocumentViewModel UploadFile(DocumentViewModel document, FileUploadViewModel fileItemsList, int folderCode, string entityName, DocumentType documentType)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var folderPath = $"{uploadsRootFolder}\\{entityName}\\{folderCode}";
            document.RelativePath = folderPath;

            if ((entityName == "Contacts" && documentType == DocumentType.Contacts) || (entityName == "Tag" && documentType == DocumentType.Icon) || (entityName == "ProductUser" && (documentType == DocumentType.ProductUserFiles || documentType == DocumentType.ProductUserKeyFiles)) || (entityName == "User") || (entityName == "Company" && documentType == DocumentType.Logo))
            {
                upload(folderPath, "Orginal", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);
                if (entityName == "ProductUser" || entityName == "User")
                {
                    document.FileName = fileItemsList.FileName;
                }
            }

            if ((entityName == "ConversationDetail" && documentType == DocumentType.ChatFile) || (entityName == "Slider" && (documentType == DocumentType.SliderMobileViewImage || documentType == DocumentType.SliderWebViewImage)))
            {
                upload(folderPath, "Orginal", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);
                document.FileName = fileItemsList.FileName;
            }

            if ((entityName == "Product" || entityName == "Blog") && documentType == DocumentType.ProductCoverImage)
            {
                upload(folderPath, "Cover", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);
                document.FileName = fileItemsList.FileName;
            }

            if ((entityName == "Product" || entityName == "Blog") && documentType == DocumentType.ProductGalleryImage)
            {
                upload(folderPath, "Orginal", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);
                var thumbNail = resizeImage(Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), 148, 83);
                upload(folderPath, "ThumbNail", thumbNail, fileItemsList);
                upload(folderPath, "Zoom", Convert.FromBase64String(fileItemsList.Base64Content.Split(',')[1]), fileItemsList);
                document.FileName = fileItemsList.FileName;
            }

            return document;
        }

        public void DeleteFile(string entityName, int folderCode, string fileName, string folderType)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var documentPath = $"{uploadsRootFolder}\\{entityName}\\{folderCode}\\{folderType}\\{fileName}";
            if (File.Exists(documentPath))
                File.Delete(documentPath);
        }

        public void DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        public void DeleteFolder(string entityName, int folderCode)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var folderPath = $"{uploadsRootFolder}\\{entityName}\\{folderCode}";
            if (Directory.Exists(folderPath))
                Directory.Delete(folderPath, true);
        }

        public void DeleteFolder(string folderPath)
        {
            if (Directory.Exists(folderPath))
                Directory.Delete(folderPath, true);
        }

        private static void upload(string folderPath, string fileFolderType, byte[] fileContent, FileUploadViewModel file)
        {
            var documentPath = $"{folderPath}\\{fileFolderType}";
            if (!Directory.Exists(documentPath))
                Directory.CreateDirectory(documentPath);
            FileStream fileStream = File.Create($"{documentPath}\\{file.FileName}");
            fileStream.Write(fileContent, 0, fileContent.Length);
            fileStream.Close();
        }

        public byte[] resizeImage(byte[] content, int thumbWidth, int thumbHeight)
        {
            using (MemoryStream ms = new MemoryStream())
            using (Image thumbnail = Image.FromStream(new MemoryStream(content)).GetThumbnailImage(thumbWidth, thumbHeight, null, new IntPtr()))
            {
                thumbnail.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public byte[] GetFile(int folderCode, string fileName, string entityName, string typeFolder)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var documentPath = $"{uploadsRootFolder}\\{entityName}\\{folderCode}\\{typeFolder}\\{fileName}";
            if (File.Exists(documentPath))
            {
                var content = File.ReadAllBytes(documentPath);
                return content;
            }
            else return null;
        }

        public string ReadBase64Content(int folderCode, string entityName, string fileName, string typeFolder)
        {
            var physicalRootPath = _settings.Value.Document.PhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var documentPath = $"{uploadsRootFolder}/{entityName}/{folderCode}/{typeFolder}/{fileName}";
            if (File.Exists(documentPath))
            {
                var content = File.ReadAllBytes(documentPath);
                if (content != null)
                {
                    var result = "data:image/" + Path.GetExtension(fileName).Replace(".", "") + ";base64," + Convert.ToBase64String(content);
                    return result;
                }
            }
            return string.Empty;
        }

        public string ReadKeyBase64Content(string fileName)
        {
            var physicalRootPath = _settings.Value.Document.KeyPhysicalRootPath;
            var uploadsRootFolder = Path.Combine(_environment.WebRootPath, $"{physicalRootPath}");
            var documentPath = $"{uploadsRootFolder}/{fileName}";
            if (File.Exists(documentPath))
            {
                var content = File.ReadAllBytes(documentPath);
                if (content != null)
                {
                    var result = "data:image/" + Path.GetExtension(fileName).Replace(".", "") + ";base64," + Convert.ToBase64String(content);
                    return result;
                }
            }
            return string.Empty;
        }
    }
}
