using Microsoft.AspNetCore.Mvc;
using RoadMan.Dtos;
using RoadMan.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace RoadMan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // تعليق: شيلنا الـ IOpenAIService مؤقتًا لأنه بيتطلب API Key
        // private readonly IOpenAIService _openAIService;

        public RecommendationController(ApplicationDbContext context /*, IOpenAIService openAIService*/)
        {
            _context = context;
            // _openAIService = openAIService; // تعليق: شيلنا استخدام OpenAI مؤقتًا
        }

        [HttpPost("analyze-user")]
        public async Task<IActionResult> AnalyzeUser([FromBody] UserInputDto userInput)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // تعليق: شيلنا كود OpenAI مؤقتًا، وحطينا بيانات تجريبية
            /*
            var chatRequest = new ChatCompletionCreateRequest
            {
                Model = OpenAI.GPT3.ObjectModels.Models.ChatGpt3_5Turbo,
                Messages = new List<ChatMessage>
                {
                    new ChatMessage(ChatMessageRoles.System, "You are an AI assistant helping to recommend career tracks and jobs based on user answers."),
                    new ChatMessage(ChatMessageRoles.User, userInput.Answers)
                }
            };

            var response = await _openAIService.ChatCompletion.CreateCompletion(chatRequest);
            if (response.Successful)
            {
                var aiResponse = response.Choices.FirstOrDefault()?.Message?.Content;
                if (string.IsNullOrEmpty(aiResponse))
                {
                    return BadRequest("Failed to generate recommendation.");
                }
            }
            */

            // بيانات وهمية للتجربة بدلًا من OpenAI
            string fakeAiResponse = "Based on your answers, we recommend you to follow the Backend Development track.";

            var recommendation = new Recommendation
            {
                UserID = userInput.UserID,
                AiResponse = fakeAiResponse,
                CreatedAt = DateTime.UtcNow
            };

            _context.Recommendations.Add(recommendation);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Recommendation saved successfully", recommendation });
        }
    }
}
