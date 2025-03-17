using Microsoft.AspNetCore.Mvc;
using OpenAI.GPT3.Interfaces;
using OpenAI.GPT3.Managers;
using OpenAI.GPT3.ObjectModels;
using OpenAI.GPT3.ObjectModels.RequestModels;
using RoadMan.Dtos.User;

namespace RoadMan.Controllers.Ai_Recommendation
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyzeUserController : ControllerBase
    {
        private readonly IOpenAIService _openAIService;

        public AnalyzeUserController(IOpenAIService openAIService)
        {
            _openAIService = openAIService;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeUser([FromBody] UserInputDto userInput)
        {
            if (userInput == null || string.IsNullOrWhiteSpace(userInput.Answers))
            {
                return BadRequest("Invalid input.");
            }

            var chatRequest = new ChatCompletionCreateRequest
            {
                Model = OpenAI.GPT3.ObjectModels.Models.ChatGpt3_5Turbo,  // ✅ استخدام gpt-4 الصحيح
                Messages = new List<ChatMessage>
                {
                    new ChatMessage("system", "You are an AI assistant helping with user analysis."),
                    new ChatMessage("user", userInput.Answers) // ✅ إرسال إجابات المستخدم
                }
            };

            var response = await _openAIService.ChatCompletion.CreateCompletion(chatRequest);

            if (response.Successful)
            {
                return Ok(new
                {
                    userInput.UserID,  // ✅ إرجاع الـ UserID مع التوصية
                    Recommendation = response.Choices[0].Message.Content
                });
            }

            return StatusCode(500, "Failed to generate recommendation.");
        }
    }
}
