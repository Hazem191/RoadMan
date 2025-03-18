using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RoadMan.Models;
using RoadMan.Models.Ai;
using RoadMan.Dtos.Ai;
using System.Net.Http.Headers;
using System.Text;

[ApiController]
[Route("api/[controller]")]
public class UserQuestionnaireAnswerController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly HttpClient _httpClient;

    public UserQuestionnaireAnswerController(ApplicationDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "YOUR_OPENAI_API_KEY");
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> AnalyzeAnswers([FromBody] AnalyzeAnswersDto request)
    {
        if (request?.Answers == null || !request.Answers.Any())
            return BadRequest("الإجابات غير موجودة!");

        string prompt = $"المستخدم أجاب على الأسئلة التالية: {string.Join(", ", request.Answers)}. قم بتحليلها واقترح عليه المسار التعليمي المناسب والوظيفة المناسبة إن وجدت.";
        var aiResponse = await GetRecommendationsFromAI(prompt);

        if (string.IsNullOrEmpty(aiResponse))
            return BadRequest("لم يتم العثور على توصيات!");

        var recommendation = await CreateRecommendation(request.UserId, aiResponse);
        return Ok(new { message = "Recommendation generated successfully", recommendation });
    }

    private async Task<string> GetRecommendationsFromAI(string prompt)
    {
        var requestBody = new
        {
            model = "gpt-3.5-turbo",
            messages = new[]
            {
                new { role = "system", content = "أنت مساعد ذكي متخصص في تحليل المهارات." },
                new { role = "user", content = prompt }
            }
        };

        var jsonContent = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", jsonContent);

        if (!response.IsSuccessStatusCode)
            return null;

        var responseData = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonConvert.DeserializeObject<dynamic>(responseData);
        return jsonResponse.choices[0].message.content.ToString();
    }

    private async Task<Recommendation> CreateRecommendation(int userId, string aiResponse)
    {
        var track = await _context.Tracks.FirstOrDefaultAsync(t => aiResponse.Contains(t.Name));
        var job = await _context.Jobs.FirstOrDefaultAsync(j => aiResponse.Contains(j.Name));

        var recommendation = new Recommendation
        {
            UserID = userId,
            TrackId = track?.TrackID,
            JobId = job?.JobID,
            //AiResponse = aiResponse,
            SuggestedTrack = aiResponse.Split('\n').FirstOrDefault(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Recommendations.Add(recommendation);
        await _context.SaveChangesAsync();

        return recommendation;
    }
}
