namespace RoadMan.Dtos.Ai
{
    public class RecommendationUpdateDto
    {
        public int? RecommendationId { get; set; }
        public string AiResponse { get; set; }
        public int TrackId { get; set; }
        public int JobId { get; set; }
    }

}
