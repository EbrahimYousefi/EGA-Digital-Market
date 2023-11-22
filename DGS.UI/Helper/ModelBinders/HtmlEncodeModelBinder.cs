using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.ModelBinders
{
    public class HtmlEncodeModelBinder : IModelBinder
    {
        private readonly IModelBinder _fallbackBinder;

        public HtmlEncodeModelBinder(IModelBinder fallbackBinder)
        {
            if (fallbackBinder == null)
                throw new ArgumentNullException(nameof(fallbackBinder));

            _fallbackBinder = fallbackBinder;
        }

        public Task BindModelAsync(ModelBindingContext bindingContext)
        {

            if (bindingContext == null)
                throw new ArgumentNullException(nameof(bindingContext));

            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (valueProviderResult == ValueProviderResult.None)
            {
                return _fallbackBinder.BindModelAsync(bindingContext);
            }

            var valueAsString = valueProviderResult.FirstValue;

            if (string.IsNullOrEmpty(valueAsString))
            {
                return _fallbackBinder.BindModelAsync(bindingContext);
            }

            var toLowerValueAsString = valueAsString.ToLower();
            var scriptIndex = toLowerValueAsString.IndexOf("<script");

            var onEvent = toLowerValueAsString.IndexOf("onload");
            onEvent = toLowerValueAsString.IndexOf("onkeydown");
            onEvent = toLowerValueAsString.IndexOf("onmouseout");
            onEvent = toLowerValueAsString.IndexOf("onmouseover");
            onEvent = toLowerValueAsString.IndexOf("onclick");
            onEvent = toLowerValueAsString.IndexOf("onchange");
            onEvent = toLowerValueAsString.IndexOf("onerror");

            var javascriptIndex = valueAsString.ToLower().IndexOf("javascript");
            if ((scriptIndex >= 0 || javascriptIndex >= 0 || onEvent >= 0) && bindingContext.FieldName != "Content")
            {
                throw new ArgumentNullException(nameof(bindingContext.FieldName));
            }

            var result = valueAsString;

            bindingContext.Result = ModelBindingResult.Success(result);

            return Task.CompletedTask;
        }
    }

    public class HtmlEncodeModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (!context.Metadata.IsComplexType && context.Metadata.ModelType == typeof(string))
            {
                var loggerFactory = context.Services.GetRequiredService<ILoggerFactory>();
                return new HtmlEncodeModelBinder(new SimpleTypeModelBinder(context.Metadata.ModelType, loggerFactory: loggerFactory));
            }

            return null;
        }
    }
}
