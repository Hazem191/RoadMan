using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Dtos.Questionnaires;
using RoadMan.Models;
using RoadMan.Models.Questionnaires;

namespace RoadMan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserQuestionnaireAnswerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserQuestionnaireAnswerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all answers
        [HttpGet]
        [ProducesResponseType(typeof(UserQuestionnaireAnswerResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<UserQuestionnaireAnswerResponseDTO>>> GetUserQuestionnaireAnswers()
        {
            var answers = await _context.UserQuestionnaireAnswers
                .Include(q => q.Questionnaire)
                .Include(a => a.QuestionnaireAnswer)
                .Select(uqa => new UserQuestionnaireAnswerResponseDTO
                {
                    Id = uqa.Id,
                    UserId = uqa.UserId,
                    QuestionnaireId = uqa.QuestionnaireId,
                    QuestionnaireAnswerId = uqa.QuestionnaireAnswerId,
                    AnswerText = uqa.QuestionnaireAnswer.Text,
                    QuestionText = uqa.Questionnaire.Text
                })
                .ToListAsync();

            return Ok(answers);
        }

        // Get answer by Id
        [HttpGet("{id}")]
        public async Task<ActionResult<UserQuestionnaireAnswerResponseDTO>> GetUserQuestionnaireAnswer(int id)
        {
            var answer = await _context.UserQuestionnaireAnswers
                .Include(q => q.Questionnaire)
                .Include(a => a.QuestionnaireAnswer)
                .Where(uqa => uqa.Id == id)
                .Select(uqa => new UserQuestionnaireAnswerResponseDTO
                {
                    Id = uqa.Id,
                    UserId = uqa.UserId,
                    QuestionnaireId = uqa.QuestionnaireId,
                    QuestionnaireAnswerId = uqa.QuestionnaireAnswerId,
                    AnswerText = uqa.QuestionnaireAnswer.Text,
                    QuestionText = uqa.Questionnaire.Text
                })
                .FirstOrDefaultAsync();

            if (answer == null)
            {
                return NotFound();
            }
            return Ok(answer);
        }

        // Create new answer
        [HttpPost]
        public async Task<ActionResult<UserQuestionnaireAnswer>> PostUserQuestionnaireAnswer(UserQuestionnaireAnswerDTO dto)
        {
            var answer = new UserQuestionnaireAnswer
            {
                UserId = dto.UserId,
                QuestionnaireId = dto.QuestionnaireId,
                QuestionnaireAnswerId = dto.QuestionnaireAnswerId
            };

            _context.UserQuestionnaireAnswers.Add(answer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserQuestionnaireAnswer), new { id = answer.Id }, answer);
        }

        // Update answer
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUserQuestionnaireAnswer(int id, UserQuestionnaireAnswerDTO dto)
        {
            if (id != dto.Id)
            {
                return BadRequest();
            }

            var answer = await _context.UserQuestionnaireAnswers.FindAsync(id);
            if (answer == null)
            {
                return NotFound();
            }

            answer.UserId = dto.UserId;
            answer.QuestionnaireId = dto.QuestionnaireId;
            answer.QuestionnaireAnswerId = dto.QuestionnaireAnswerId;

            _context.Entry(answer).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.UserQuestionnaireAnswers.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // Delete answer
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserQuestionnaireAnswer(int id)
        {
            var answer = await _context.UserQuestionnaireAnswers.FindAsync(id);
            if (answer == null)
            {
                return NotFound();
            }

            _context.UserQuestionnaireAnswers.Remove(answer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}