using Microsoft.AspNetCore.SignalR;
using RoadMan.Hubs;
using System.Threading.Tasks;

public class NotificationService
{
    private readonly IHubContext<ChatHub> _hubContext;

    public NotificationService(IHubContext<ChatHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendSystemNotification()
    {
        await _hubContext.Clients.All.SendAsync("ReceiveMessage", "System", "Notification From System");
    }
}
