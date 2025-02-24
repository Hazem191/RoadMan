using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Dtos;
using RoadMan.Models;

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
    public async Task<ActionResult<IEnumerable<QuestionnaireDTO>>> GetQuestionnaires()
    {
        return await _context.Questionnaires
            .Select(q => new QuestionnaireDTO { Id = q.Id, Text = q.Text })
            .ToListAsync();
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<QuestionnaireWithAnswersDTO>> GetQuestionnaire(int id)
    {
        var questionnaire = await _context.Questionnaires
            .Include(q => q.QuestionnaireAnswers) // جلب الإجابات المرتبطة بالسؤال
            .FirstOrDefaultAsync(q => q.Id == id);

        if (questionnaire == null)
        {
            return NotFound();
        }

        return new QuestionnaireWithAnswersDTO
        {
            Id = questionnaire.Id,
            Text = questionnaire.Text,
            Answers = questionnaire.QuestionnaireAnswers.Select(a => new QuestionnaireAnswerDTO
            {
                Id = a.Id,
                Text = a.Text,
               
            }).ToList()
        };
    }



    [HttpPost]
    public async Task<ActionResult<QuestionnaireDTO>> CreateQuestionnaire(QuestionnaireDTO dto)
    {
        var questionnaire = new Questionnaire { Text = dto.Text };
        _context.Questionnaires.Add(questionnaire);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetQuestionnaire), new { id = questionnaire.Id }, new QuestionnaireDTO { Id = questionnaire.Id, Text = questionnaire.Text });
    }

    [HttpPut("{id}")]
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