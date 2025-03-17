using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RoadMan.Models;
using RoadMan.Models.Ai;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using RoadMan.Dtos.Ai;
using RoadMan.Dtos.User;

namespace RoadMan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _openAiApiKey;

        public RecommendationController(ApplicationDbContext context, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _openAiApiKey = configuration["OpenAI:ApiKey"];
        }

        [HttpPost("analyze-user")]
        public async Task<IActionResult> AnalyzeUser([FromBody] UserInputDto userInput)
        {
            if (userInput == null || userInput.Answers == null || !userInput.Answers.Any())
                return BadRequest("User answers are required.");

            var availableTracks = await _context.Tracks.Select(t => t.Name).ToListAsync();
            var availableJobs = await _context.Jobs.Select(j => j.Name).ToListAsync();

            var aiRequest = new { user_answers = userInput.Answers, available_tracks = availableTracks, available_jobs = availableJobs };
            string aiResponseJson = await GetRecommendationsFromAI(JsonConvert.SerializeObject(aiRequest));

            if (string.IsNullOrEmpty(aiResponseJson)) return BadRequest("Failed to get a response from AI.");

            try
            {
                var aiResponse = JsonConvert.DeserializeObject<AiRecommendationResponseDto>(aiResponseJson);
                if (aiResponse == null || string.IsNullOrEmpty(aiResponse.Track) || string.IsNullOrEmpty(aiResponse.Job))
                    return BadRequest("Invalid AI response format.");

                var track = await _context.Tracks.FirstOrDefaultAsync(t => t.Name.Trim().Equals(aiResponse.Track.Trim(), StringComparison.OrdinalIgnoreCase));
                var job = await _context.Jobs.FirstOrDefaultAsync(j => j.Name.Trim().Equals(aiResponse.Job.Trim(), StringComparison.OrdinalIgnoreCase));

                if (track == null || job == null) return BadRequest("AI recommended an invalid track or job.");

                var recommendation = new Recommendation
                {
                    UserID = userInput.UserID,
                    AiResponse = aiResponseJson,
                    TrackId = track.TrackID,
                    JobId = job.JobID,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Recommendations.Add(recommendation);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Recommendation saved successfully", recommendation });
            }
            catch (JsonException jsonEx)
            {
                return BadRequest($"Invalid JSON response from AI: {jsonEx.Message}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error processing AI response: {ex.Message}");
            }
        }

        [HttpGet("get-user-recommendation/{userId}")]
        public async Task<IActionResult> GetUserRecommendation(int userId)
        {
            var recommendation = await _context.Recommendations
                .Where(r => r.UserID == userId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new { Track = r.Track.Name, Job = r.Job.Name, CreatedAt = r.CreatedAt })
                .FirstOrDefaultAsync();

            return recommendation == null ? NotFound(new { message = "No recommendations found." }) : Ok(recommendation);
        }

        [HttpPut("update-recommendation/{id}")]
        public async Task<IActionResult> UpdateRecommendation(int id, [FromBody] RecommendationUpdateDto updateDto)
        {
            if (updateDto == null) return BadRequest("Invalid request data.");

            var recommendation = await _context.Recommendations.FindAsync(id);
            if (recommendation == null) return NotFound("Recommendation not found.");

            var trackExists = await _context.Tracks.AnyAsync(t => t.TrackID == updateDto.TrackId);
            var jobExists = await _context.Jobs.AnyAsync(j => j.JobID == updateDto.JobId);

            if (!trackExists || !jobExists) return BadRequest("Invalid TrackId or JobId.");

            recommendation.AiResponse = string.IsNullOrEmpty(updateDto.AiResponse) ? recommendation.AiResponse : updateDto.AiResponse;
            recommendation.TrackId = updateDto.TrackId;
            recommendation.JobId = updateDto.JobId;
            recommendation.CreatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Recommendation updated successfully", recommendation });
        }

        [HttpDelete("delete-recommendation/{id}")]
        public async Task<IActionResult> DeleteRecommendation(int id)
        {
            var recommendation = await _context.Recommendations.FindAsync(id);
            if (recommendation == null) return NotFound("Recommendation not found.");

            _context.Recommendations.Remove(recommendation);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Recommendation deleted successfully" });
        }

        private async Task<string> GetRecommendationsFromAI(string promptJson)
        {
            try
            {
                using var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _openAiApiKey);
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("RoadManApp/1.0");

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "system", content = "You are an AI assistant." },
                        new { role = "user", content = promptJson }
                    }
                };

                using var jsonContent = new StringContent(
                    Newtonsoft.Json.JsonConvert.SerializeObject(requestBody),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", jsonContent);

                if (!response.IsSuccessStatusCode)
                {
                    return JsonConvert.SerializeObject(new { error = $"OpenAI API failed with status {response.StatusCode}" });
                }

                return await response.Content.ReadAsStringAsync();
            }
            catch (HttpRequestException httpEx)
            {
                return JsonConvert.SerializeObject(new { error = $"HTTP request failed: {httpEx.Message}" });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new { error = $"Unexpected error: {ex.Message}" });
            }
        }
    }
}
