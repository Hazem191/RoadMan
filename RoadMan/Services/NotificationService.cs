using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using RoadMan.Hubs;
using RoadMan.Models;
using RoadMan.Models.NotificationModel;

public class NotificationService(IServiceProvider serviceProvider)
{
    public async Task SendRemindersAsync()
    {
        await SendNotificationsAsync(NotificationType.Reminder);
    }

    public async Task SendMotivationsAsync()
    {
        await SendNotificationsAsync(NotificationType.Motivation);
    }

    private async Task SendNotificationsAsync(NotificationType type)
    {
        using var scope = serviceProvider.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<NotificationHub>>();

        var userRecommendations = await db.UserRecommendations.ToListAsync();

        foreach (var userRecommendation in userRecommendations)
        {
            var query = db.NotificationMessages
                .Where(n => n.Type == type);

            if (type == NotificationType.Motivation)
                query = query.Where(n => n.TrackId == userRecommendation.TrackId);

            var notificationMessage = await query
                .OrderBy(_ => Guid.NewGuid())
                .FirstOrDefaultAsync();

            if (notificationMessage == null) continue;

            db.UserNotifications.Add(new UserNotification
            {
                UserId = userRecommendation.UserId,
                NotificationMessageId = notificationMessage.Id,
                Text = notificationMessage.Message,
                CreationDate = DateTime.Now
            });

            await hubContext.Clients.User(userRecommendation.UserId.ToString()).SendAsync("OnNotified", notificationMessage.Message);
        }

        await db.SaveChangesAsync();
    }
}