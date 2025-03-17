using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RoadMan.Dtos.User;

namespace RoadMan.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserJobsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserJobsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all user job applications
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserJobDto>>> GetUserJobs()
        {
            var userJobs = await _context.UserJobs
                .Select(uj => new UserJobDto
                {
                    UserID = uj.UserID,
                    JobID = uj.JobID,
                    ApplicationStatus = uj.ApplicationStatus,
                    ApplicationDate = uj.ApplicationDate
                }).ToListAsync();

            return Ok(userJobs);
        }

        // Get a specific user job by UserID
        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<UserJobDto>>> GetUserJob(int userId)
        {
            var userJobs = await _context.UserJobs
                .Where(uj => uj.UserID == userId)
                .Select(uj => new UserJobDto
                {
                    UserID = uj.UserID,
                    JobID = uj.JobID,
                    ApplicationStatus = uj.ApplicationStatus,
                    ApplicationDate = uj.ApplicationDate
                }).ToListAsync();

            if (!userJobs.Any())
            {
                return NotFound("No job applications found for this user.");
            }

            return Ok(userJobs);
        }

        // Apply for a job
        [HttpPost]
        public async Task<IActionResult> ApplyForJob([FromBody] UserJobDto userJobDto)
        {
            if (userJobDto.UserID <= 0 || userJobDto.JobID <= 0)
            {
                return BadRequest("UserID and JobID must be valid.");
            }

            var existingApplication = await _context.UserJobs
                .FirstOrDefaultAsync(uj => uj.UserID == userJobDto.UserID && uj.JobID == userJobDto.JobID);

            if (existingApplication != null)
            {
                return BadRequest("User has already applied for this job.");
            }

            var userJob = new UserJob
            {
                UserID = userJobDto.UserID,
                JobID = userJobDto.JobID,
                ApplicationStatus = "Pending",
                ApplicationDate = DateTime.UtcNow
            };

            _context.UserJobs.Add(userJob);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserJob), new { userId = userJob.UserID }, userJobDto);
        }

        // Update application status
        [HttpPut("{userId}/{jobId}")]
        public async Task<IActionResult> UpdateApplicationStatus(int userId, int jobId, [FromBody] UserJobDto userJobDto)
        {
            var userJob = await _context.UserJobs.FindAsync(userId, jobId);

            if (userJob == null)
            {
                return NotFound("User job application not found.");
            }

            userJob.ApplicationStatus = userJobDto.ApplicationStatus;
            _context.UserJobs.Update(userJob);
            await _context.SaveChangesAsync();

            return Ok("Application status updated successfully.");
        }

        // Delete a job application
        [HttpDelete("{userId}/{jobId}")]
        public async Task<IActionResult> DeleteUserJob(int userId, int jobId)
        {
            var userJob = await _context.UserJobs.FindAsync(userId, jobId);
            if (userJob == null)
            {
                return NotFound("User job application not found.");
            }

            _context.UserJobs.Remove(userJob);
            await _context.SaveChangesAsync();

            return Ok("Job application deleted successfully.");
        }
    }
}
