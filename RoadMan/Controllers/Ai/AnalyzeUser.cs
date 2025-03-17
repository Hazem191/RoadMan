using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OpenAI.GPT3.Interfaces;
using OpenAI.GPT3.ObjectModels;
using OpenAI.GPT3.ObjectModels.RequestModels;
using RoadMan.Dtos.User;
using System;
using System.Collections.Generic;
using System.Text.Json;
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
                    Model = OpenAI.GPT3.ObjectModels.Models.Gpt_4,
                    Messages = new List<ChatMessage>
                    {
                        new ChatMessage("system", "You are an AI assistant that evaluates user skills and recommends a structured learning path in JSON format."),
                        new ChatMessage("user", userInput.Answers)
                    },
                    MaxTokens = 500,
                    Temperature = 0.7f
                };

                var response = await _openAIService.ChatCompletion.CreateCompletion(chatRequest);

                if (response.Successful)
                {
                    string recommendationJson = response.Choices[0].Message.Content;

                    try
                    {
                        var structuredRecommendation = JsonSerializer.Deserialize<object>(recommendationJson);
                        _logger.LogInformation($"AI recommendation for UserID {userInput.UserID}: {recommendationJson}");
                        return Ok(new { userInput.UserID, Recommendation = structuredRecommendation });
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError($"Failed to parse AI response: {ex.Message}");
                        return StatusCode(500, new { message = "AI response format is incorrect." });
                    }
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