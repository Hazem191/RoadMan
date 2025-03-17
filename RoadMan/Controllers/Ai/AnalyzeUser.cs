using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OpenAI.GPT3.Interfaces;
using OpenAI.GPT3.ObjectModels;
using OpenAI.GPT3.ObjectModels.RequestModels;
using RoadMan.Dtos.User;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RoadMan.Controllers.Ai_Recommendation
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyzeUserController : ControllerBase
    {
        private readonly IOpenAIService _openAIService;
        private readonly ILogger<AnalyzeUserController> _logger;

        public AnalyzeUserController(IOpenAIService openAIService, ILogger<AnalyzeUserController> logger)
        {
            _openAIService = openAIService;
            _logger = logger;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeUser([FromBody] UserInputDto userInput)
        {
            if (userInput == null || string.IsNullOrWhiteSpace(userInput.Answers))
            {
                _logger.LogWarning("Received an invalid input for user analysis.");
                return BadRequest(new { message = "Invalid input. Answers cannot be empty." });
            }

            try
            {
                var chatRequest = new ChatCompletionCreateRequest
                {
                    Model = OpenAI.GPT3.ObjectModels.Models.Gpt_4, // ✅ استخدام GPT-4 لو متاح
                    Messages = new List<ChatMessage>
                    {
                        new ChatMessage("system", "You are an AI assistant helping with user analysis."),
                        new ChatMessage("user", userInput.Answers) // ✅ إرسال إجابات المستخدم
                    }
                };

                var response = await _openAIService.ChatCompletion.CreateCompletion(chatRequest);

                if (response.Successful)
                {
                    _logger.LogInformation($"AI analysis successful for UserID: {userInput.UserID}");

                    return Ok(new
                    {
                        userInput.UserID,  // ✅ إرجاع الـ UserID مع التوصية
                        Recommendation = response.Choices[0].Message.Content
                    });
                }

                _logger.LogError("AI service failed to generate a recommendation.");
                return StatusCode(500, new { message = "Failed to generate recommendation from AI." });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Exception occurred during AI analysis: {ex.Message}");
                return StatusCode(500, new { message = "An unexpected error occurred while processing the request." });
            }
        }
    }
}
