using DGS.Core.DomainModels.Setting;
using DGS.Core.Services.Setting;
using DGS.UI.Helper.AuthenticationHelper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR.Hubs
{
    public class BaseHub : Hub
    {
        private IWorkContextHelper _workContextHelper;
        public Guid UserId { get; set; }

        public BaseHub(IWorkContextHelper workContextHelper)
        {
            _workContextHelper = workContextHelper;
        }

        public override async Task OnConnectedAsync()
        {
            UserId = _workContextHelper.GetCurrentUser();
            ConnectionMapping<string>.Add(UserId.ToString(), Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            UserId = _workContextHelper.GetCurrentUser();
            ConnectionMapping<string>.Remove(UserId.ToString(), Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }
}
