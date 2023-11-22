using DGS.Core.DomainModels.Setting;
using DGS.UI.Areas.Admin.ViewModels.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.DocumentHelper
{
    public interface IDocumentHelper
    {
        public DocumentViewModel UploadFile(DocumentViewModel document, FileUploadViewModel fileItemsList, int folderCode, string entityName, DocumentType documentType);
        public void DeleteFile(string entityName, int folderCode, string fileName, string folderType);
        public void DeleteFile(string filePath);
        public void DeleteFolder(string entityName,int folderCode);
        public void DeleteFolder(string folderPath);
        public byte[] resizeImage(byte[] Content, int thumbWidth, int thumbHeight);
        public byte[] GetFile(int folderCode, string fileName, string entityName, string typeFolder);
        public string ReadBase64Content(int folderCode, string entityName, string fileName, string typeFolder);
        public string ReadKeyBase64Content(string fileName);
    }
}
