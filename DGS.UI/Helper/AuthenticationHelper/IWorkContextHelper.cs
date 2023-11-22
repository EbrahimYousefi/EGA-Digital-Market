using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.AuthenticationHelper
{
    public interface IWorkContextHelper
    {
        Guid GetCurrentUser();
        string GetCookieValue(string cookieName);
        bool checkIsCookie(string cookieName);
    }
}
