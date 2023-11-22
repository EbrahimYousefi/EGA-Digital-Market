using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.EmailHelper
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message, List<string> fileNameList, string type = "general");
    }
}
