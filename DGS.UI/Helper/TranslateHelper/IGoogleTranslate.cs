using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.TranslateHelper
{
    public interface IGoogleTranslate
    {
        Task<string> Translate(string message, string targetLanguage);
    }
}
