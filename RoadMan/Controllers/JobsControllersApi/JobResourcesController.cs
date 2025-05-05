using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Dtos.JobsDtos.JobResource;
using RoadMan.Dtos.Recommendations.Response;
using RoadMan.Models;
using RoadMan.Models.JobsModel;

namespace RoadMan.Controllers.JobsControllersApi
{
    [Route("api/jobresources")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class JobResourcesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobResourcesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ProducesResponseType(typeof(JobResourceDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<JobResourceDTO>>> GetJobResources()
        {
            var jobResources = await _context.JobResources
                .Select(jr => new JobResourceDTO
                {
                    JobResourceId = jr.JobResourceId,
                    Level = jr.Level,
                    Language = jr.Language,
                    Url = jr.Url
                })
                .ToListAsync();

            return Ok(jobResources);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(JobResourceDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<JobResourceDTO>> GetJobResource(int id)
        {
            var jobResource = await _context.JobResources.FindAsync(id);

            if (jobResource == null)
            {
                return NotFound();
            }

            return Ok(new JobResourceDTO
            {
                JobResourceId = jobResource.JobResourceId,
                Level = jobResource.Level,
                Language = jobResource.Language,
                Url = jobResource.Url
            });
        }

        [HttpPost]
        public async Task<ActionResult<JobResource>> CreateJobResource(JobResourceCreateDTO jobResourceDTO)
        {
            var jobResource = new JobResource
            {
                Level = jobResourceDTO.Level,
                Language = jobResourceDTO.Language,
                Url = jobResourceDTO.Url,
                JobId = jobResourceDTO.JobId
            };

            _context.JobResources.Add(jobResource);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetJobResource), new { id = jobResource.JobResourceId }, jobResource);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJobResource(int id, JobResourceCreateDTO jobResourceDTO)
        {
            var jobResource = await _context.JobResources.FindAsync(id);

            if (jobResource == null)
            {
                return NotFound();
            }

            jobResource.Level = jobResourceDTO.Level;
            jobResource.Language = jobResourceDTO.Language;
            jobResource.Url = jobResourceDTO.Url;
            jobResource.JobId = jobResourceDTO.JobId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJobResource(int id)
        {
            var jobResource = await _context.JobResources.FindAsync(id);
            if (jobResource == null)
            {
                return NotFound();
            }

            _context.JobResources.Remove(jobResource);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}