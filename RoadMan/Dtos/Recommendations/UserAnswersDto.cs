using RoadMan.Models.Questionnaires;

namespace RoadMan.Dtos.Recommendations
{
    public record UserAnswersDto(string Questionnaire, string Answer, QuestionType QuestionType);
}