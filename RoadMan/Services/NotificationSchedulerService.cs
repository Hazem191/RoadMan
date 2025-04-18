using RoadMan.Models.NotificationModel;
using RoadMan.Models;
using RoadMan.Models.RecommendationModel.Quizzes;
using Microsoft.EntityFrameworkCore;

namespace RoadMan.Services
{
    public class NotificationSchedulerService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<NotificationSchedulerService> _logger;

        public NotificationSchedulerService(IServiceProvider serviceProvider, ILogger<NotificationSchedulerService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;

                // تذكير يومي الساعة 10 صباحًا
                if (now.Hour == 10 && now.Minute == 0)
                {
                    await SendRemindersAsync();
                }

                // تحفيز كل 8 ساعات (الساعة 9 صباحًا، 5 مساءً، 1 صباحًا مثلًا)
                if (now.Hour % 8 == 1 && now.Minute == 0) // مثال، عشان يشتغل الساعة 9، 17، 1
                {
                    await SendMotivationsAsync();
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken); // يتحقق كل دقيقة
            }
        }
        private async Task SendRemindersAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var message = await db.NotificationMessages
                .Where(n => n.Type == NotificationType.Reminder)
                .OrderBy(r => Guid.NewGuid()) // اختيار عشوائي لو فيه كذا رسالة
                .FirstOrDefaultAsync();

            if (message == null) return;

            var userRecommendation = await db.UserRecommendations.ToListAsync();

            //foreach (var user in userRecommendation)
            //{
            //    db.UserNotifications.Add(new UserNotification
            //    {
            //        UserId = user.Id,
            //        Message = message.Message,
            //        SentAt = DateTime.UtcNow
            //    });

            //    // ممكن تبعت هنا عبر SignalR لو المستخدم متصل
            //}

            await db.SaveChangesAsync();
        }
        private async Task SendMotivationsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var userRecommendation = await db.UserRecommendations.ToListAsync();

            //foreach (var user in userRecommendation)
            //{
            //    var message = await db.NotificationMessages
            //        .Where(n => n.Type == NotificationType.Motivation && n.TrackId == user.TrackId)
            //        .OrderBy(r => Guid.NewGuid())
            //        .FirstOrDefaultAsync();

            //    if (message == null) continue;

            //    //db.UserNotifications.Add(new UserNotification
            //    //{
            //    //    UserId = user.Id,
            //    //    Message = message.Message,
            //    //    SentAt = DateTime.UtcNow
            //    //});

            //    // هنا برضو ممكن تبعت SignalR
            //}

            await db.SaveChangesAsync();
        }

    }
}
