using Newtonsoft.Json;

namespace RoadMan.Models.RecommendationModel
{
    public class RecommenationAIResponse
    {
        [JsonProperty("user_level")]
        public string UserLevel { get; set; } = string.Empty;

        [JsonProperty("learning_path")]
        public List<int> Resources { get; set; } = [];
    }
}
