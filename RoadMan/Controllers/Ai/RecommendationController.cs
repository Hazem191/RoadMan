using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using RoadMan.Models.Ai;

[Route("api/[controller]")]
[ApiController]
public class RecommendationController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public RecommendationController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Recommendation>>> GetRecommendations()
    {
        var recommendations = await _context.Recommendations.ToListAsync();
        return Ok(recommendations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Recommendation>> GetRecommendation(int id)
    {
        var recommendation = await _context.Recommendations.FindAsync(id);
        if (recommendation == null)
        {
            return NotFound("Recommendation not found");
        }
        return Ok(recommendation);
    }

    [HttpPost]
    public async Task<IActionResult> PostRecommendation([FromBody] Recommendation recommendation)
    {
        if (recommendation == null)
        {
            return BadRequest("Invalid recommendation data");
        }

        _context.Recommendations.Add(recommendation);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetRecommendation), new { id = recommendation.RecommendationID }, recommendation);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutRecommendation(int id, [FromBody] Recommendation updatedRecommendation)
    {
        var recommendation = await _context.Recommendations.FindAsync(id);
        if (recommendation == null)
        {
            return NotFound("Recommendation not found");
        }

        recommendation.TrackId = updatedRecommendation.TrackId;
        recommendation.JobId = updatedRecommendation.JobId;
        //recommendation.AiResponse = updatedRecommendation.AiResponse;
        recommendation.SuggestedTrack = updatedRecommendation.SuggestedTrack;
        recommendation.CreatedAt = updatedRecommendation.CreatedAt;

        await _context.SaveChangesAsync();

        return Ok("Recommendation updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRecommendation(int id)
    {
        var recommendation = await _context.Recommendations.FindAsync(id);
        if (recommendation == null)
        {
            return NotFound("Recommendation not found");
        }

        _context.Recommendations.Remove(recommendation);
        await _context.SaveChangesAsync();

        return Ok("Recommendation deleted successfully");
    }
}
