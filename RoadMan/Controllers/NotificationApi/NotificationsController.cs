using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Controllers.RecommentationApi;
using RoadMan.Dtos.NotificationDtos;
using RoadMan.Models;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace RoadMan.Controllers.NotificationApi
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController(ApplicationDbContext context, ILogger<NotificationsController> logger) : ControllerBase
    {
        [Authorize]
        [HttpGet("notifications")]
        [ProducesResponseType(typeof(IEnumerable<NotificationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetNotifications([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
        {

            // التحقق من صحة المدخلات
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            if (pageNumber < 1)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid page number",
                    Detail = "Page number must be greater than 0",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var user = await GetUserAsync();

            var query = context.UserNotifications
                .Where(c => c.UserId == user.UserID)
                .OrderByDescending(c => c.CreationDate);

            var totalCount = await query.CountAsync(cancellationToken);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            if (pageNumber > totalPages && totalPages > 0)
            {
                pageNumber = totalPages;
            }

            // احصل على البيانات بعد التقسيم إلى صفحات
            var notifications = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(item => new NotificationDto
                {
                    Id = item.Id,
                    Text = item.Text,
                    CreationDate = item.CreationDate,
                    Read = item.Read
                })
                .ToListAsync(cancellationToken);

            var response = notifications.Select(item => new
            {
                TotalCount = totalCount,
                TotalPages = totalPages,
                CurrentPage = pageNumber,
                PageSize = pageSize,
                Data = notifications
            });

            return Ok(response);
        }


        [Authorize]
        [HttpGet("All-Notifications")]
        [ProducesResponseType(typeof(IEnumerable<NotificationDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllNotifications(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("{Context}", nameof(GetAllNotifications));

                var user = await GetUserAsync();

                var query = context.UserNotifications
                    .Where(c => c.UserId == user.UserID)
                    .OrderByDescending(c => c.CreationDate);

                var response = await query
                      .Select(item => new NotificationDto
                      {
                          Id = item.Id,
                          Text = item.Text,
                          CreationDate = item.CreationDate,
                          Read = item.Read
                      })
                    .ToListAsync(cancellationToken);


                return Ok(response);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context}:: Error", nameof(GetAllNotifications));

                return Ok(ex.Message);
            }
           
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

                return Ok("Notification was marked as read successfully");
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