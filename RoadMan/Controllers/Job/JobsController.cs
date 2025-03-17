using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RoadMan.Dtos.Jobs;

[Route("api/[controller]")]
[ApiController]
public class JobsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public JobsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Get all jobs
    [HttpGet]
    public async Task<ActionResult<IEnumerable<JobGetDto>>> GetJobs()
    {
        var jobs = await _context.Jobs
            .Select(j => new JobGetDto
            {

                JobID = j.JobID,
                Name = j.Name,
                Description = j.Description
            })
            .ToListAsync();

        return Ok(jobs);
    }

    // Get job by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<JobGetDto>> GetJobById(int id)
    {
        var job = await _context.Jobs
            .Where(j => j.JobID == id)
            .Select(j => new JobGetDto
            {
                Name = j.Name,
                Description = j.Description
            })
            .FirstOrDefaultAsync();

        if (job == null)
        {
            return NotFound("Job ID not found");
        }

        return Ok(new JobPostDto
        {
            JobID = id,
            Name = job.Name,
            Description = job.Description
        });
    }

    // Create a new job
    [HttpPost]
    public async Task<ActionResult<JobPostDto>> CreateJob(JobPostDto jobDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var job = new Job
        {
            Name = jobDto.Name,
            Description = jobDto.Description
        };

        _context.Jobs.Add(job);
        await _context.SaveChangesAsync();

        var jobDtoResult = new JobPostDto
        {
            JobID = job.JobID,
            Name = job.Name,
            Description = job.Description
        };

        return CreatedAtAction(nameof(GetJobById), new { id = jobDtoResult.JobID }, jobDtoResult);
    }

    // Update a job
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateJob(int id, JobPostDto jobDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
        {
            return NotFound($"JobID {id} not found");
        }

        job.Name = jobDto.Name;
        job.Description = jobDto.Description;

        _context.Entry(job).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!_context.Jobs.Any(e => e.JobID == id))
            {
                return NotFound();
            }
            else
            {
                return BadRequest(new { message = "Concurrency issue occurred. Please try again.", error = ex.Message });
            }
        }

        return Ok($"JobId {id} was updated successfully");
    }

    // Delete a job
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteJob(int id)
    {
        var job = await _context.Jobs.FindAsync(id);
        if (job == null)
        {
            return NotFound($"JobID {id} not found");
        }

        _context.Jobs.Remove(job);
        await _context.SaveChangesAsync();

        return Ok(new { message = $"Job removed successfully", jobId = id });
    }
}