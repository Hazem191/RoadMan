using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using RoadMan.Hubs;
using RoadMan.Models;

namespace RoadMan.Controllers.NotificationControllersApi
{

    [Authorize(Policy = "AdminOnly")]

    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : Controller
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly ApplicationDbContext _dbContext;

        public NotificationController(IHubContext<NotificationHub> hubContext, ApplicationDbContext dbContext)
        {
            _hubContext = hubContext;
            _dbContext = dbContext;
        }

        // إرسال رسالة تحفيزية للمستخدم
        [HttpPost("sendMotivation/{userId}")]
        public async Task<IActionResult> SendMotivation(int userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            await _hubContext.Clients.User(user.UserID.ToString()).SendAsync("ReceiveMessage", "System", "Keep going! You're on the right track!");
            return Ok(new { message = "Motivation sent successfully." });
        }

        // إرسال تذكير بالدروس اليومية
        [HttpPost("sendLessonReminder/{userId}")]
        public async Task<IActionResult> SendLessonReminder(int userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound(new { message = "User not found" });
            }

            await _hubContext.Clients.User(user.UserID.ToString()).SendAsync("ReceiveMessage", "System", "Reminder: Don't forget to study your lesson today!");
            return Ok(new { message = "Lesson reminder sent successfully." });
        }
    }
}
