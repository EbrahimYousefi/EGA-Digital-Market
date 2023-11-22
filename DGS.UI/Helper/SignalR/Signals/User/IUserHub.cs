using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR.Signals.User
{
    public interface IUserHub
    {
        Task SignOutUser(string reciverId);
        Task UpdateSearchResult();
        Task ShutdownWebsite();
    }
}
