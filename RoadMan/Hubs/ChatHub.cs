using Hangfire;
using Microsoft.AspNetCore.SignalR;

namespace RoadMan.Hubs
{
    public class ChatHub : Hub
    {
        private static int counter = 1;
        private static List<string> connections = [];

        public override Task OnConnectedAsync()
        {
            connections.Add(Context.ConnectionId);

            //RecurringJob.AddOrUpdate(
            //    $"myrecurringjob-{counter++}",
            //    () => SendMessage("System", $"Notification From System {counter}"),
            //    Cron.Minutely);

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            connections.Remove(Context.ConnectionId);
            return base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}