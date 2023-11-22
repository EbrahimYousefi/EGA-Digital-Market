using DGS.UI.Helper.SignalR.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DGS.UI.Helper.SignalR.Signals.User
{
    public class UserHub : IUserHub
    {
        private readonly IHubContext<BaseHub> _hubContext;

        public UserHub(IHubContext<BaseHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task ShutdownWebsite()
        {
            await _hubContext.Clients.All.SendAsync("ShutdownWebsite");

            await Task.CompletedTask;
        }

        public async Task SignOutUser(string reciverId)
        {
            var reciverConnections = ConnectionMapping<string>.GetConnections(reciverId.ToString()).ToList();
            foreach (var connectionId in reciverConnections)
            {
                await _hubContext.Clients.Client(connectionId).SendAsync("SignOut");
            }
        }

        public async Task UpdateSearchResult()
        {
            await _hubContext.Clients.All.SendAsync("UpdateSearch");

            await Task.CompletedTask;
        }
    }
}
