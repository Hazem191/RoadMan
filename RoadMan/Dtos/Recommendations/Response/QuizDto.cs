namespace RoadMan.Dtos.Recommendations.Response
{
    public class QuizDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsCompleted { get; set; } 

        public List<QuestionDto> Questions { get; set; } = new();
    }
}