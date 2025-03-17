namespace RoadMan.Dtos.Ai
{
    public class RecommendationGetDto
    {
        public int RecommendationId { get; set; }
        public int UserID { get; set; }
        public string Content { get; set; }
        public string SuggestedTrack { get; set; }
    }
}
