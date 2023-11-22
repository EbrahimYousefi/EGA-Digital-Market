using AutoMapper;
using DGS.Core.DomainModels.Setting;
using DGS.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.StaticFiles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DGS.UI.Areas.Admin.ViewModels.Documents
{
    [ModelBinder(BinderType = typeof(FileUploadViewModelBinder))]
    public class FileUploadViewModel : BaseViewModel
    {
        public FileUploadViewModel()
        {

        }
        public FileUploadViewModel(Document document)
        {
            Mapper.Map(document, this);
        }

        public string FileName { get; set; }
        public string Base64Content { get; set; }
        public string RelativePath { get; set; }
        public string EntityName { get; set; }
    }

    #region ModelBinder
    public class FileUploadViewModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
            var result = new FileUploadViewModel();
            try
            {
                var strArr = valueResult.Values[0].Split('?');
                if (strArr != null && strArr.Count() > 0)
                {
                    if (!string.IsNullOrEmpty(strArr[0]))
                    {
                        var subArr = strArr[0].Split('*');
                        if (subArr != null && subArr.Count() > 0)
                        {
                            var extension = Path.GetExtension(subArr[0]).ToLower();
                            if (extension.ToLower() == ".jpg" || extension.ToLower() == ".png" || extension.ToLower() == ".jpeg" || extension.ToLower() == ".txt" || extension.ToLower() == ".pdf" || extension.ToLower() == ".doc" || extension.ToLower() == ".docx" || extension.ToLower() == ".mp4" || extension.ToLower() == ".svg")
                            {
                                result.FileName = subArr[0];
                                result.Base64Content = subArr[1];
                                result.Id = subArr.Count() == 3 ? new Guid(subArr[2]) : Guid.NewGuid();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
            bindingContext.Result = ModelBindingResult.Success(result);
            return Task.CompletedTask;
        }
    }
    #endregion
}
