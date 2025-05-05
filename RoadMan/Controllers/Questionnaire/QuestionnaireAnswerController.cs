using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Dtos.Questionnaires;
using RoadMan.Dtos.Recommendations.Response;
using RoadMan.Models;
using RoadMan.Models.Questionnaires;

[ApiController]
[Route("api/[controller]")]
public class QuestionnaireAnswerController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public QuestionnaireAnswerController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [ProducesResponseType(typeof(QuestionnaireAnswerDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<QuestionnaireAnswerDTO>>> GetAnswers()
    {
        return await _context.QuestionnaireAnswers
            .Select(qa => new QuestionnaireAnswerDTO
            {
                Id = qa.Id,
                Text = qa.Text,
                QuestionnaireId = qa.QuestionnaireId
            })
            .ToListAsync();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<QuestionnaireAnswerDTO>> CreateAnswer(QuestionnaireAnswerDTO dto)
    {
        var answer = new QuestionnaireAnswer
        {
            Text = dto.Text,
            QuestionnaireId = dto.QuestionnaireId
        };
        _context.QuestionnaireAnswers.Add(answer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAnswers), new { id = answer.Id }, dto);
    }
}