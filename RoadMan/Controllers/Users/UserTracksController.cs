using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Models;
using RoadMan.Models.Users;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RoadMan.Dtos.User;

namespace RoadMan.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserTracksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserTracksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all user tracks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserTrackDto>>> GetUserTracks()
        {
            var UserTracks = await _context.UserTracks
                .Select(ut => new UserTrackDto
                {
                    UserID = ut.UserID,
                    TrackID = ut.TrackID,
                    ContentDetails = ut.ContentDetails
                }).ToListAsync();

            return Ok(UserTracks);
        }

        // Get user track by UserID 
        [HttpGet("{userId}")]
        public async Task<ActionResult<UserTrackDto>> GetUserTrack(int userId)
        {
            var UserTrack = await _context.UserTracks
               .Where(ut => ut.UserID == userId)
            .Select(ut => new UserTrackDto
            {
                UserID = ut.UserID,
                TrackID = ut.TrackID,
                ContentDetails = ut.ContentDetails
            }).ToListAsync();

            if (UserTrack == null)
            {
                return NotFound("UserTrack not found");
            }



            return Ok(UserTrack);
        }

        // Create a new user track
        [HttpPost]
        public async Task<IActionResult> PostUserTrack([FromBody] UserTrackDto userTrackDto)
        {
            if (userTrackDto.UserID <= 0 || userTrackDto.TrackID <= 0)
            {
                return BadRequest("UserID and TrackID must be valid.");
            }

            var userTrack = new UserTrack
            {
                UserID = userTrackDto.UserID,
                TrackID = userTrackDto.TrackID,
                ContentDetails = $"User {userTrackDto.UserID} enrolled in Track {userTrackDto.TrackID}"
            };

            _context.UserTracks.Add(userTrack);
            await _context.SaveChangesAsync();
            var resultDto = new UserTrackDto
            {
                UserID = userTrack.UserID,
                TrackID = userTrack.TrackID,
                ContentDetails = userTrack.ContentDetails
            };

            return CreatedAtAction(nameof(GetUserTrack),
                    new { userId = userTrack.UserID, trackId = userTrack.TrackID }, resultDto);
        }


        // Update an existing user track
        [HttpPut("{userId}/{trackId}")]
        public async Task<IActionResult> PutUserTrack(int userId, int trackId, [FromBody] UserTrackDto userTrackDto)
        {
            var userTrack = await _context.UserTracks.FindAsync(userId, trackId);

            if (userTrack == null)
            {
                return NotFound($"UserTrack {trackId} not found");
            }

            // حذف السجل القديم
            _context.UserTracks.Remove(userTrack);
            await _context.SaveChangesAsync(); // لازم نحفظ التغييرات بعد الحذف قبل الإضافة

            // إنشاء سجل جديد بالقيم المحدثة
            var newUserTrack = new UserTrack
            {
                UserID = userId,
                TrackID = userTrackDto.TrackID, // تحديث الـ TrackID
                ContentDetails = $"User {userId} enrolled in Track {userTrackDto.TrackID}" // تحديث القيم الجديدة
            };

            _context.UserTracks.Add(newUserTrack);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating Track: {ex.Message}");
            }

            return Ok($"Track updated successfully to {userTrackDto.TrackID}");
        }


        // Delete a user track
        [HttpDelete("{userId}/{trackId}")]
        public async Task<IActionResult> DeleteUserTrack(int userId, int trackId)
        {
            var userTrack = await _context.UserTracks.FindAsync(userId, trackId);
            if (userTrack == null)
            {
                return NotFound();
            }

            _context.UserTracks.Remove(userTrack);
            await _context.SaveChangesAsync();

            return Ok($"Track {trackId} removed successfully");
        }
    }
}
