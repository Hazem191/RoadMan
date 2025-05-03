using RoadMan.Models.Questionnaires;

namespace RoadMan.Dtos.Recommendations
{
    public record UserAnswersDto(string Questionnaire, QuestionType QuestionType, string[] Answers);
}