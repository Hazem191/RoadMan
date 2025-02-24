using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoadMan.Dtos;
using RoadMan.Models;

[ApiController]
[Route("api/[controller]")]
public class UserQuestionnaireAnswerController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public UserQuestionnaireAnswerController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserQuestionnaireAnswerDTO>>> GetUserAnswers()
    {
        var result = await _context.UserQuestionnaireAnswers
            .Include(c => c.User)
            .Include(c => c.Questionnaire)
            .Include(c => c.QuestionnaireAnswer)
            .Where(c => c.UserId == 1)
            .Select(item => new UserQuestionnaireAnswerDTO
            {

                Id = item.Id,
                UserId = item.UserId,
                QuestionnaireId = item.QuestionnaireId,
                QuestionText = item.Questionnaire.Text,
                QuestionnaireAnswerId = item.QuestionnaireAnswerId,
                AnswerText = item.QuestionnaireAnswer.Text,
            })
            .ToListAsync();


        //var userAnswers = await _context.UserQuestionnaireAnswers
        //    .Select(uqa => new UserQuestionnaireAnswerDTO
        //    {
        //        Id = uqa.Id,
        //        UserId = uqa.UserId,
        //        QuestionnaireId = uqa.QuestionnaireId,
        //        QuestionnaireAnswerId = uqa.QuestionnaireAnswerId,
        //        AnswerText = uqa.QuestionnaireAnswer.Text
        //    })
        //    .ToListAsync();

        return result;
    }


    [HttpPost]
    public async Task<ActionResult<UserQuestionnaireAnswerDTO>> CreateUserAnswer(UserQuestionnaireAnswerDTO dto)
    {
       
        // جلب نص الإجابة بناءً على الـ ID اللي المستخدم اختاره
        var answerText = await _context.QuestionnaireAnswers
            .Where(a => a.Id == dto.QuestionnaireAnswerId)
            .Select(a => a.Text)
            .FirstOrDefaultAsync();

        var userAnswer = new UserQuestionnaireAnswer
        {
            UserId = dto.UserId,
            QuestionnaireId = dto.QuestionnaireId,
            QuestionnaireAnswerId = dto.QuestionnaireAnswerId,
            AnswerText = answerText
        };

        _context.UserQuestionnaireAnswers.Add(userAnswer);
        await _context.SaveChangesAsync();

        // تجهيز الرد النهائي
        var response = new UserQuestionnaireAnswerDTO
        {
            Id = userAnswer.Id,  // الـ ID اللي اتسجل فعليًا في الداتابيز
            UserId = userAnswer.UserId,
            QuestionnaireId = userAnswer.QuestionnaireId,
            QuestionnaireAnswerId = userAnswer.QuestionnaireAnswerId,
            AnswerText = answerText // النص المرتبط بالإجابة المختارة
        };

        return CreatedAtAction(nameof(GetUserAnswers), new { id = userAnswer.Id }, response);
    }




}