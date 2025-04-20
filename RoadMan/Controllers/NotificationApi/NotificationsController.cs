using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Models;
using System.Security.Claims;

namespace RoadMan.Controllers.NotificationApi
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController(ApplicationDbContext context) : Controller
    {
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetNotifications([FromQuery] int pageNumber = 1, CancellationToken cancellationToken = default)
        {
            var user = await GetUserAsync();

            var notifications = await context.UserNotifications
                .Where(c => c.UserId == user.UserID)
                .OrderByDescending(c => c.CreationDate)
                .Skip(Math.Max(pageNumber - 1, 0) * 10)
                .Take(10)
                .ToListAsync(cancellationToken);

            var result = notifications.Select(item => new
            {
                item.Id,
                item.Text,
                item.CreationDate,
                item.Read
            });

            return Ok(result);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> ReadNotification([FromRoute] int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync();

                var notification = await context.UserNotifications
                              .Where(c => c.UserId == user.UserID && c.Id == id)
                              .OrderByDescending(c => c.CreationDate)
                              .SingleOrDefaultAsync(cancellationToken);

                ArgumentNullException.ThrowIfNull(notification);

                notification.Read = true;

                await context.SaveChangesAsync(cancellationToken);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private async Task<User> GetUserAsync()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                throw new Exception("User ID claim is missing.");

            if (!int.TryParse(userIdClaim, out var userId))
                throw new Exception("Invalid User ID.");

            var user = await context.Users.FindAsync(userId);

            return user == null
                ? throw new Exception("User not found.")
                : user;
        }
    }
}