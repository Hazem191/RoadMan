using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Models;
using RoadMan.Models.Users;
using RoadMan.Dtos.User;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

        // Get all user jobs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserJobDto>>> GetUserJobs()
        {
            var userJobs = await _context.UserJobs
                .Select(uj => new UserJobDto
                {
                    UserID = uj.UserID,
                    JobID = uj.JobID,
                    JobDetails = uj.JobDetails
                }).ToListAsync();

            return Ok(userJobs);
        }

        // Get user jobs by UserID
        [HttpGet("{userId}")]
        public async Task<ActionResult<IEnumerable<UserJobDto>>> GetUserJob(int userId)
        {
            var userJobs = await _context.UserJobs
                .Where(uj => uj.UserID == userId)
                .Select(uj => new UserJobDto
                {
                    UserID = uj.UserID,
                    JobID = uj.JobID,
                    JobDetails = uj.JobDetails
                }).ToListAsync();

            if (!userJobs.Any())
                return NotFound("No jobs found for this user.");

            return Ok(userJobs);
        }

        // Create a new user job
        [HttpPost]
        public async Task<IActionResult> PostUserJob([FromBody] UserJobDto userJobDto)
        {
            if (userJobDto.UserID <= 0 || userJobDto.JobID <= 0)
                return BadRequest("UserID and JobID must be valid.");

            var userJob = new UserJob
            {
                UserID = userJobDto.UserID,
                JobID = userJobDto.JobID,
                JobDetails = $"User {userJobDto.UserID} assigned to Job {userJobDto.JobID}"
            };

            _context.UserJobs.Add(userJob);
            await _context.SaveChangesAsync();

            var resultDto = new UserJobDto
            {
                UserID = userJob.UserID,
                JobID = userJob.JobID,
                JobDetails = userJob.JobDetails
            };

            return CreatedAtAction(nameof(GetUserJob), new { userId = userJob.UserID }, resultDto);
        }

        // Update an existing user job
        [HttpPut("{userId}/{jobId}")]
        public async Task<IActionResult> PutUserJob(int userId, int jobId, [FromBody] UserJobDto userJobDto)
        {
            var userJob = await _context.UserJobs.FindAsync(userId, jobId);

            if (userJob == null)
                return NotFound($"UserJob {jobId} not found");

            userJob.JobID = userJobDto.JobID;
            userJob.JobDetails = $"User {userId} assigned to Job {userJobDto.JobID}";

            _context.UserJobs.Update(userJob);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return BadRequest($"Error updating Job: {ex.Message}");
            }

            return Ok($"Job updated successfully to {userJobDto.JobID}");
        }

        // Delete a user job
        [HttpDelete("{userId}/{jobId}")]
        public async Task<IActionResult> DeleteUserJob(int userId, int jobId)
        {
            var userJob = await _context.UserJobs.FindAsync(userId, jobId);
            if (userJob == null)
                return NotFound();

            _context.UserJobs.Remove(userJob);
            await _context.SaveChangesAsync();

            return Ok($"Job {jobId} removed successfully");
        }
    }
}
