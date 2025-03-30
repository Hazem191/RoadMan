using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using RoadMan.Dtos.Recommentations;
using RoadMan.Models;
using RoadMan.Models.Questionnaires;
using RoadMan.Models.RecommendationModel;
using System;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Nodes;
using static Google.Apis.Requests.BatchRequest;

namespace RoadMan.Controllers.RecommentationApi
{
    [Route("api/[controller]")]
    [ApiController]
    public class Recommentation(ApplicationDbContext context, IConfiguration configuration) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Recommenation([FromBody] UserQuestionnaireAnswersDto model, CancellationToken cancellationToken = default)
        {
            #region Get User ID

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return BadRequest("User ID claim is missing.");
            }

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return BadRequest("Invalid User ID.");
            }

            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return BadRequest("User not found.");
            }

            #endregion Get User ID

            #region Save User Answers

            //TODO: Check
            var oldAnswers = await context.UserQuestionnaireAnswers
                 .Where(a => a.UserId == userId)
                 .ToListAsync(cancellationToken);

            context.UserQuestionnaireAnswers.RemoveRange(oldAnswers);
            await context.SaveChangesAsync(cancellationToken);

            user.UserAnswers = model.UserAnswers
                .Select(item => new UserQuestionnaireAnswer
                {
                    QuestionnaireId = item.QuestionId,
                    QuestionnaireAnswerId = item.AnswerId,
                    UserId = userId
                }).ToList();

            await context.SaveChangesAsync(cancellationToken);

            #endregion Save User Answers

            #region Get User Answers

            var userAnswers = await context.Users
                .Where(c => c.UserID == userId)
                .SelectMany(c => c.UserAnswers)
                .Select(c => new { Questionnaire = c.Questionnaire.Text, Answer = c.QuestionnaireAnswer.Text, c.Questionnaire.IsField })
                .ToListAsync(cancellationToken);

            #endregion Get User Answers

            //TODO: Decide if get tracks or jobs

            #region Get Tracks

            var trackName = userAnswers.First(c => c.IsField).Answer;

            var track = await context.Tracks
                .Where(c => c.Name == trackName)
                .FirstOrDefaultAsync(cancellationToken);

            if (track == null)
                return BadRequest("Track not found");

            var trackResources = await context.TrackResources
                .Where(c => c.Track.TrackId == track!.TrackId)
                .ToListAsync(cancellationToken);

            if (trackResources == null)
                return BadRequest("TrackResources not found");

            #endregion Get Tracks

            #region Prepare AI Request Body

            var userAnswersText = string.Join("\n", userAnswers.Select(c => $"{c.Questionnaire} {c.Answer}"));

            var trackResourcesText = JsonConvert.SerializeObject(
                trackResources.Select(c => new { c.TrackResourceId, c.Level, c.Language, c.Url }),
                new JsonSerializerSettings
                {
                    Formatting = Formatting.None,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    ContractResolver = new DefaultContractResolver
                    {
                        NamingStrategy = new CamelCaseNamingStrategy()
                    }
                });

            var jsonschema = """
                        { "$schema":"https://json-schema.org/draft/2020-12/schema","type":"object","properties":{ "user_level":{ "type":"string"},"learning_path":{ "type":"array","items":{ "type":"integer"} } },"required":["user_level", "learning_path"]}
                        """;

            var requestBody = new
            {
                contents = new[]
                    {
                    new
                    {
                        role = "user",
                        parts = new[]
                        {
                            new
                            {
                                text = $"""
                            Based on the following user input:
                            - User preferences: {userAnswersText}
                            - Track Resource: {trackResourcesText}

                            Suggest the most suitable learning track based Resource and retrieve Ids in JSON format just only json response:
                            {jsonschema}
                            """
                            }
                        }
                    }
                }
            };

            #endregion Prepare AI Request Body

            #region Call Gemini API

            var jsonRequest = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            var apiKey = configuration["Gemeni:ApiKey"]; // استبدل بمفتاحك الصحيح

            var apiUrl = configuration["Gemeni:ApiUrl"];

            var geminiUrl = string.Format(apiUrl, apiKey);

            using var client = new HttpClient();

            // 🛠️ Generate cURL command
            var curlCommand = $"""
                curl -X POST "{geminiUrl}" \
                -H "Content-Type: application/json" \
                -d '{jsonRequest}'
                """;

            Console.WriteLine("Generated cURL Command:");
            Console.WriteLine(curlCommand);

            var response = await client.PostAsync(geminiUrl, content);

            if (!response.IsSuccessStatusCode) return BadRequest("Error in GET Roadmap");

            var responseText = await response.Content.ReadAsStringAsync();

            JObject responseObject = JObject.Parse(responseText);
            var rawJson = responseObject["candidates"]?.FirstOrDefault()?["content"]?["parts"]?.FirstOrDefault()?["text"]?.ToString();

            if (string.IsNullOrEmpty(rawJson)) return BadRequest("Error in Parse Roadmap");

            rawJson = rawJson.Trim().Replace("```json", "").Replace("```", "");

            var recommenationResponse = JsonConvert.DeserializeObject<RecommenationAIResponse>(rawJson);

            #endregion Call Gemini API

            #region Save User RoadMap

            var recommendations = new UserRecommendation
            {
                Level = recommenationResponse!.UserLevel,
                TrackId = track!.TrackId,
                UserId = userId,
                userRecommendationResources = recommenationResponse.Resources
                .Select(resourceId => new UserRecommendationResources { ResourceId = resourceId }).ToList()
            };

            await context.AddAsync(recommendations, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            #endregion Save User RoadMap

            #region Map Final Response 

            var result = new
            {
                recommenationResponse!.UserLevel,
                trackId = track!.TrackId,
                trackName = track.Name,
                learningPath = recommendations.userRecommendationResources
                .Select((item, index) => new
                {
                    lessonNumber = index + 1,
                    item.ProgressStatus,
                    item.TrackResource.Url,
                    item.TrackResource.Level,
                    item.TrackResource.Language
                })
            };

            #endregion Map Final Response 

            return Ok(result);
        }

        [Authorize]
        [HttpGet("user-track")]
        public async Task<IActionResult> GetUserTrack(CancellationToken cancellationToken = default)
        {
            #region Get User ID

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return BadRequest("User ID claim is missing.");
            }

            if (!int.TryParse(userIdClaim, out var userId))
            {
                return BadRequest("Invalid User ID.");
            }

            var user = await context.Users.FindAsync(userId);
            if (user == null)
            {
                return NotFound("User not found.");
            }

            #endregion Get User ID

            #region Get User Recommendation

            var recommendation = await context.UserRecommendations
                .Where(r => r.UserId == userId)
                .Include(r => r.Track)
                .Include(r => r.userRecommendationResources)
                   .ThenInclude(ur => ur.TrackResource)
                .FirstOrDefaultAsync(cancellationToken);

            if (recommendation == null)
            {
                return NotFound("No track recommendation found for this user.");
            }

            #endregion Get User Recommendation

            #region Map Response

            var result = new
            {
                userLevel = recommendation.Level,
                trackId = recommendation.Track.TrackId,
                trackName = recommendation.Track.Name,
                learningPath = recommendation.userRecommendationResources
                    .Where(ur => ur.TrackResource != null)
                    .Select((item, index) => new
                    {
                        lessonNumber = index + 1,
                        progressStatus = item.ProgressStatus,
                        url = item.TrackResource.Url,
                        level = item.TrackResource.Level,
                        language = item.TrackResource.Language
                    }).ToList()
            };

            #endregion Map Response

            return Ok(result);
        }


    }
}

