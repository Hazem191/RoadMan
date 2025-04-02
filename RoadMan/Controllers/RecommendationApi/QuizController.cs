//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Newtonsoft.Json;
//using Newtonsoft.Json.Linq;
//using RoadMan.Models;
//using RoadMan.Models.Questionnaires;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net.Http;
//using System.Text;
//using System.Threading.Tasks;
//using RoadMan.Models.RecommendationModel;
//using System.Text.RegularExpressions;
//using RoadMan.Dtos.Recommentations.Quizzes;
//using RoadMan.Models.RecommendationModel.Quizzes;
//using System.Security.Claims;

//namespace RoadMan.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class QuizController(ApplicationDbContext _context, IConfiguration _configuration) : ControllerBase
//    {

//        [HttpPost("create-quiz")]
//        public async Task<IActionResult> CreateQuiz([FromBody] GenerateQuizDto model)
//        {
//            var user = await _context.Users.FindAsync(model.UserId);
//            if (user == null)
//            {
//                return BadRequest("User not found.");
//            }
//            #region Get User ID

//            //var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
//            //if (string.IsNullOrEmpty(userIdClaim))
//            //{
//            //    return BadRequest("User ID claim is missing.");
//            //}

//            //if (!int.TryParse(userIdClaim, out var userId))
//            //{
//            //    return BadRequest("Invalid User ID.");
//            //}

//            //var user = await _context.Users.FindAsync(userId);
//            //if (user == null)
//            //{
//            //    return BadRequest("User not found.");
//            //}

//            #endregion Get User ID

//            var trackRecommendation = await _context.UserRecommendations
//                .Where(r => r.UserId == model.UserId)
//                .Include(r => r.Track)
//                .FirstOrDefaultAsync();

//            if (trackRecommendation == null)
//            {
//                return BadRequest("No track recommendation found.");
//            }

//            var track = trackRecommendation.Track;
//            var questions = await GenerateQuizQuestionsFromGemini(track.Name);

//            if (questions == null || !questions.Any())
//            {
//                return BadRequest("Failed to generate questions from Gemini.");
//            }

//            var quiz = new Quiz
//            {
//                TrackId = track.TrackId,
//                Title = $"Quiz for {track.Name}",
//                CreatedAt = DateTime.UtcNow
//            };

//            _context.Quizzes.Add(quiz);
//            await _context.SaveChangesAsync();

//            foreach (var question in questions)
//            {
//                var newQuestion = new QuizQuestion
//                {
//                    QuestionText = question.QuestionText,
//                    QuizId = quiz.QuizId
//                };

//                _context.Questions.Add(newQuestion);
//                await _context.SaveChangesAsync();

//                var answerOptionsList = new List<QuizQuestionAnswer>();

//                foreach (var option in question.AnswerOptions)
//                {
//                    var newAnswerOption = new QuizQuestionAnswer
//                    {
//                        OptionText = option.OptionText,
//                        QuestionId = newQuestion.QuestionId
//                    };

//                    _context.AnswerOptions.Add(newAnswerOption);
//                    await _context.SaveChangesAsync();

//                    answerOptionsList.Add(newAnswerOption);
//                }

//                var correctAnswerText = question.AnswerOptions[question.CorrectAnswerId].OptionText;
//                var correctAnswer = answerOptionsList.FirstOrDefault(opt =>
//                    string.Equals(opt.OptionText?.Trim(), correctAnswerText, StringComparison.OrdinalIgnoreCase));
//                if (correctAnswer != null)
//                {
//                    newQuestion.CorrectAnswerId = correctAnswer.AnswerOptionId;
//                    await _context.SaveChangesAsync();
//                }
//                else
//                {
//                    Console.WriteLine($"⚠️ Error: Correct answer not found for the text: {correctAnswerText}");
//                }
//            }

//            return Ok(new { QuizId = quiz.QuizId, Message = "Quiz created successfully." });
//        }

//        private async Task<List<QuestionDto>> GenerateQuizQuestionsFromGemini(string trackName)
//        {
//            var requestBody = new
//            {
//                contents = new[]
//                {
//                    new
//                    {
//                        role = "user",
//                        parts = new[]
//                        {
//                            new
//                            {
//                                text = $"""
//                                Based on the following track name:
//                                - Track Name: {trackName}

//                                Generate quiz questions related to the track. Each question should have 3 answer options and one correct answer.
//                                """
//                            }
//                        }
//                    }
//                }
//            };

//            var jsonRequest = JsonConvert.SerializeObject(requestBody);
//            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

//            var apiKey = _configuration["Gemeni:ApiKey"];
//            var apiUrl = _configuration["Gemeni:ApiUrl"];
//            var geminiUrl = string.Format(apiUrl, apiKey);

//            using var client = new HttpClient();
//            try
//            {
//                var response = await client.PostAsync(geminiUrl, content);

//                if (!response.IsSuccessStatusCode)
//                {
//                    var errorText = await response.Content.ReadAsStringAsync();
//                    Console.WriteLine($"Error response from Gemini: {errorText}");
//                    return new List<QuestionDto>();
//                }

//                var responseText = await response.Content.ReadAsStringAsync();
//                JObject responseObject = JObject.Parse(responseText);

//                var rawJson = responseObject["candidates"]?.FirstOrDefault()?["content"]?["parts"]?.FirstOrDefault()?["text"]?.ToString();

//                if (string.IsNullOrEmpty(rawJson))
//                {
//                    Console.WriteLine("No content found in response.");
//                    return new List<QuestionDto>();
//                }

//                rawJson = rawJson.Trim();
//                Console.WriteLine($"Trimmed Raw Json: {rawJson}");
//                var questions = ParseQuestionsFromGeminiResponse(rawJson);
//                return questions;
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error occurred while calling Gemini API: {ex.Message}");
//                return new List<QuestionDto>();
//            }
//        }

//        private List<QuestionDto> ParseQuestionsFromGeminiResponse(string rawJson)
//        {
//            var questions = new List<QuestionDto>();

//            rawJson = rawJson.Trim();

//            var questionPattern = new Regex(@"(\d+\.\s[^\*]+)(?=\s*\*\*Correct Answer:)", RegexOptions.Singleline);
//            Console.WriteLine(rawJson); // تحقق من التنسيق
//            var matches = questionPattern.Matches(rawJson);
//            Console.WriteLine($"Number of matches: {matches.Count}");


//            foreach (Match match in matches)
//            {
//                var questionText = match.Groups[1].Value.Trim();

//                var optionsPattern = new Regex(@"[a-c]\)\s(.*?)(?=\n|\r|\s*\*\*Answer:)", RegexOptions.Singleline);
//                var optionsMatches = optionsPattern.Matches(match.Value);

//                var options = new List<AnswerOptionDto>();
//                foreach (Match optionMatch in optionsMatches)
//                {
//                    var optionText = optionMatch.Groups[1].Value.Trim();
//                    options.Add(new AnswerOptionDto { OptionText = optionText });
//                }

//                var correctAnswerPattern = new Regex(@"Answer: (.*)", RegexOptions.Singleline);
//                var correctAnswerMatch = correctAnswerPattern.Match(match.Value);

//                var correctAnswerId = 0;
//                if (correctAnswerMatch.Success)
//                {
//                    var correctAnswerText = correctAnswerMatch.Groups[1].Value.Trim();
//                    correctAnswerId = options.FindIndex(opt => opt.OptionText == correctAnswerText);
//                }

//                questions.Add(new QuestionDto
//                {
//                    QuestionText = questionText,
//                    AnswerOptions = options,
//                    CorrectAnswerId = correctAnswerId
//                });
//            }

//            return questions;
//        }

//        [HttpGet("{quizId}")]
//        public async Task<IActionResult> GetQuiz(int quizId)
//        {
//            var quiz = await _context.Quizzes
//                .Where(q => q.QuizId == quizId)
//                .Include(q => q.Questions)
//                    .ThenInclude(q => q.AnswerOptions)
//                .FirstOrDefaultAsync();

//            if (quiz == null)
//            {
//                return NotFound("Quiz not found.");
//            }

//            var quizDto = new
//            {
//                quiz.QuizId,
//                quiz.Title,
//                Questions = quiz.Questions.Select(q => new QuestionDto
//                {
//                    QuestionId = q.QuestionId,
//                    QuestionText = q.QuestionText,
//                    AnswerOptions = q.AnswerOptions.Select(a => new AnswerOptionDto
//                    {
//                        AnswerOptionId = a.AnswerOptionId,
//                        OptionText = a.OptionText
//                    }).ToList(),
//                    CorrectAnswerId = q.CorrectAnswerId
//                }).ToList()
//            };

//            return Ok(quizDto);
//        }
//    }
//}

