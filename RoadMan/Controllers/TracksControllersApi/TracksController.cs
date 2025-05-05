using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Dtos.TracksDtos;
using RoadMan.Models;
using RoadMan.Models.TracksModel;

namespace RoadMan.Controllers.TracksControllersApi
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TracksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TracksController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ProducesResponseType(typeof(TrackWithResourcesDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<Track>>> GetTracks()
        {
            var tracks = await _context.Tracks
                .Include(t => t.TrackResources)
                .Select(t => new TrackWithResourcesDTO
                {
                    TrackId = t.TrackId,
                    Name = t.Name,
                    Description = t.Description,
                    TrackResources = t.TrackResources.Select(tr => new TrackResourceDTO
                    {
                        TrackResourceId = tr.TrackResourceId,
                        Level = tr.Level,
                        Language = tr.Language,
                        Url = tr.Url,
                        TrackId = tr.TrackId
                    }).ToList()
                }).ToListAsync();
            return Ok(tracks);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TrackWithResourcesDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrackWithResourcesDTO>> GetTrack(int id)
        {
            var track = await _context.Tracks
                .Include(t => t.TrackResources)
                .FirstOrDefaultAsync(t => t.TrackId == id);

            if (track == null) return NotFound();

            var trackDto = new TrackWithResourcesDTO
            {
                TrackId = track.TrackId,
                Name = track.Name,
                Description = track.Description,
                TrackResources = track.TrackResources
                .Select(tr => new TrackResourceDTO
                {
                    TrackResourceId = tr.TrackResourceId,
                    Level = tr.Level,
                    Language = tr.Language,
                    Url = tr.Url
                }).ToList()
            };

            return Ok(trackDto);
        }

        [HttpPost]
        public async Task<ActionResult<TrackDTO>> CreateTrack([FromBody] TrackDTO trackDto)
        {
            if (trackDto == null)
                return BadRequest(new { message = "Invalid data: TrackDTO is required." });

            var track = new Track
            {
                Name = trackDto.Name,
                Description = trackDto.Description
            };

            _context.Tracks.Add(track);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTrack), new { id = track.TrackId }, trackDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTrack(int id, [FromBody] Track track)
        {
            if (id != track.TrackId)
                return BadRequest("TrackId didn't match");

            _context.Entry(track).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Tracks.Any(t => t.TrackId == id)) return NotFound();
                else throw;
            }

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrack(int id)
        {
            var track = await _context.Tracks.FindAsync(id);
            if (track == null) return NotFound();

            _context.Tracks.Remove(track);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}