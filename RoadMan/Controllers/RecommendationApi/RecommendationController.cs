using Mailjet.Client.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using RoadMan.Dtos.Recommendations;
using RoadMan.Dtos.Recommendations.Response;
using RoadMan.Dtos.Recommentations;
using RoadMan.Models;
using RoadMan.Models.JobsModel;
using RoadMan.Models.Questionnaires;
using RoadMan.Models.RecommendationModel;
using RoadMan.Models.RecommendationModel.Quizzes;
using RoadMan.Models.TracksModel;
using System.Security.Claims;
using System.Text;
using static OpenAI.GPT3.ObjectModels.SharedModels.IOpenAiModels;

namespace RoadMan.Controllers.RecommentationApi
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationController(ApplicationDbContext context, IConfiguration configuration, ILogger<RecommendationController> logger) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddRecommendation([FromBody] UserQuestionnaireAnswersDto model, CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("{Context}:: Init : {@Params}", nameof(AddRecommendation), model);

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

                    return Ok("{\r\n  \"status\": true,\r\n  \"message\": \"The recommendation path was created based on your answers successfully.\"\r\n} ");
                }
              
                else 
                {
                    var recommendation = new RecommendationDto { UserLevel = questionTypes.Level.ToString(), Resources = [] };

                    var userRecommendation = await SaveUserRecommendationAsync(track, recommendation, user.UserID, false, cancellationToken);

                    var userRecommendationJobs = await SaveRecommendationJobsAsync(userRecommendation, 10, cancellationToken);

                    var result = MapJobsResponse(userRecommendationJobs);

                    return Ok("{\r\n  \"status\": true,\r\n  \"message\": \"The recommendation job was created based on your answers successfully.\"\r\n}");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context}:: Error", nameof(AddRecommendation));

                return BadRequest(ex.Message+"\r\n" +"{\r\n  \"status\": false,\r\n  \"message\": \"Failed to create the recommendation based on your answers.\"\r\n}");
            }
        }


        [Authorize]
        [HttpGet("Recommendation/Summary")]
        public IActionResult GetRecommendationSummary()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var recommendations = context.UserRecommendations
                    .Include(r => r.Track)
                    .Include(r => r.UserRecommendationResources )
                    .ThenInclude(rr=> rr.TrackResource)
                    .Where(r => r.UserId == userId)
                    .Select(r => new
                    {
                        field = r.Track.Name,
                        level = r.Level,
                        purpose = r.IsSkill ? "Skill" : "Job",
                        language = r.UserRecommendationResources
                            .Select(urr => urr.TrackResource.Language)
                            .FirstOrDefault() ?? "Unknown",
                        typeOfContent = r.UserRecommendationResources
                            .Select(urr => urr.TrackResource.TypeOfContent)
                            .FirstOrDefault() ?? "Unknown"
                    })
                    .ToList();

                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context} Error", nameof(GetRecommendationSummary));
                return BadRequest("An error occurred while retrieving recommendation summary.");
            }
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(RecommendationResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetRecommendation(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("{Context}", nameof(GetRecommendation));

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
                logger.LogError(ex, "{Context}:: Error", nameof(GetRecommendation));

                return BadRequest(new ProblemDetails
                {
                    Title = "Error retrieving recommendation",
                    Detail = ex.Message
                });
            }
        }

        [Authorize]
        [HttpGet("learning-path")]
        [ProducesResponseType(typeof(LearningPathResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetLearningPath(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("{Context}", nameof(GetLearningPath));

                var user = await GetUserAsync();
                var userRecommendation = await GetUserRecommendationAsync(user.UserID, cancellationToken);

                var learningPath = userRecommendation.UserRecommendationResources
                    .Select((item, index) => new LearningPathItemDto
                    {
                        LevelNumber = index + 1,
                        Id = item.Id,
                        ProgressStatus = item.ProgressStatus,
                        TrackResourceId = item.TrackResource?.TrackResourceId,
                        Url = item.TrackResource?.Url,
                        Title = item.TrackResource?.Title,
                        Level = item.TrackResource?.Level,
                        Language = item.TrackResource?.Language,
                        TypeOfContent = item.TrackResource?.TypeOfContent,
                        EstimatedDuration = item.TrackResource?.EstimatedDuration,
                        Lessons = item.TrackResource?.Lessons.Select((lesson, idx) => new LessonDto
                        {
                            LessonNumber = idx + 1,
                            Id = lesson.Id,
                            Title = lesson.Title,
                            Url = lesson.Url,
                            EstimatedDuration = lesson.EstimatedDuration
                        }).ToList() ?? new List<LessonDto>(),
                        Quiz = MapQuizeResponse(item.Quizzes.FirstOrDefault()!)
                    }).ToList();

                return Ok(new LearningPathResponseDto { LearningPath = learningPath });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context}:: Error", nameof(GetLearningPath));

                return BadRequest(new ProblemDetails
                {
                    Title = "Error retrieving learning path",
                    Detail = ex.Message
                });
            }
        }

        [Authorize]
        [HttpGet("Final-Quiz")]
        [ProducesResponseType(typeof(QuizDto), StatusCodes.Status200OK)] // النجاح
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)] // خطأ في الطلب
        [ProducesResponseType(StatusCodes.Status401Unauthorized)] // غير مصرح
        [ProducesResponseType(StatusCodes.Status404NotFound)] // لم يتم العثور
        public async Task<IActionResult> GetQuiz(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("{Context} ", nameof(GetQuiz));

                var user = await GetUserAsync();

                var userRecommendation = await GetUserRecommendationAsync(user.UserID, cancellationToken);

                var recommendationQuiz = await GetRecommendationQuizAsync(userRecommendation.Id, cancellationToken);

                var result = MapQuizeResponse(recommendationQuiz);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context}:: Error", nameof(GetQuiz));

                return Ok(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("Jobs")]
        [ProducesResponseType(typeof(List<JobResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetJobs(CancellationToken cancellationToken = default)
        {
            try
            {
                logger.LogInformation("{Context}:: ", nameof(GetJobs));

                var user = await GetUserAsync();

                var userRecommendation = await GetUserRecommendationAsync(user.UserID, cancellationToken);

                var userRecommendationJobs = await GetRecommendationJobsAsync(userRecommendation.Id, cancellationToken);

                var result = MapJobsResponse(userRecommendationJobs);

                return Ok(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context} Error", nameof(GetJobs));

                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [ProducesResponseType(typeof(List<JobResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("RecentJobs")]
        public async Task<IActionResult> GetRecentJobs(CancellationToken cancellationToken)
        {
            try
            {
                logger.LogInformation("{Context}:: ", nameof(GetRecentJobs));

                var user = await GetUserAsync();
                var userId = user.UserID;

                var trackId = await context.UserRecommendations
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.Id)
                    .Select(r => r.TrackId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (trackId == 0)
                    return NotFound("No track found for the current user.");

                var jobResources = await context.JobResources
                    .Include(jr => jr.Job)
                    .Where(jr => jr.Job.TrackId == trackId)
                    .ToListAsync(cancellationToken);

                var jobs = jobResources.Select(item => new JobResponseDto
                {
                    Id = item.JobResourceId,
                    JobId = item.JobId,
                    Title = item.Job?.Title,
                    Description = item.Job?.Description,
                    Requirements = item.Job?.Requirements,
                    Salary = item.Salary,
                    Url = item.Url,
                    Level = item.Level,
                    Location = item.Location,
                    WorkModel = item.WorkModel,
                    JobType = item.JobType,
                    JobDetails = item.JobDetails,
                    JobResponsibilities = item.JobResponsibilities,
                    Company = item.Company
                }).ToList();

                return Ok(new
                {
                    status = true,
                    message = "Jobs fetched successfully.",
                    data = jobs
                });


            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context} Error", nameof(GetRecentJobs));

                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpPost("Jobs/{jobId}/favorite")]
        public async Task<IActionResult> AddJobToFavorites(int jobId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var exists = await context.FavoriteJobs
                .AnyAsync(f => f.UserId == userId && f.JobId == jobId);

            if (exists)
                return BadRequest("Job already marked as favorite.");

            var favorite = new FavoriteJob
            {
                UserId = userId,
                JobId = jobId,
                CreatedAt = DateTime.Now
            };

            context.FavoriteJobs.Add(favorite);
            await context.SaveChangesAsync();

            return Ok("Job added to favorites.");
        }

        [Authorize]
        [HttpGet("Jobs/favorites")]
        public async Task<IActionResult> GetFavoriteJobs()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var favoriteJobs = await context.FavoriteJobs
               .Where(f => f.UserId == userId)
               .Include(f => f.JobResource)
               .ThenInclude(jr => jr.Job)
               .Select(f => new
               {
                   jobTitle = f.JobResource.Job.Title,
                   f.JobResource.JobResourceId,
                   f.JobResource.Level,
                   f.JobResource.Language,
                   f.JobResource.Url,
                   f.JobResource.Salary,
                   f.JobResource.Location,
                   f.JobResource.Company,
                   f.JobResource.WorkModel,
                   f.JobResource.JobResponsibilities,
                   f.JobResource.JobDetails,
                   f.JobResource.JobType,
                   f.JobResource.JobId,
               })
                 .ToListAsync();

            return Ok(favoriteJobs);
        }
        [Authorize]
        [HttpDelete("FavoriteJob/{jobId}")]
        public async Task<IActionResult> RemoveFavoriteJob(int jobId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var favorite = await context.FavoriteJobs
                    .FirstOrDefaultAsync(f => f.UserId == userId && f.JobId == jobId);

                if (favorite == null)
                    return NotFound("Favorite job not found.");

                context.FavoriteJobs.Remove(favorite);
                await context.SaveChangesAsync();

                return Ok("Job removed from favorites.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context} Error", nameof(RemoveFavoriteJob));
                return BadRequest("An error occurred while removing favorite job.");
            }
        }


        #region Calculate Progress

        [Authorize]
        [HttpPost("lessons/{lessonId}/complete")]
        public IActionResult CompleteLesson(int lessonId)
        {
            try
            {
                logger.LogInformation("{Context}:: ", nameof(CompleteLesson));

                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                // 1. سجل إن الدرس اتكمّل
                var existing = context.UserLessonProgress
                    .FirstOrDefault(p => p.UserId == userId && p.LessonId == lessonId);

                if (existing == null)
                {
                    context.UserLessonProgress.Add(new UserLessonProgress
                    {
                        UserId = userId,
                        LessonId = lessonId,
                        IsCompleted = true
                    });
                }
                else
                {
                    existing.IsCompleted = true;
                }

                context.SaveChanges();

                // 2. هنا تحسب ProgressStatus من جديد
                var userRecommendationResources = context.UserRecommendationResources
                    .Include(r => r.TrackResource).ThenInclude(tr => tr.Lessons)
                    .Where(r => r.UserRecommendation.UserId == userId)
                    .ToList();

                var userLessonProgress = context.UserLessonProgress
                    .Where(p => p.UserId == userId && p.IsCompleted)
                    .ToList();

                foreach (var recommendationResource in userRecommendationResources)
                {
                    var totalLessons = recommendationResource.TrackResource.Lessons.Count;
                    var completedLessons = recommendationResource.TrackResource.Lessons
                        .Count(lesson => userLessonProgress.Any(p => p.LessonId == lesson.Id));

                    recommendationResource.ProgressStatus = totalLessons > 0
                        ? (int)Math.Round((double)completedLessons / totalLessons * 100)
                        : 0;
                }

                context.SaveChanges();

                return Ok(new {message = "Lesson marked as completed and progress updated." });

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context} Error", nameof(CompleteLesson));

                return BadRequest(ex.Message);
            }

        }

        [Authorize]
        [HttpGet("User/Lessons/Completed")]
        public IActionResult GetAllCompletedLessons()
        {
            // Get current logged-in user's ID
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            int parsedUserId = int.Parse(userId);

            // Query completed lessons
            var completedLessons = context.UserLessonProgress
                .Where(lp => lp.UserId == parsedUserId && lp.IsCompleted)
                .Include(lp => lp.Lesson)
                .Select(lp => new
                {
                    LessonId = lp.Lesson.Id,
                    Title = lp.Lesson.Title,
                    Url = lp.Lesson.Url,
                    EstimatedDuration = lp.Lesson.EstimatedDuration,
                    IsCompleted = lp.IsCompleted
                })
                .ToList();

            return Ok(completedLessons);
        }

        [Authorize]
        [HttpGet("lessons/{lessonId}/is-completed")]
        public IActionResult IsLessonCompleted(int lessonId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var isCompleted = context.UserLessonProgress
                    .Any(p => p.UserId == userId && p.LessonId == lessonId && p.IsCompleted);

                return Ok(new { lessonId, isCompleted });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context} Error", nameof(IsLessonCompleted));
                return StatusCode(500, "An error occurred while checking lesson status.");
            }
        }

        [Authorize]
        [HttpGet("lessons/completed-by-level/{levelId}")]
        public IActionResult GetCompletedLessonsByLevel(int levelId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var lessons = context.UserRecommendationResources
                    .Include(ur => ur.TrackResource)
                        .ThenInclude(tr => tr.Lessons)
                    .Where(ur => ur.Id == levelId && ur.UserRecommendation.UserId == userId)
                    .SelectMany(ur => ur.TrackResource.Lessons)
                    .ToList();

                var completedLessonIds = context.UserLessonProgress
                    .Where(p => p.UserId == userId && p.IsCompleted)
                    .Select(p => p.LessonId)
                    .ToList();

                var completedLessons = lessons
                    .Where(l => completedLessonIds.Contains(l.Id))
                    .Select(l => new
                    {
                        l.Id,
                        l.Title,
                        l.Url,
                        l.EstimatedDuration
                    })
                    .ToList();

                return Ok(completedLessons);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred in GetCompletedLessonsByLevel");
                return StatusCode(500, "An error occurred while fetching completed lessons.");
            }
        }




        [Authorize]
        [HttpPost("Quiz/{quizId}/Complete")]
        public async Task<IActionResult> CompleteQuiz([FromRoute] int quizId, [FromQuery] int answeredCount)
        {
            try
            {
                logger.LogInformation("{Context}:: ", nameof(CompleteQuiz));

                var quiz = await context.Quizzes
               .Include(q => q.Questions)
               .FirstOrDefaultAsync(q => q.Id == quizId);

                if (quiz == null)
                    return NotFound("Quiz not found.");

                int totalQuestions = quiz.Questions.Count;

                if (answeredCount >= totalQuestions)
                {
                    quiz.IsCompleted = true;
                    await context.SaveChangesAsync();
                    return Ok(true);
                }
                else
                {
                    return Ok(false);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context} Error", nameof(CompleteQuiz));


                return BadRequest(ex.Message);
            }
           
        }

        [Authorize]
        [HttpGet("IsQuiz/{quizId}/Completed")]
        public async Task<IActionResult> IsQuizCompleted([FromRoute] int quizId)
        {
            try
            {
                logger.LogInformation("{Context}:: ", nameof(IsQuizCompleted));

                var quiz = await context.Quizzes
                    .FirstOrDefaultAsync(q => q.Id == quizId);

                if (quiz == null)
                    return NotFound("Quiz not found.");

                return Ok(quiz.IsCompleted);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "{Context} Error", nameof(IsQuizCompleted));
                return BadRequest(ex.Message);
            }
        }


        //[HttpPut("Update-Progress/{id:int}")]
        //public async Task<IActionResult> UpdateProgress([FromRoute] int id,  CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        logger.LogInformation("{Context}:: ", nameof(UpdateProgress));

        //        var user = await GetUserAsync();

        //        var userRecommendationResource = await context.UserRecommendationResources
        //                   .Include(urr => urr.UserRecommendation)
        //                    .Include(urr => urr.TrackResource)
        //                        .ThenInclude(tr => tr.Lessons)
        //                    .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        //        ArgumentNullException.ThrowIfNull(userRecommendationResource);

        //        if (userRecommendationResource.UserRecommendation.UserId != user.UserID)
        //            throw new Exception("Unathorized User");

        //        // Get all lesson IDs for this TrackResource
        //        var lessonIds = userRecommendationResource.TrackResource.Lessons.Select(l => l.Id).ToList();

        //        // Get count of completed lessons for this user
        //        var completedLessonsCount = await context.UserLessonProgress
        //            .Where(p => p.UserId == user.UserID && lessonIds.Contains(p.LessonId) && p.IsCompleted)
        //            .CountAsync(cancellationToken);

        //        var totalLessons = lessonIds.Count;

        //        var progress = totalLessons > 0
        //            ? (int)Math.Round((double)completedLessonsCount / totalLessons * 100)
        //            : 0;
        //        userRecommendationResource.ProgressStatus = progress;

        //        await context.SaveChangesAsync(cancellationToken);

        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {
        //        logger.LogError(ex, "{Context} Error", nameof(UpdateProgress));

        //        return BadRequest(ex.Message);
        //    }
        //}

        [Authorize]
        [HttpGet("LearningPath/ProgressSummary")]
        public IActionResult GetUserProgressSummary()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var userRecommendationResources = context.UserRecommendationResources
                .Include(ur => ur.UserRecommendation)
                .Include(ur => ur.Quizzes)
                .Include(ur => ur.TrackResource)
                    .ThenInclude(tr => tr.Lessons)
                .Where(ur => ur.UserRecommendation.UserId.ToString() == userId)
                .ToList();

            var userLessonProgress = context.UserLessonProgress
                .Where(p => p.UserId.ToString() == userId)
                .ToList();
            int totalLessons = 0;
            var completedLessons =0;
            foreach (var resource in userRecommendationResources)
            {
                totalLessons += resource.TrackResource.Lessons.Count;
                if (totalLessons == 0)
                {
                    resource.ProgressStatus = 0;
                    continue;
                }

                completedLessons += resource.TrackResource.Lessons
                    .Count(lesson => userLessonProgress.Any(p => p.LessonId == lesson.Id && p.IsCompleted));

                resource.ProgressStatus = (int)Math.Round((double)completedLessons / totalLessons * 100);
            }

            int totalLevels = userRecommendationResources.Count;
            int completedLevels = userRecommendationResources.Count(r => r.ProgressStatus == 100);

            int totalQuizzes = userRecommendationResources.Sum(r => r.Quizzes.Count);
            int completedQuizzes = userRecommendationResources
                .SelectMany(r => r.Quizzes)
                .Count(q => q.IsCompleted);

            int totalProgress = totalLevels > 0
                ? (int)Math.Round(userRecommendationResources.Average(r => r.ProgressStatus ?? 0))
                : 0;

            return Ok(new
            {
                totalLevels,
                completedLevels,   
                totalLessons,
                completedLessons,
                totalQuizzes,
                completedQuizzes,
                totalProgress
            });
        }


        #endregion Calculate Progress

        #region Private Methods

        #region ExtractQuestionTypes

        private QuestionTypeResult ExtractQuestionTypes(IEnumerable<UserAnswersDto> userAnswers)
        {
            #region Purpose

            var purposeAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.Purpose)?.Answers.First();

            if (purposeAnswer == null)
                throw new Exception("purpose not found");

            var purpose = purposeAnswer.Contains(Purpose.Skill.ToString(), StringComparison.CurrentCultureIgnoreCase)
                ? Purpose.Skill
                : Purpose.Job;

            #endregion Purpose

            #region Language

            var languageAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.Language)?.Answers.First();

            Language? language = null;

            if (purpose == Purpose.Skill)
            {
                if (languageAnswer == null)
                    throw new Exception("language not found");

                language = (Language)Enum.Parse(typeof(Language), languageAnswer ?? string.Empty);
            }

            #endregion Language

            #region ContentType

            var contentTypeAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.ContentType)?.Answers.First();

            ContentType? contentType = null;

            if (purpose == Purpose.Skill)
            {
                if (contentTypeAnswer == null)
                    throw new Exception("contentType not found");

                contentType = (ContentType)Enum.Parse(typeof(ContentType), contentTypeAnswer ?? string.Empty);
            }

            #endregion ContentType

            #region Level

            var levelAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.Level)?.Answers.First();

            if (levelAnswer == null)
                throw new Exception("level not found");

            var level = (Level)Enum.Parse(typeof(Level), levelAnswer);

            #endregion Level

            #region Field

            var fieldAnswer = userAnswers.FirstOrDefault(c => c.QuestionType == QuestionType.Field)?.Answers.First();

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

            //TODO: Validation question types will be only in frontend

            user.UserAnswers = model.UserAnswers
                .SelectMany(item =>
                    item.AnswerIds
                        .Select(answerId => new UserQuestionnaireAnswer
                        {
                            QuestionnaireId = item.QuestionId,
                            QuestionnaireAnswerId = answerId,
                            UserId = user.UserID,
                        })
                )
                .ToList();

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
                .GroupBy(c => c.QuestionnaireId)
                .Select(c => new UserAnswersDto(c.First().Questionnaire.Text, c.First().Questionnaire.QuestionType, c.Select(c => c.QuestionnaireAnswer.Text).ToArray()))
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
                    c.Job.TrackId == userRecommendation.TrackId && c.Level == userRecommendation.Level) //TODO: filter by other criteria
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
            return new RecommendationResponseDto
            {
                Id = userRecommendation.Id,
                Level = userRecommendation.Level,
                TrackId = userRecommendation.Track?.TrackId,
                TrackName = userRecommendation.Track?.Name,
                LearningPath = userRecommendation.UserRecommendationResources
                     .Select((item, index) => new LearningPathItemDto
                     {
                         LevelNumber = index + 1,
                         Id = item.Id,
                         ProgressStatus = item.ProgressStatus,
                         TrackResourceId = item.TrackResource?.TrackResourceId,
                         Url = item.TrackResource?.Url,
                         Title = item.TrackResource?.Title,
                         Level = item.TrackResource?.Level,
                         Language = item.TrackResource?.Language,
                         TypeOfContent = item.TrackResource?.TypeOfContent,
                         EstimatedDuration = item.TrackResource?.EstimatedDuration,
                         Lessons = item.TrackResource?.Lessons.Select((lesson, idx) => new LessonDto
                         {
                             LessonNumber = idx + 1,
                             Id = lesson.Id,
                             Title = lesson.Title,
                             Url = lesson.Url,
                             EstimatedDuration = lesson.EstimatedDuration
                         }).ToList() ?? new List<LessonDto>(),
                         Quiz = MapQuizeResponse(item.Quizzes.FirstOrDefault()!)
                     }).ToList(),
                Quiz = quiz == null ? null : MapQuizeResponse(quiz),
                Jobs = MapJobsResponse(userRecommendationJobs)
            };
        }

        private static QuizDto? MapQuizeResponse(Quiz quiz)
        {
            if (quiz == null) return null;

            return new QuizDto
            {
                Id = quiz.Id,
                Title = quiz.Title,
                CreatedAt = quiz.CreatedAt,
                IsCompleted = quiz.IsCompleted,
                Questions = quiz.Questions.Select(q => new QuestionDto
                {
                    Id = q.Id,
                    Text = q.Text,
                    Answers = q.Answers.Select(a => new Dtos.Recommendations.Response.AnswerDto
                    {
                        Id = a.Id,
                        Text = a.Text,
                        IsCorrect = a.IsCorrect
                    }).ToList()
                }).ToList()
            };
        }

        private static dynamic MapJobsResponse(IEnumerable<UserRecommendationJob> userRecommendationJobs)
        {
            return userRecommendationJobs.Select(item => new JobResponseDto
            {
                Id = item.Id,
                JobId = item.JobId,
                Title = item.JobResource?.Job?.Title,
                Description = item.JobResource?.Job?.Description,
                Requirements = item.JobResource?.Job?.Requirements,
                Salary = item.JobResource?.Salary,
                Url = item.JobResource?.Url,
                Level = item.JobResource?.Level,
                Location = item.JobResource?.Location,
                WorkModel = item.JobResource?.WorkModel,
                JobType = item.JobResource?.JobType,
                JobDetails = item.JobResource?.JobDetails,
                JobResponsibilities = item.JobResource?.JobResponsibilities,
                Company = item.JobResource?.Company
            }).ToList();
        }

        private static dynamic PrepareRecommendationAIRequest(IEnumerable<UserAnswersDto> userAnswers, IEnumerable<TrackResource> trackResources, int numberOfQuestions)
        {
            var userAnswersText = string.Join("\n", userAnswers.Select(c => $"{c.Questionnaire} {string.Join(',', c.Answers)}"));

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

                            Suggest the most suitable learning track based Resource at least three courses and retrieve Ids in JSON format just only json response
                            and Generate quiz {numberOfQuestions} questions related to the resource. Each question should have 4 answer options
                            and one of them is correct answer random:
                            restricted reply for this without add it : {jsonSchema}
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
                                restricted reply for this without add it : {jsonSchema}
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

            logger.LogInformation("{Context}:: Generated cURL Command: {@Params}", nameof(CallGeminiAPIAsync), curlCommand);

            var response = await client.PostAsync(geminiUrl, content);

            logger.LogInformation("{Context}:: response: {@Params}", nameof(CallGeminiAPIAsync), response);

            var responseText = await response.Content.ReadAsStringAsync();

            logger.LogInformation("{Context}:: responseText: {@Params}", nameof(CallGeminiAPIAsync), responseText);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error in GET Request:: {responseText}");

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