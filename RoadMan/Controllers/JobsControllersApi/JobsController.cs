using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Dtos.JobsDtos.Job;
using RoadMan.Dtos.JobsDtos.JobResource;
using RoadMan.Models;
using RoadMan.Models.JobsModel;
using RoadMan.Models.TracksModel;

namespace RoadMan.Controllers.JobsControllersApi
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class JobsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JobsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ProducesResponseType(typeof(JobDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<JobDTO>>> GetAllJobs()
        {
            var jobs = await _context.Jobs
               .Include(j => j.Track) // تحميل التراك مع الوظيفة
               .Include(j => j.JobResources) // تحميل المصادر
               .ToListAsync();

            var jobDtos = jobs.Select(j => new JobDTO
            {
                JobId = j.JobId,
                Title = j.Title,
                Description = j.Description,
                TrackId = j.TrackId,
                TrackName = j.Track?.Name ?? "N/A", // اسم التراك
                JobResources = j.JobResources.Select(r => new JobResourceDTO
                {
                    JobResourceId = r.JobResourceId,
                    Level = r.Level,
                    Language = r.Language,
                    Url = r.Url
                }).ToList()
            }).ToList();

            return Ok(jobDtos);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(JobDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<JobDTO>> GetJobById(int id)
        {
            var job = await _context.Jobs
                .Include(j => j.Track)
                .Where(j => j.JobId == id)
                .Select(j => new JobDTO
                {
                    JobId = j.JobId,
                    Title = j.Title,
                    Description = j.Description,
                    TrackId = j.TrackId,
                    TrackName = j.Track.Name,
                    JobResources = j.JobResources.Select(r => new JobResourceDTO
                    {
                        JobResourceId = r.JobResourceId,
                        Level = r.Level,
                        Language = r.Language,
                        Url = r.Url
                    })
                    .ToList()
                })
                .FirstOrDefaultAsync();

            if (job == null)
                return NotFound("Job not found");

            return Ok(job);
        }

        [HttpPost]
        public async Task<ActionResult> CreateJob([FromBody] JobCreateDTO jobDto)
        {
            if (!_context.Tracks.Any(t => t.TrackId == jobDto.TrackId))
                return BadRequest("Track not found");

            var job = new Job
            {
                Title = jobDto.Title,
                Description = jobDto.Description,
                TrackId = jobDto.TrackId
            };

            _context.Jobs.Add(job);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetJobById), new { id = job.JobId }, job);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateJob(int id, [FromBody] JobUpdateDTO jobDto)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                return NotFound("الوظيفة غير موجودة");

            job.Title = jobDto.Title;
            job.Description = jobDto.Description;
            job.TrackId = jobDto.TrackId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteJob(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
                return NotFound("الوظيفة غير موجودة");

            _context.Jobs.Remove(job);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}