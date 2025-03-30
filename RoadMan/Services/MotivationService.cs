using Microsoft.AspNetCore.SignalR;
using RoadMan.Hubs;
using RoadMan.Models;
using RoadMan.Models.NotificationModel;

namespace RoadMan.Services
{
    public class MotivationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<NotificationHub> _hubContext;

        public MotivationService(ApplicationDbContext context, IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task SendMotivationToUserAsync(int userId, string message)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                var motivationMessage = new MotivationMessage
                {
                    UserId = userId,
                    Message = message,
                    CreatedAt = DateTime.UtcNow
                };

                _context.MotivationMessages.Add(motivationMessage);
                await _context.SaveChangesAsync();

                // هنا هنرسل الرسالة عبر SignalR للمستخدم
                await _hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveMotivationMessage", message);
            }
        }
    }
}
