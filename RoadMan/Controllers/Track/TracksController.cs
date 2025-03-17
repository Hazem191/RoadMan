using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RoadMan.Dtos.Tracks;

namespace RoadMan.Controllers.Tracks
{
    [Route("api/[controller]")]
    [ApiController]
    public class TracksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TracksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/tracks
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TrackGetDto>>> GetTracks()
        {
            var tracks = await _context.Tracks
                .Select(t => new TrackGetDto
                {
                    TrackID = t.TrackID, // الآن يحتوي على ID
                    Name = t.Name,
                    Description = t.Description
                })
                .ToListAsync();

            return Ok(tracks);
        }

        // GET: api/tracks/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<TrackGetDto>> GetTrackById(int id)
        {
            var track = await _context.Tracks
                .Where(t => t.TrackID == id)
                .Select(t => new TrackGetDto
                {
                    TrackID = t.TrackID,
                    Name = t.Name,
                    Description = t.Description
                })
                .FirstOrDefaultAsync();

            if (track == null)
            {
                return NotFound("Track ID not found");
            }

            return Ok(track);
        }

        // POST: api/tracks
        [HttpPost]
        public async Task<ActionResult<TrackPostDto>> CreateTrack(TrackPostDto trackDto)
        {
            var track = new Track
            {
                Name = trackDto.Name,
                Description = trackDto.Description
            };

            _context.Tracks.Add(track);
            await _context.SaveChangesAsync();

            var createdTrack = new TrackPostDto
            {
                TrackID = track.TrackID,
                Name = track.Name,
                Description = track.Description
            };

            return CreatedAtAction(nameof(GetTrackById), new { id = createdTrack.TrackID }, createdTrack);
        }

        // PUT: api/tracks/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTrack(int id, TrackPostDto trackDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var track = await _context.Tracks.FindAsync(id);
            if (track == null)
            {
                return NotFound("Track ID not found");
            }

            track.Name = trackDto.Name;
            track.Description = trackDto.Description;

            _context.Entry(track).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!_context.Tracks.Any(e => e.TrackID == id))
                {
                    return NotFound();
                }
                else
                {
                    return BadRequest(new { message = "Concurrency issue occurred. Please try again.", error = ex.Message });
                }
            }

            return Ok($"TrackId {id} was updated successfully");
        }

        // DELETE: api/tracks/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrack(int id)
        {
            var track = await _context.Tracks.FindAsync(id);
            if (track == null)
            {
                return NotFound(new { message = "Track ID not found" });
            }

            _context.Tracks.Remove(track);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Track removed successfully", trackId = id });
        }
    }
}
