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

    public UserQuestionnaireAnswerController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> AnalyzeAnswers([FromBody] AnalyzeAnswersDto request)
    {
        if (request == null || request.Answers == null || request.Answers.Count == 0)
            return BadRequest("الإجابات غير موجودة!");

        // تكوين الـ Prompt لإرساله للذكاء الاصطناعي
        string prompt = $"المستخدم أجاب على الأسئلة التالية: {string.Join(", ", request.Answers)}. قم بتحليلها واقترح عليه المسار التعليمي المناسب والوظيفة المناسبة إن وجدت.";

        // استدعاء OpenAI API وتحليل الإجابات
        var aiResponse = await GetRecommendationsFromAI(prompt);

        if (string.IsNullOrEmpty(aiResponse))
            return BadRequest("لم يتم العثور على توصيات!");

        // استخراج TrackId و JobId
        var trackId = await GetTrackIdFromAIResponse(aiResponse);
        var jobId = await GetJobIdFromAIResponse(aiResponse);
        var suggestedTrack = ExtractSuggestedTrack(aiResponse);

        // إنشاء التوصية وحفظها في قاعدة البيانات
        var recommendation = new Recommendation
        {
            UserID = request.UserId,
            TrackId = trackId,
            JobId = jobId,
            AiResponse = aiResponse,
            SuggestedTrack = suggestedTrack,
            CreatedAt = DateTime.UtcNow
        };

        _context.Recommendations.Add(recommendation);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Recommendation generated successfully", recommendation });
    }

    private async Task<string> GetRecommendationsFromAI(string prompt)
    {
        using (var httpClient = new HttpClient())
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "YOUR_OPENAI_API_KEY");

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
            var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", jsonContent);

            if (!response.IsSuccessStatusCode)
                return null;

            var responseData = await response.Content.ReadAsStringAsync();
            var jsonResponse = JsonConvert.DeserializeObject<dynamic>(responseData);

            return jsonResponse.choices[0].message.content.ToString();
        }
    }

    private async Task<int?> GetTrackIdFromAIResponse(string aiResponse)
    {
        var track = await _context.Tracks.FirstOrDefaultAsync(t => aiResponse.Contains(t.Name));
        return track?.TrackID;
    }

    private async Task<int?> GetJobIdFromAIResponse(string aiResponse)
    {
        var job = await _context.Jobs.FirstOrDefaultAsync(j => aiResponse.Contains(j.Name));
        return job?.JobID;
    }

    private string ExtractSuggestedTrack(string aiResponse)
    {
        // استخراج المسار التعليمي كنص مباشر من استجابة الذكاء الاصطناعي
        return aiResponse.Split('\n').FirstOrDefault();
    }
}
