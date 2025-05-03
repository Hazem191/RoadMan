namespace RoadMan.Dtos.Recommendations.Response
{
    public class LearningPathItemDto
    {
        public int LevelNumber { get; set; }
        public int Id { get; set; }
        public int? ProgressStatus { get; set; }
        public int? TrackResourceId { get; set; }
        public string? Url { get; set; }
        public string? Title { get; set; }
        public string? Level { get; set; }
        public string? Language { get; set; }
        public string? TypeOfContent { get; set; }
        public int? EstimatedDuration { get; set; }
        public List<LessonDto> Lessons { get; set; } = new();
        public QuizDto? Quiz { get; set; }
    }
}