using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using RoadMan.Dtos.Recommendations;
using RoadMan.Dtos.Recommentations;
using RoadMan.Models;
using RoadMan.Models.Questionnaires;
using RoadMan.Models.RecommendationModel;
using RoadMan.Models.RecommendationModel.Quizzes;
using RoadMan.Models.TracksModel;
using System.Security.Claims;
using System.Text;

namespace RoadMan.Controllers.RecommentationApi
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationController(ApplicationDbContext context, IConfiguration configuration) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddRecommendation([FromBody] UserQuestionnaireAnswersDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync();

                await SaveUserAnswersAsync(model, user, cancellationToken);

                var userAnswers = await GetUserAnswersAsync(user.UserID, cancellationToken);

                var questionTypes = ExtractQuestionTypes(userAnswers);

                var track = await GetTrackAsync(questionTypes.Field, cancellationToken);

                if (questionTypes.Purpose == Purpose.Skill)
                {
                    var trackResources = await GetTrackResourcesAsync(track, questionTypes.Language!.Value, questionTypes.ContentType!.Value, cancellationToken);

                    var requestRecommendationBody = PrepareRecommendationAIRequest(userAnswers, trackResources, 5);

                    var recommendationsAI = await CallGeminiAPIAsync<RecommendationDto>(requestRecommendationBody);

                    var requestQuizBody = PrepareQuizAIRequest(track.Name, 10);

                    var quizQuestionsAI = await CallGeminiAPIAsync<IEnumerable<QuizQuestionDto>>(requestQuizBody);

                    var userRecommendation = await SaveUserRecommendationAsync(track, recommendationsAI, user.UserID, true, cancellationToken);

                    var recommendationQuiz = await SaveRecommendationQuizAsync(userRecommendation.Id, null, track.Name, quizQuestionsAI, cancellationToken);

                    var userRecommendationJobs = await SaveRecommendationJobsAsync(userRecommendation, 5, cancellationToken);

                    var result = MapRecommendationResponse(userRecommendation, recommendationQuiz, userRecommendationJobs);

                    return Ok(result);
                }
                else
                {
                    var recommendation = new RecommendationDto { UserLevel = questionTypes.Level.ToString(), Resources = [] };

                    var userRecommendation = await SaveUserRecommendationAsync(track, recommendation, user.UserID, false, cancellationToken);

                    var userRecommendationJobs = await SaveRecommendationJobsAsync(userRecommendation, 10, cancellationToken);

                    var result = MapJobsResponse(userRecommendationJobs);

                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetRecommendation(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync();

                var userRecommendation = await GetUserRecommendationAsync(user.UserID, cancellationToken);

                var recommendationQuiz = userRecommendation.IsSkill
                    ? await GetRecommendationQuizAsync(userRecommendation.Id, cancellationToken)
                    : null;

                var userRecommendationJobs = await GetRecommendationJobsAsync(userRecommendation.Id, cancellationToken);

                var result = MapRecommendationResponse(userRecommendation, recommendationQuiz, userRecommendationJobs);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("Final-Quiz")]
        public async Task<IActionResult> GetQuiz(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync();

                var userRecommendation = await GetUserRecommendationAsync(user.UserID, cancellationToken);

                var recommendationQuiz = await GetRecommendationQuizAsync(userRecommendation.Id, cancellationToken);

                var result = MapQuizeResponse(recommendationQuiz);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("Jobs")]
        //[ProducesResponseType(typeof(), 200)]
        public async Task<IActionResult> GetJobs(CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync();

                var userRecommendation = await GetUserRecommendationAsync(user.UserID, cancellationToken);

                var userRecommendationJobs = await GetRecommendationJobsAsync(userRecommendation.Id, cancellationToken);

                var result = MapJobsResponse(userRecommendationJobs);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpPut("Update-Progress/{id:int}")]
        public async Task<IActionResult> UpdateProgress([FromRoute] int id, [FromQuery] int progress, CancellationToken cancellationToken = default)
        {
            try
            {
                var user = await GetUserAsync();

                var userRecommendationResource = await context.UserRecommendationResources.SingleOrDefaultAsync(c => c.Id == id);

                ArgumentNullException.ThrowIfNull(userRecommendationResource);

                if (userRecommendationResource.UserRecommendation.UserId != user.UserID)
                    throw new Exception("Unathorized User");

                userRecommendationResource.ProgressStatus = progress;

                await context.SaveChangesAsync(cancellationToken);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        #region Private Methods

        #region ExtractQuestionTypes

        private QuestionTypeResult ExtractQuestionTypes(IEnumerable<UserAnswersDto> userAnswers)
        {
            #region Purpose

            var purposeAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.Purpose)?.Answer;

            if (purposeAnswer == null)
                throw new Exception("purpose not found");

            var purpose = purposeAnswer.Contains(Purpose.Skill.ToString(), StringComparison.CurrentCultureIgnoreCase)
                ? Purpose.Skill
                : Purpose.Job;

            #endregion Purpose

            #region Language

            var languageAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.Language)?.Answer;

            Language? language = null;

            if (purpose == Purpose.Skill)
            {
                if (languageAnswer == null)
                    throw new Exception("language not found");

                language = (Language)Enum.Parse(typeof(Language), languageAnswer ?? string.Empty);
            }

            #endregion Language

            #region ContentType

            var contentTypeAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.ContentType)?.Answer;

            ContentType? contentType = null;

            if (purpose == Purpose.Skill)
            {
                if (contentTypeAnswer == null)
                    throw new Exception("contentType not found");

                contentType = (ContentType)Enum.Parse(typeof(ContentType), contentTypeAnswer ?? string.Empty);
            }

            #endregion ContentType

            #region Level

            var levelAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.Level)?.Answer;

            if (levelAnswer == null)
                throw new Exception("level not found");

            var level = (Level)Enum.Parse(typeof(Level), levelAnswer);

            #endregion Level

            #region Field

            var fieldAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.Field)?.Answer;

            if (fieldAnswer == null)
                throw new Exception("field not found");

            #endregion Field

            return new QuestionTypeResult(purpose, language, contentType, level, fieldAnswer);
        }

        #endregion ExtractQuestionTypes

        private async Task<User> GetUserAsync()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                throw new Exception("User ID claim is missing.");

            if (!int.TryParse(userIdClaim, out var userId))
                throw new Exception("Invalid User ID.");

            var user = await context.Users.FindAsync(userId);

            return user == null
                ? throw new Exception("User not found.")
                : user;
        }

        private async Task SaveUserAnswersAsync(UserQuestionnaireAnswersDto model, User user, CancellationToken cancellationToken)
        {
            var oldAnswers = await context.UserQuestionnaireAnswers
                 .Where(a => a.UserId == user.UserID)
                 .ToListAsync(cancellationToken);

            if (oldAnswers.Any())
            {
                context.UserQuestionnaireAnswers.RemoveRange(oldAnswers);
                await context.SaveChangesAsync(cancellationToken);
            }

            user.UserAnswers = model.UserAnswers
                .Select(item => new UserQuestionnaireAnswer
                {
                    QuestionnaireId = item.QuestionId,
                    QuestionnaireAnswerId = item.AnswerId,
                    UserId = user.UserID,
                }).ToList();

            await context.SaveChangesAsync(cancellationToken);
        }

        private async Task<Track> GetTrackAsync(string field, CancellationToken cancellationToken)
        {
            var track = await context.Tracks
                .FirstOrDefaultAsync(c => c.Name == field, cancellationToken);

            return track == null
                ? throw new Exception("Track not found")
                : track;
        }

        private async Task<IEnumerable<TrackResource>> GetTrackResourcesAsync(Track track, Language language, ContentType contentType, CancellationToken cancellationToken)
        {
            var trackResources = await context.TrackResources
                .Where(c => c.Track.TrackId == track!.TrackId
                            && c.Language == language.ToString()
                            && c.TypeOfContent == contentType.ToString())
                .ToListAsync(cancellationToken);

            return trackResources == null
                ? throw new Exception("TrackResources not found")
                : trackResources;
        }

        private async Task<IEnumerable<UserAnswersDto>> GetUserAnswersAsync(int userId, CancellationToken cancellationToken)
        {
            return await context.Users
                .Where(c => c.UserID == userId)
                .SelectMany(c => c.UserAnswers)
                .Select(c => new UserAnswersDto(c.Questionnaire.Text, c.QuestionnaireAnswer.Text, c.Questionnaire.QuestionType))
                .ToListAsync(cancellationToken);
        }

        private async Task<UserRecommendation> GetUserRecommendationAsync(int userId, CancellationToken cancellationToken)
        {
            var userRecommendations = await context.UserRecommendations
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

            return userRecommendations == null
                ? throw new Exception("No track recommendation found for this user.")
                : userRecommendations;
        }

        private async Task<Quiz> GetRecommendationQuizAsync(int recommendationId, CancellationToken cancellationToken)
        {
            var recommendationQuiz = await context.Quizzes
              .Include(c => c.Questions)
              .ThenInclude(c => c.Answers)
              .FirstOrDefaultAsync(c => c.UserRecommendationId == recommendationId && !c.UserRecommendationResourceId.HasValue, cancellationToken);

            return recommendationQuiz == null
                ? throw new Exception("No recommendation quize found.")
                : recommendationQuiz;
        }

        private async Task<IEnumerable<UserRecommendationJob>> GetRecommendationJobsAsync(int recommendationId, CancellationToken cancellationToken)
        {
            var userRecommendationJobs = await context.UserRecommendationJobs
              .Where(c => c.UserRecommendationId == recommendationId)
              .ToListAsync(cancellationToken);

            return userRecommendationJobs;
        }

        private async Task<UserRecommendation> SaveUserRecommendationAsync(Track track, RecommendationDto recommendationsAI, int userId, bool isSkill, CancellationToken cancellationToken)
        {
            var oldUserRecommendations = await context.UserRecommendations
                .Include(c => c.Quizzes)
                .Include(c => c.UserRecommendationResources)
                .ThenInclude(c => c.Quizzes)
                .Where(a => a.UserId == userId)
                .ToListAsync(cancellationToken);

            if (oldUserRecommendations.Any())
            {
                var oldUserRecommendationJobs = oldUserRecommendations.SelectMany(c => c.UserRecommendationJobs).ToList();

                context.UserRecommendationJobs.RemoveRange(oldUserRecommendationJobs);

                context.UserRecommendations.RemoveRange(oldUserRecommendations);

                await context.SaveChangesAsync(cancellationToken);
            }

            var userRecommendation = new UserRecommendation
            {
                Level = recommendationsAI!.UserLevel,
                TrackId = track!.TrackId,
                UserId = userId,
                IsSkill = isSkill,
                UserRecommendationResources = recommendationsAI.Resources
                .Select(resource => new UserRecommendationResource { ResourceId = resource.Id }).ToList()
            };

            await context.AddAsync(userRecommendation, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            foreach (var resourceAI in recommendationsAI.Resources)
            {
                var userRecommendationResource = userRecommendation.UserRecommendationResources.First(c => c.ResourceId == resourceAI.Id);

                await SaveRecommendationQuizAsync(userRecommendation.Id, userRecommendationResource.Id, resourceAI.Description, resourceAI.Questions, cancellationToken);
            }

            return userRecommendation;
        }

        private async Task<Quiz> SaveRecommendationQuizAsync(int recommendationId, int? recommendationResourceId, string key, IEnumerable<QuizQuestionDto> quizQuestions, CancellationToken cancellationToken)
        {
            var quiz = new Quiz
            {
                Title = $"Quiz For {key}",
                UserRecommendationId = recommendationId,
                UserRecommendationResourceId = recommendationResourceId,
                Questions = quizQuestions.Select(question => new QuizQuestion
                {
                    Text = question.Question,
                    Answers = question.Answers.OrderBy(c => Guid.NewGuid().ToString()).Select(answer => new QuizQuestionAnswer
                    {
                        Text = answer.Text,
                        IsCorrect = answer.IsCorrect,
                    })
                    .ToList()
                })
                .ToList()
            };

            await context.AddAsync(quiz, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return quiz;
        }

        private async Task<IEnumerable<UserRecommendationJob>> SaveRecommendationJobsAsync(UserRecommendation userRecommendation, int count, CancellationToken cancellationToken)
        {
            var recommendationJobs = await context.JobResources.Where(c =>
                    c.Job.TrackId == userRecommendation.TrackId && c.Level == userRecommendation.Level)
                .OrderBy(c => Guid.NewGuid().ToString())
                .Take(count)
                .ToListAsync(cancellationToken);

            var userRecommendationJobs = recommendationJobs.Select(item => new UserRecommendationJob
            {
                JobId = item.JobResourceId,
                UserRecommendationId = userRecommendation.Id
            }).ToList();

            await context.AddRangeAsync(userRecommendationJobs, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);

            return userRecommendationJobs;
        }

        private static dynamic MapRecommendationResponse(UserRecommendation userRecommendation, Quiz? quiz, IEnumerable<UserRecommendationJob> userRecommendationJobs)
        {
            return new
            {
                userRecommendation.Id,
                userRecommendation.Level,
                userRecommendation.Track?.TrackId,
                trackName = userRecommendation.Track?.Name,
                learningPath = userRecommendation.UserRecommendationResources
                .Select((item, index) => new
                {
                    LevelNumber = index + 1,
                    item.Id,
                    item.ProgressStatus,
                    item.TrackResource?.TrackResourceId,
                    item.TrackResource?.Url,
                    item.TrackResource?.Title,
                    item.TrackResource?.Level,
                    item.TrackResource?.Language,
                    item.TrackResource?.TypeOfContent,
                    item.TrackResource?.EstimatedDuration,
                    lessons = item.TrackResource?.Lessons.Select((lesson, index) => new
                    {
                        lessonNumber = index + 1,
                        lesson.Id,
                        lesson.Title,
                        lesson.Url,
                        lesson.EstimatedDuration
                    }),
                    quiz = MapQuizeResponse(userRecommendation.Quizzes.FirstOrDefault() ?? new Quiz())
                }),
                quiz = quiz is null ? null : MapQuizeResponse(quiz),
                jobs = MapJobsResponse(userRecommendationJobs)
            };
        }

        private static dynamic MapQuizeResponse(Quiz quiz)
        {
            return new
            {
                quiz.Id,
                quiz.Title,
                quiz.CreatedAt,
                questions = quiz.Questions?.Select(question => new
                {
                    question.Id,
                    question.Text,
                    answers = question.Answers?.Select(answer => new
                    {
                        answer.Id,
                        answer.Text,
                        answer.IsCorrect
                    })
                })
            };
        }

        private static dynamic MapJobsResponse(IEnumerable<UserRecommendationJob> userRecommendationJobs)
        {
            return userRecommendationJobs.Select(item => new
            {
                item.Id,
                item.JobId,
                item.JobResource?.Job?.Title,
                item.JobResource?.Job?.Description,
                item.JobResource?.Job?.Requirements,
                item.JobResource?.Salary,
                item.JobResource?.Url,
                item.JobResource?.Level,
                item.JobResource?.Location,
                item.JobResource?.WorkModel,
                item.JobResource?.JobType,
                item.JobResource?.JobDetails,
                item.JobResource?.JobResponsibilities,
                item.JobResource?.Company
            });
        }

        private static dynamic PrepareRecommendationAIRequest(IEnumerable<UserAnswersDto> userAnswers, IEnumerable<TrackResource> trackResources, int numberOfQuestions)
        {
            var userAnswersText = string.Join("\n", userAnswers.Select(c => $"{c.Questionnaire} {c.Answer}"));

            var trackResourcesText = JsonConvert.SerializeObject(
                trackResources.Select(c => new { c.TrackResourceId, c.Level, c.Url }),
                new JsonSerializerSettings
                {
                    Formatting = Formatting.None,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    ContractResolver = new DefaultContractResolver
                    {
                        NamingStrategy = new CamelCaseNamingStrategy()
                    }
                });

            var jsonSchema = """
                       {"$schema":"http://json-schema.org/draft-07/schema","type":"object","properties":{"userLevel":{"type":"string","enum":["Beginner","Intermediate","Advanced"]},"resources":{"type":"array","items":{"type":"object","properties":{"id":{"type":"integer"},"description":{"type":"string"},"questions":{"type":"array","items":{"type":"object","properties":{"question":{"type":"string"},"answers":{"type":"array","items":{"type":"object","properties":{"text":{"type":"string"},"isCorrect":{"type":"boolean"}},"required":["text","isCorrect"]}}},"required":["question","answers"]}}},"required":["id","description","questions"]}}},"required":["userLevel","resources"]}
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

                            Suggest the most suitable learning track based Resource and retrieve Ids in JSON format just only json response
                            and Generate quiz {numberOfQuestions} questions related to the resource. Each question should have 4 answer options
                            and one of them is correct answer random:
                            {jsonSchema}
                            """
                            }
                        }
                    }
                }
            };

            return requestBody;
        }

        private static dynamic PrepareQuizAIRequest(string keyName, int numberOfQuestions)
        {
            var jsonSchema = """
                        {"$schema":"http://json-schema.org/draft-07/schema","type":"array","items":{"type":"object","properties":{"question":{"type":"string"},"answers":{"type":"array","items":{"type":"object","properties":{"text":{"type":"string"},"isCorrect":{"type":"boolean"}},"required":["text","isCorrect"]}}},"required":["question","answers"]}}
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
                                Based on the following key name:
                                - Key Name: {keyName}

                                Generate quiz {numberOfQuestions} questions related to the track. Each question should have 4 answer options
                                and one of them is correct answer random in JSON format just only json response:
                                {jsonSchema}
                                """
                            }
                        }
                    }
                }
            };

            return requestBody;
        }

        private async Task<TResult> CallGeminiAPIAsync<TResult>(dynamic requestBody)
        {
            var jsonRequest = JsonConvert.SerializeObject(requestBody);

            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            var apiKey = configuration["Gemeni:ApiKey"];

            var apiUrl = configuration["Gemeni:ApiUrl"]!;

            var geminiUrl = string.Format(apiUrl, apiKey);

            var client = new HttpClient();

            // 🛠️ Generate cURL command
            var curlCommand = $"""
                curl -X POST "{geminiUrl}" \
                -H "Content-Type: application/json" \
                -d '{jsonRequest}'
                """;

            Console.WriteLine("Generated cURL Command:");
            Console.WriteLine(curlCommand);

            var response = await client.PostAsync(geminiUrl, content);

            if (!response.IsSuccessStatusCode)
                throw new Exception("Error in GET Request");

            var responseText = await response.Content.ReadAsStringAsync();

            JObject responseObject = JObject.Parse(responseText);

            var rawJson = responseObject["candidates"]?
                .FirstOrDefault()?["content"]?["parts"]?
                .FirstOrDefault()?["text"]?
                .ToString();

            if (string.IsNullOrEmpty(rawJson))
                throw new Exception("Error in Parse rawJson");

            rawJson = rawJson.Trim().Replace("```json", "").Replace("```", "");

            return JsonConvert.DeserializeObject<TResult>(rawJson) ?? throw new Exception("Can not parse to object");
        }

        #endregion Private Methods
    }
}