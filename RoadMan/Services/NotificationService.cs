using Microsoft.AspNetCore.SignalR;
using RoadMan.Hubs;
using RoadMan.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


public class NotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ApplicationDbContext _dbContext;

    public NotificationService(IHubContext<NotificationHub> hubContext, ApplicationDbContext dbContext)
    {
        _hubContext = hubContext;
        _dbContext = dbContext;
    }

    public async Task SendDailyLessonReminder()
    {
        var users = await _dbContext.Users.ToListAsync();
        foreach (var user in users)
        {
            await _hubContext.Clients.User(user.UserID.ToString()).SendAsync("ReceiveMessage", "System", "Reminder: Don't forget to study your lesson today!");
        }
    }

    public async Task SendMotivation()
    {
        var users = await _dbContext.Users.ToListAsync();
        foreach (var user in users)
        {
            await _hubContext.Clients.User(user.UserID.ToString()).SendAsync("ReceiveMessage", "System", "Keep going! You're on the right track!");
        }
    }
}
