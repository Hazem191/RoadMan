namespace RoadMan.Dtos.Recommendations
{
    public class QuizQuestionDto
    {
        public string Question { get; set; } = string.Empty;
        public List<AnswerDto> Answers { get; set; } = [];
    }

    public class AnswerDto
    {
        public string Text { get; set; } = string.Empty;

        public bool IsCorrect { get; set; }
    }
}