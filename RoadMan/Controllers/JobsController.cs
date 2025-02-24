using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Models;
using RoadMan.Dtos;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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
    public async Task<ActionResult<IEnumerable<JobDto>>> GetJobs()
    {
        var jobs = await _context.Jobs
            .Select(j => new JobDto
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
    public async Task<ActionResult<JobDto>> GetJobById(int id)
    {
        var job = await _context.Jobs
            .Where(j => j.JobID == id)
            .Select(j => new JobDto
            {
                Name = j.Name,
                Description = j.Description
            })
            .FirstOrDefaultAsync();

        if (job == null)
        {
            return NotFound("Job ID not found");
        }

        return Ok(new JobDto
        {
            JobID = id,
            Name = job.Name,
            Description = job.Description
        });
    }

    // Create a new job
    [HttpPost]
    public async Task<ActionResult<JobDto>> CreateJob(JobDto jobDto)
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

        var jobDtoResult = new JobDto
        {
            JobID = job.JobID,
            Name = job.Name,
            Description = job.Description
        };

        return CreatedAtAction(nameof(GetJobById), new { id = jobDtoResult.JobID }, jobDtoResult);
    }

    // Update a job
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateJob(int id, JobDto jobDto)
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