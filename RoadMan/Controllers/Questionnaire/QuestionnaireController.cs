using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Dtos.Questionnaires;
using RoadMan.Dtos.Recommendations.Response;
using RoadMan.Models;
using RoadMan.Models.Questionnaires;

[ApiController]
[Route("api/[controller]")]
public class QuestionnaireController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public QuestionnaireController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ProducesResponseType(typeof(QuestionnaireWithAnswersDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<QuestionnaireWithAnswersDTO>>> GetQuestionnaires(int? pageNumber)
    {
        var questionnaires = await _context.Questionnaires
            .Include(q => q.QuestionnaireAnswers) // تضمين الإجابات مع السؤال
            .Where(q => !pageNumber.HasValue || q.PageNumber == pageNumber.Value)
            .OrderBy(q => q.PageNumber)
            .ThenBy(q => q.SortOrder)
            .Select(q => new QuestionnaireWithAnswersDTO
            {
                Id = q.Id,
                Text = q.Text,
                PageNumber = q.PageNumber,
                SortOrder = q.SortOrder,
                LastPage = q.LastPage,
                QuestionForm = q.QuestionForm.ToString(),
                Answers = q.QuestionnaireAnswers.Select(a => new QuestionnaireAnswerGetDTO
                {
                    Id = a.Id,
                    Text = a.Text,
                    NextPageNumber = a.NextPageNumber
                }).ToList()
            })
            .ToListAsync();

        return Ok(questionnaires);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(QuestionnaireWithAnswersDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<QuestionnaireWithAnswersDTO>> GetQuestionnaire(int id)
    {
        var questionnaire = await _context.Questionnaires
            .Include(q => q.QuestionnaireAnswers)
            .OrderBy(q => q.SortOrder)
            .FirstOrDefaultAsync(q => q.Id == id);

        if (questionnaire == null)
        {
            return NotFound();
        }

        return new QuestionnaireWithAnswersDTO
        {
            Id = questionnaire.Id,
            Text = questionnaire.Text,
            PageNumber = questionnaire.PageNumber,
            SortOrder = questionnaire.SortOrder,
            LastPage =questionnaire.LastPage,
            QuestionForm = questionnaire.QuestionForm.ToString(),
            Answers = questionnaire.QuestionnaireAnswers.Select(a => new QuestionnaireAnswerGetDTO
            {
                Id = a.Id,
                Text = a.Text,
                NextPageNumber = a.NextPageNumber
            }).ToList()
        };
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<QuestionnaireDTO>> CreateQuestionnaire(QuestionnaireDTO dto)
    {
        var questionnaire = new Questionnaire { Text = dto.Text };
        _context.Questionnaires.Add(questionnaire);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetQuestionnaire), new { id = questionnaire.Id }, new QuestionnaireDTO { Id = questionnaire.Id, Text = questionnaire.Text });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateQuestionnaire(int id, QuestionnaireDTO dto)
    {
        if (id != dto.Id)
        {
            return BadRequest();
        }

        var questionnaire = await _context.Questionnaires.FindAsync(id);
        if (questionnaire == null)
        {
            return NotFound();
        }

        questionnaire.Text = dto.Text;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteQuestionnaire(int id)
    {
        var questionnaire = await _context.Questionnaires.FindAsync(id);
        if (questionnaire == null)
        {
            return NotFound();
        }

        _context.Questionnaires.Remove(questionnaire);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}