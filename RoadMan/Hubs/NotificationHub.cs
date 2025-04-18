using Hangfire;
using Microsoft.AspNetCore.SignalR;

namespace RoadMan.Hubs
{
    public class NotificationHub : Hub
    {
        public async Task SendNotification(string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", message);
        }
    }
}
