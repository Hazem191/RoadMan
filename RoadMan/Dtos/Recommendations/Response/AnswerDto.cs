namespace RoadMan.Dtos.Recommendations.Response
{
    public class AnswerDto
    {
        public int Id { get; set; }
        public string? Text { get; set; }
        public bool IsCorrect { get; set; }
    }
}