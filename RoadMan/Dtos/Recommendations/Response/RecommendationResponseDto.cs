namespace RoadMan.Dtos.Recommendations.Response
{
    public class RecommendationResponseDto
    {
        public int Id { get; set; }
        public string? Level { get; set; }
        public int? TrackId { get; set; }
        public string? TrackName { get; set; }
        public List<LearningPathItemDto> LearningPath { get; set; } = new();
        public QuizDto? Quiz { get; set; }
        public List<JobResponseDto> Jobs { get; set; } = new();
    }
}
