namespace RoadMan.Dtos.Recommendations.Response
{
    public class LessonDto
    {
        public int LessonNumber { get; set; }
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Url { get; set; }
        public int? EstimatedDuration { get; set; }
    }
}
