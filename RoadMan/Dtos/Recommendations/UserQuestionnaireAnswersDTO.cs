namespace RoadMan.Dtos.Recommentations
{
    public class UserQuestionnaireAnswersDto
    {
        public IEnumerable<UserQuestionnaireAnswerDto> UserAnswers { get; set; } = [];
    }

    public class UserQuestionnaireAnswerDto
    {
        public int QuestionId { get; set; }
        public int AnswerId { get; set; }
    }
}