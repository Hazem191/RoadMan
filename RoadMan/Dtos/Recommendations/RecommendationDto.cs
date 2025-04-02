using Newtonsoft.Json;

namespace RoadMan.Dtos.Recommendations
{
    public class RecommendationDto
    {
        public string UserLevel { get; set; } = string.Empty;

        public List<ResourceAIResponse> Resources { get; set; } = [];
    }

    public class ResourceAIResponse
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;

        public IEnumerable<QuizQuestionDto> Questions { get; set; } = null!;
    }
}