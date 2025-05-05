using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Dtos.Questionnaires;
using RoadMan.Dtos.TracksDtos;
using RoadMan.Models;
using RoadMan.Models.TracksModel;

namespace RoadMan.Controllers.TracksControllersApi
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class TrackResourceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TrackResourceController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ProducesResponseType(typeof(TrackResource), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<TrackResource>>> GetTrackResources()
        {
            var resources = await _context.TrackResources
             .Select(tr => new TrackResourceDTO
             {
                 TrackResourceId = tr.TrackResourceId,
                 Level = tr.Level,
                 Language = tr.Language,
                 Url = tr.Url
             }).ToListAsync();

            return Ok(resources);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(TrackResource), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TrackResource>> GetTrackResource(int id)
        {
            var trackResource = await _context.TrackResources.Include(tr => tr.Track)
                                                             .FirstOrDefaultAsync(tr => tr.TrackResourceId == id);

            if (trackResource == null)
                return NotFound();

            var trackResourceDto = new TrackResourceDTO
            {
                TrackResourceId = trackResource.TrackResourceId,
                Level = trackResource.Level,
                Language = trackResource.Language,
                Url = trackResource.Url
            };

            return Ok(trackResourceDto);
        }

        [HttpPost]
        public async Task<ActionResult<TrackResourceDTO>> CreateTrackResource([FromBody] TrackResourceDTO trackResourceDto)
        {
            if (trackResourceDto == null) return BadRequest("Invalid data.");

            var trackResource = new TrackResource
            {
                Level = trackResourceDto.Level,
                Language = trackResourceDto.Language,
                Url = trackResourceDto.Url,
                TrackId = trackResourceDto.TrackId
            };

            _context.TrackResources.Add(trackResource);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTrackResource), new { id = trackResource.TrackResourceId }, trackResource);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTrackResource(int id, TrackResource trackResource)
        {
            if (id != trackResource.TrackResourceId) return BadRequest();

            _context.Entry(trackResource).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.TrackResources.Any(tr => tr.TrackResourceId == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTrackResource(int id)
        {
            var trackResource = await _context.TrackResources.FindAsync(id);
            if (trackResource == null) return NotFound();

            _context.TrackResources.Remove(trackResource);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}